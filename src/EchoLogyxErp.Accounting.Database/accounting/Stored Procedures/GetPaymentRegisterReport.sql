
CREATE   PROCEDURE accounting.GetPaymentRegisterReport
    @CompanyId        BIGINT,
    @UserId           BIGINT,
    @FromDate         DATE = NULL,
    @ToDate           DATE = NULL,
    @VoucherStatus    NVARCHAR(20) = N'Approved',
    @VoucherTypeCodes NVARCHAR(100) = N'CP,BP,LCP'
AS
BEGIN
    SET NOCOUNT ON;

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

  DECLARE @dateRangeLabel NVARCHAR(120) =
        CASE
            WHEN @FromDate IS NULL AND @ToDate IS NULL THEN N'All dates'
            WHEN @FromDate IS NULL THEN N'Up to ' + CONVERT(NVARCHAR(10), @ToDate, 103)
            WHEN @ToDate IS NULL THEN N'From ' + CONVERT(NVARCHAR(10), @FromDate, 103)
            ELSE CONVERT(NVARCHAR(10), @FromDate, 103) + N' – ' + CONVERT(NVARCHAR(10), @ToDate, 103)
        END;

    SELECT
        c.CompanyName                                     AS COMP_NAME,
        c.Address                                         AS COMP_ADDRESS,
        @FromDate                                         AS FROM_DATE,
        @ToDate                                           AS TO_DATE,
        @dateRangeLabel                                   AS DATE_RANGE_LABEL,
        v.PostNo                                          AS POST_ID,
        CAST(v.PostDate AS DATETIME)                      AS POST_DATE,
        v.VoucherNo                                       AS VOUCHER_NO,
        vt.TypeCode                                       AS VCH_TYPE,
        vt.TypeName                                       AS VOUCHER_TYPE_NAME,
        ISNULL(p.ModeName, N'')                           AS PAYMENT_MODE,
        COALESCE(
            NULLIF(LTRIM(RTRIM(v.AccountName)), N''),
            payee.DebitAccountNames,
            N'')                                          AS PAYEE_NAME,
        ISNULL(v.Description, N'')                        AS DESCRIPTION,
        ISNULL(v.ChequeNo, N'')                           AS CHQ_NO,
        v.ChequeDate                                      AS CHQ_DATE,
        ISNULL(paidFrom.AccountCode, N'')                 AS PAID_FROM_CODE,
        ISNULL(paidFrom.AccountName, N'')                 AS PAID_FROM_NAME,
        ISNULL(amt.PaymentAmount, 0)                      AS PAYMENT_AMOUNT,
        v.VoucherStatus                                   AS VOUCHER_STATUS,
        ISNULL(creator.DisplayName, creator.UserName)     AS PREPARED_BY,
        ISNULL(approver.DisplayName, approver.UserName)   AS APPROVED_BY,
        v.ApprovedDate                                    AS APPROVED_DATE,
        ISNULL(bills.BillReferences, N'')                 AS BILL_REFERENCES,
        ISNULL(v.ReferenceNo, N'')                        AS REFERENCE_NO,
        CAST(@UserId AS BIGINT)                           AS USER_ID
    FROM accounting.Voucher v
    INNER JOIN accounting.VoucherType vt ON vt.VoucherTypeId = v.VoucherTypeId
    INNER JOIN accounting.Company c ON c.CompanyId = v.CompanyId
    LEFT JOIN accounting.PaymentMode p ON p.PaymentModeId = v.PaymentModeId
    LEFT JOIN accounting.AppUser creator ON creator.UserId = v.CreatedBy
    LEFT JOIN accounting.AppUser approver ON approver.UserId = v.ApprovedBy
    INNER JOIN (
        SELECT LTRIM(RTRIM(value)) AS TypeCode
        FROM STRING_SPLIT(@VoucherTypeCodes, N',')
        WHERE LTRIM(RTRIM(value)) <> N''
    ) typeFilter ON vt.TypeCode = typeFilter.TypeCode
    OUTER APPLY (
        SELECT SUM(vl.CreditAmount) AS PaymentAmount
        FROM accounting.VoucherLine vl
        INNER JOIN accounting.Account a ON a.AccountId = vl.AccountId AND a.CompanyId = v.CompanyId
        INNER JOIN accounting.AccountMap m ON m.AccountMapId = a.AccountMapId
        WHERE vl.VoucherId = v.VoucherId
          AND vl.CreditAmount > 0
          AND m.MapCode IN (N'0004', N'0128', N'0129', N'0135')
    ) amt
    OUTER APPLY (
        SELECT TOP (1)
            a.AccountCode,
            a.AccountName
        FROM accounting.VoucherLine vl
        INNER JOIN accounting.Account a ON a.AccountId = vl.AccountId AND a.CompanyId = v.CompanyId
        INNER JOIN accounting.AccountMap m ON m.AccountMapId = a.AccountMapId
        WHERE vl.VoucherId = v.VoucherId
          AND vl.CreditAmount > 0
          AND m.MapCode IN (N'0004', N'0128', N'0129', N'0135')
        ORDER BY vl.CreditAmount DESC, vl.VoucherLineId
    ) paidFrom
    OUTER APPLY (
        SELECT STRING_AGG(x.AccountName, N'; ') WITHIN GROUP (ORDER BY x.AccountName) AS DebitAccountNames
        FROM (
            SELECT DISTINCT a.AccountName
            FROM accounting.VoucherLine vl
            INNER JOIN accounting.Account a ON a.AccountId = vl.AccountId AND a.CompanyId = v.CompanyId
            INNER JOIN accounting.AccountMap m ON m.AccountMapId = a.AccountMapId
            WHERE vl.VoucherId = v.VoucherId
              AND vl.DebitAmount > 0
              AND m.MapCode NOT IN (N'0004', N'0128', N'0129', N'0135')
        ) x
    ) payee
    OUTER APPLY (
        SELECT STRING_AGG(x.RefText, N'; ') WITHIN GROUP (ORDER BY x.RefText) AS BillReferences
        FROM (
            SELECT DISTINCT
                LTRIM(RTRIM(
                    CASE
                        WHEN ISNULL(vl.BillNo, N'') <> N'' AND ISNULL(vl.BillReferenceNo, N'') <> N''
                            THEN vl.BillNo + N' (' + vl.BillReferenceNo + N')'
                        WHEN ISNULL(vl.BillNo, N'') <> N'' THEN vl.BillNo
                        ELSE vl.BillReferenceNo
                    END)) AS RefText
            FROM accounting.VoucherLine vl
            WHERE vl.VoucherId = v.VoucherId
              AND (ISNULL(vl.BillNo, N'') <> N'' OR ISNULL(vl.BillReferenceNo, N'') <> N'')
        ) x
        WHERE x.RefText <> N''
    ) bills
    WHERE v.CompanyId = @CompanyId
      AND (@VoucherStatus IS NULL OR @VoucherStatus = N'' OR v.VoucherStatus = @VoucherStatus)
      AND (@FromDate IS NULL OR v.PostDate >= @FromDate)
      AND (@ToDate IS NULL OR v.PostDate <= @ToDate)
    ORDER BY v.PostDate, v.PostNo, v.VoucherId;
END;