
CREATE PROCEDURE accounting.GetPaymentRegisterReport
    @CompanyId        BIGINT,
    @UserId           BIGINT,
    @FromDate         DATE = NULL,
    @ToDate           DATE = NULL,
    @VoucherStatus    NVARCHAR(20) = N'Approved'
AS
BEGIN
    SET NOCOUNT ON;

    ------------------------------------------------------------
    -- 1. VALIDATION
    ------------------------------------------------------------

    IF @CompanyId IS NULL OR @CompanyId <= 0
    BEGIN
        RAISERROR(N'CompanyId is required.', 16, 1);
        RETURN;
    END;

    IF @FromDate IS NOT NULL AND @ToDate IS NOT NULL AND @FromDate > @ToDate
    BEGIN
        RAISERROR(N'FromDate cannot be after ToDate.', 16, 1);
        RETURN;
    END;

    ------------------------------------------------------------
    -- 2. VARIABLES AND COMPANY HEADER
    ------------------------------------------------------------

    DECLARE @PayableAccountMainId BIGINT = 16;

    DECLARE @compName         NVARCHAR(200);
    DECLARE @compAddr         NVARCHAR(500);
    DECLARE @dateRangeLabel   NVARCHAR(120);

    SET @dateRangeLabel =
        CASE
            WHEN @FromDate IS NULL AND @ToDate IS NULL THEN N'All dates'
            WHEN @FromDate IS NULL THEN N'Up to ' + CONVERT(NVARCHAR(10), @ToDate, 103)
            WHEN @ToDate IS NULL THEN N'From ' + CONVERT(NVARCHAR(10), @FromDate, 103)
            ELSE CONVERT(NVARCHAR(10), @FromDate, 103) + N' – ' + CONVERT(NVARCHAR(10), @ToDate, 103)
        END;

    SELECT
        @compName = c.CompanyName,
        @compAddr = c.[Address]
    FROM accounting.Company c
    WHERE c.CompanyId = @CompanyId;

    ------------------------------------------------------------
    -- 4. PAYMENT VOUCHERS IN SCOPE
    ------------------------------------------------------------

    CREATE TABLE #PaymentVoucher
    (
        VoucherId       BIGINT         NOT NULL PRIMARY KEY,
        PostDate        DATE           NOT NULL,
        VoucherNo       VARCHAR(20)    NOT NULL,
        VoucherDesc     NVARCHAR(250)  NULL,
        ChequeNo        VARCHAR(50)    NULL,
        ReferenceNo     VARCHAR(50)    NULL,
        PaymentModeId   BIGINT         NULL
    );

    INSERT INTO #PaymentVoucher
    (
        VoucherId,
        PostDate,
        VoucherNo,
        VoucherDesc,
        ChequeNo,
        ReferenceNo,
        PaymentModeId
    )
    SELECT
        v.VoucherId,
        v.PostDate,
        v.VoucherNo,
        v.Description,
        v.ChequeNo,
        v.ReferenceNo,
        v.PaymentModeId
    FROM accounting.Voucher v
    INNER JOIN accounting.VoucherType vt
        ON vt.VoucherTypeId = v.VoucherTypeId
    WHERE v.CompanyId = @CompanyId
      AND (@VoucherStatus IS NULL OR @VoucherStatus = N'' OR v.VoucherStatus = @VoucherStatus)
      AND (@FromDate IS NULL OR v.PostDate >= @FromDate)
      AND (@ToDate IS NULL OR v.PostDate <= @ToDate)
      AND vt.TypeCode IN ('CP','BP','LCP')

    IF NOT EXISTS (SELECT 1 FROM #PaymentVoucher)
        RETURN;

    ------------------------------------------------------------
    -- 5. BANK / CASH ACCOUNT CREDITED (one row per voucher)
    ------------------------------------------------------------

    CREATE TABLE #PaidFromAccount
    (
        VoucherId    BIGINT        NOT NULL PRIMARY KEY,
        BankAccount  NVARCHAR(200) NOT NULL
    );

    INSERT INTO #PaidFromAccount (VoucherId, BankAccount)
    SELECT
        ranked.VoucherId,
        ISNULL(
            NULLIF(
                LTRIM(RTRIM(
                    ranked.AccountCode
                    + CASE
                        WHEN NULLIF(LTRIM(RTRIM(ranked.AccountName)), N'') IS NOT NULL
                            THEN N' - ' + ranked.AccountName
                        ELSE N''
                      END)),
                N''),
            N'')
    FROM (
        SELECT
            pv.VoucherId,
            a.AccountCode,
            a.AccountName,
            ROW_NUMBER() OVER (
                PARTITION BY pv.VoucherId
                ORDER BY vl.CreditAmount DESC, vl.VoucherLineId
            ) AS LineRank
        FROM #PaymentVoucher pv
        INNER JOIN accounting.VoucherLine vl
            ON vl.VoucherId = pv.VoucherId
        INNER JOIN accounting.Account a
            ON a.AccountId = vl.AccountId
           AND a.CompanyId = @CompanyId

        WHERE vl.CreditAmount > 0 and a.AccountMainId in (9,10)  
    ) ranked
    WHERE ranked.LineRank = 1;

    ------------------------------------------------------------
    -- 6. PAYABLE DEBIT LINES (one report row per line)
    ------------------------------------------------------------

    CREATE TABLE #PayablePaymentLine
    (
        VoucherId       BIGINT          NOT NULL,
        VoucherLineId   BIGINT          NOT NULL,
        SupplierCode    NVARCHAR(20)    NOT NULL,
        SupplierName    NVARCHAR(150)   NOT NULL,
        InvoiceNo       NVARCHAR(50)    NOT NULL,
        LineDebitAmount DECIMAL(18, 2)  NOT NULL,
        LineRemarks     NVARCHAR(250)   NOT NULL,
        CONSTRAINT PK_PayablePaymentLine PRIMARY KEY (VoucherLineId)
    );

    INSERT INTO #PayablePaymentLine
    (
        VoucherId,
        VoucherLineId,
        SupplierCode,
        SupplierName,
        InvoiceNo,
        LineDebitAmount,
        LineRemarks
    )
    SELECT
        pv.VoucherId,
        vl.VoucherLineId,
        ISNULL(a.AccountCode, N''),
        COALESCE(
            NULLIF(LTRIM(RTRIM(s.SupplierName)), N''),
            NULLIF(LTRIM(RTRIM(a.AccountName)), N''),
            N''),
        COALESCE(
            NULLIF(LTRIM(RTRIM(vl.BillNo)), N''),
            NULLIF(LTRIM(RTRIM(vl.BillReferenceNo)), N''),
            N''),
        vl.DebitAmount,
        COALESCE(
            NULLIF(LTRIM(RTRIM(vl.Description)), N''),
            NULLIF(LTRIM(RTRIM(pv.VoucherDesc)), N''),
            N'')
    FROM #PaymentVoucher pv
    INNER JOIN accounting.VoucherLine vl
        ON vl.VoucherId = pv.VoucherId
    INNER JOIN accounting.Account a
        ON a.AccountId = vl.AccountId
       AND a.CompanyId = @CompanyId
       AND a.AccountMainId = @PayableAccountMainId
    LEFT JOIN accounting.Supplier s
        ON s.PayableAccountId = a.AccountId
    WHERE vl.DebitAmount > 0;

    IF NOT EXISTS (SELECT 1 FROM #PayablePaymentLine)
        RETURN;

    ------------------------------------------------------------
    -- 7. FINAL RESULT
    ------------------------------------------------------------

    SELECT
        ROW_NUMBER() OVER (
            ORDER BY pv.PostDate, pv.VoucherNo, ppl.VoucherLineId
        )                                             AS SL_NO,
        CAST(pv.PostDate AS DATETIME)                 AS PAYMENT_DATE,
        pv.VoucherNo                                  AS VOUCHER_NO,
        ppl.SupplierCode                              AS SUPPLIER_CODE,
        ppl.SupplierName                              AS SUPPLIER_NAME,
        ppl.InvoiceNo                                 AS INVOICE_NO,
        pm.ModeName                                   AS PAYMENT_METHOD,
        ISNULL(pfa.BankAccount, N'')                  AS BANK_ACCOUNT,
        ISNULL(pv.ChequeNo, N'')                      AS CHEQUE_NO,
        ISNULL(pv.ReferenceNo, N'')                   AS REFERENCE_NO,
        ppl.LineDebitAmount                           AS PAYMENT_AMOUNT,
        ppl.LineRemarks                               AS REMARKS,
        @compName                                     AS COMP_NAME,
        @compAddr                                     AS COMP_ADDRESS,
        @FromDate                                     AS FROM_DATE,
        @ToDate                                       AS TO_DATE,
        @dateRangeLabel                               AS DATE_RANGE_LABEL,
        CAST(@UserId AS BIGINT)                       AS USER_ID
    FROM #PayablePaymentLine ppl
    INNER JOIN #PaymentVoucher pv
        ON pv.VoucherId = ppl.VoucherId
    LEFT JOIN #PaidFromAccount pfa
        ON pfa.VoucherId = ppl.VoucherId
    LEFT JOIN accounting.PaymentMode pm
        ON pm.PaymentModeId = pv.PaymentModeId
    ORDER BY
        pv.PostDate,
        pv.VoucherNo,
        ppl.VoucherLineId;
END;

