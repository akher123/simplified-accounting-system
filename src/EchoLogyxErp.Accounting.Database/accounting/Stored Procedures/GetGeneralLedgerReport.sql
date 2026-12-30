
CREATE   PROCEDURE accounting.GetGeneralLedgerReport
    @CompanyId  BIGINT,
    @UserId     BIGINT,
    @AccountId  BIGINT,
    @FromDate   DATE,
    @ToDate     DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF @CompanyId IS NULL OR @CompanyId <= 0
    BEGIN
        RAISERROR(N'CompanyId is required.', 16, 1);
        RETURN;
    END;

    IF @AccountId IS NULL OR @AccountId <= 0
    BEGIN
        RAISERROR(N'AccountId is required.', 16, 1);
        RETURN;
    END;

    IF @FromDate IS NULL OR @ToDate IS NULL
    BEGIN
        RAISERROR(N'FromDate and ToDate are required.', 16, 1);
        RETURN;
    END;

    IF @FromDate > @ToDate
    BEGIN
        RAISERROR(N'FromDate cannot be after ToDate.', 16, 1);
        RETURN;
    END;

    DECLARE @accountCode NVARCHAR(20);
    DECLARE @accountName NVARCHAR(200);
    DECLARE @compName NVARCHAR(200);
    DECLARE @compAddr NVARCHAR(500);

    SELECT
        @accountCode = a.AccountCode,
        @accountName = a.AccountName
    FROM accounting.Account a
    WHERE a.AccountId = @AccountId AND a.CompanyId = @CompanyId;

    IF @accountCode IS NULL
    BEGIN
        RAISERROR(N'Account not found for this company.', 16, 1);
        RETURN;
    END;

    SELECT
        @compName = c.CompanyName,
        @compAddr = c.Address
    FROM accounting.Company c
    WHERE c.CompanyId = @CompanyId;

    DECLARE @opening DECIMAL(18, 2) = (
        SELECT ISNULL(SUM(vl.DebitAmount - vl.CreditAmount), 0)
        FROM accounting.VoucherLine vl
        INNER JOIN accounting.Voucher v ON v.VoucherId = vl.VoucherId
        WHERE v.CompanyId = @CompanyId
          AND vl.AccountId = @AccountId
          AND v.VoucherStatus = N'Approved'
          AND v.PostDate < @FromDate
    );

    SELECT
        CAST(NULL AS VARCHAR(10))                         AS POST_ID,
        CAST(NULL AS VARCHAR(20))                         AS VOUCHER_NO,
        CAST(@FromDate AS DATETIME)                       AS POST_DATE,
        N'Opening Balance'                              AS DESCRIPTION,
        CAST(0 AS DECIMAL(18, 2))                         AS DR_AMT,
        CAST(0 AS DECIMAL(18, 2))                         AS CR_AMT,
        @opening                                          AS BALANCE,
        CAST(N'' AS NVARCHAR(10))                         AS XSTATUS,
        CAST(@UserId AS DECIMAL(18, 0))                   AS USER_ID,
        CAST(@FromDate AS DATETIME)                       AS FROM_DATE,
        CAST(@ToDate AS DATETIME)                         AS TO_DATE,
        @compName                                         AS COMP_NAME,
        @accountName                                      AS ACCOUNT_NAME,
        @accountCode                                      AS ACCOUNT_CODE,
        @compAddr                                         AS COMP_ADDRESS,
        CAST(NULL AS NVARCHAR(50))                        AS VCH_TYPE,
        @accountName                                      AS SUB_NAME

    UNION ALL

    SELECT
        m.PostNo,
        m.VoucherNo,
        CAST(m.PostDate AS DATETIME),
        ISNULL(vl.Description, m.Description),
        vl.DebitAmount,
        vl.CreditAmount,
        CAST(0 AS DECIMAL(18, 2)),
        CAST(N'' AS NVARCHAR(10)),
        CAST(@UserId AS DECIMAL(18, 0)),
        CAST(@FromDate AS DATETIME),
        CAST(@ToDate AS DATETIME),
        @compName,
        @accountName,
        @accountCode,
        @compAddr,
        t.Remarks,
        @accountName
    FROM accounting.Voucher m
    INNER JOIN accounting.VoucherLine vl ON vl.VoucherId = m.VoucherId
    LEFT JOIN accounting.VoucherType t ON t.VoucherTypeId = m.VoucherTypeId
    WHERE m.CompanyId = @CompanyId
      AND vl.AccountId = @AccountId
      AND m.VoucherStatus = N'Approved'
      AND m.PostDate >= @FromDate
      AND m.PostDate <= @ToDate
    ORDER BY POST_DATE, POST_ID;
END;