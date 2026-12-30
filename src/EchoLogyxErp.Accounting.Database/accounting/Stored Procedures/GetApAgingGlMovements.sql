
CREATE   PROCEDURE accounting.GetApAgingGlMovements
    @CompanyId   BIGINT,
    @UserId      BIGINT,
    @AsOfDate    DATE,
    @SupplierId  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @CompanyId IS NULL OR @CompanyId <= 0
    BEGIN
        RAISERROR(N'CompanyId is required.', 16, 1);
        RETURN;
    END;

    IF @AsOfDate IS NULL
    BEGIN
        RAISERROR(N'AsOfDate is required.', 16, 1);
        RETURN;
    END;

    DECLARE @PayableAccountMainId BIGINT = 16;
    DECLARE @compName NVARCHAR(200);
    DECLARE @compAddr NVARCHAR(500);

    SELECT
        @compName = c.CompanyName,
        @compAddr = c.Address
    FROM accounting.Company c
    WHERE c.CompanyId = @CompanyId;

    SELECT
        @compName                                         AS COMP_NAME,
        @compAddr                                         AS COMP_ADDRESS,
        CAST(@AsOfDate AS DATETIME)                      AS AS_OF_DATE,
        CAST(@UserId AS BIGINT)                          AS USER_ID,
        s.SupplierID                                     AS SUPPLIER_ID,
        a.AccountCode                                    AS SUPPLIER_CODE,
        s.SupplierName                                   AS SUPPLIER_NAME,
        vl.VoucherLineId                                 AS VOUCHER_LINE_ID,
        CAST(v.PostDate AS DATETIME)                     AS POST_DATE,
        CAST(COALESCE(vl.BillDate, v.PostDate) AS DATE)  AS AGING_DATE,
        vl.DebitAmount                                   AS DEBIT_AMOUNT,
        vl.CreditAmount                                  AS CREDIT_AMOUNT
    FROM accounting.Supplier s
    INNER JOIN accounting.Account a
        ON a.AccountId = s.PayableAccountId
       AND a.CompanyId = @CompanyId
       AND a.AccountMainId = @PayableAccountMainId
    INNER JOIN accounting.VoucherLine vl
        ON vl.AccountId = s.PayableAccountId
    INNER JOIN accounting.Voucher v
        ON v.VoucherId = vl.VoucherId
       AND v.CompanyId = @CompanyId
    WHERE s.PayableAccountId IS NOT NULL
      AND (s.IsActive = 1 OR s.IsActive IS NULL)
      AND (@SupplierId IS NULL OR s.SupplierID = @SupplierId)
      AND v.VoucherStatus = N'Approved'
      AND v.PostDate <= @AsOfDate
      AND (vl.DebitAmount <> 0 OR vl.CreditAmount <> 0)
    ORDER BY s.SupplierID, v.PostDate, vl.VoucherLineId;
END;