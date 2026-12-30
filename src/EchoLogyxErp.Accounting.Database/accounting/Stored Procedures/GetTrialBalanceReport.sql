
CREATE   PROCEDURE accounting.GetTrialBalanceReport
    @CompanyId BIGINT,
    @UserId    BIGINT,
    @FromDate  DATE,
    @ToDate    DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF @CompanyId IS NULL OR @CompanyId <= 0
    BEGIN
        RAISERROR(N'CompanyId is required.', 16, 1);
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

    SELECT
        cat.CategoryCode                          AS AC_CODE,
        am.MainCode                               AS MAIN_CODE,
        a.SerialNo                                AS SUB_CODE,
        a.AccountName                             AS SUB_NAME,
        CAST(ISNULL(mov.Opening, 0) AS DECIMAL(18, 2)) AS OPENING,
        CAST(ISNULL(mov.DrAmt, 0) AS DECIMAL(18, 2))   AS DR_AMT,
        CAST(ISNULL(mov.CrAmt, 0) AS DECIMAL(18, 2))   AS CR_AMT,
        CAST(@UserId AS DECIMAL(18, 0))          AS USER_ID,
        CAST(@FromDate AS DATETIME)               AS FROM_DATE,
        CAST(@ToDate AS DATETIME)                 AS TO_DATE,
        cls.ClassName                             AS AC_NAME,
        am.MainName                               AS MAIN_NAME,
        c.CompanyName                             AS COMP_NAME,
        c.Address                                 AS COMP_ADDRESS,
        cat.CategoryName                          AS PRNT_NAME,
        mp.MapName                                AS MAP_NAME,
        mp.MapCode                                AS MAP_CODE,
        cat.CategoryCode                          AS PARENT_CODE
    FROM accounting.Account a
    INNER JOIN accounting.Company c
        ON c.CompanyId = a.CompanyId
    INNER JOIN accounting.AccountMain am
        ON am.AccountMainId = a.AccountMainId AND am.CompanyId = a.CompanyId
    INNER JOIN accounting.AccountMap mp
        ON mp.AccountMapId = a.AccountMapId AND mp.CompanyId = a.CompanyId
    INNER JOIN accounting.AccountClass cls
        ON cls.AccountClassId = am.AccountClassId AND cls.CompanyId = a.CompanyId
    INNER JOIN accounting.AccountCategory cat
        ON cat.AccountCategoryId = cls.AccountCategoryId AND cat.CompanyId = a.CompanyId
    LEFT JOIN (
        SELECT
            vl.AccountId,
            SUM(CASE WHEN v.PostDate < @FromDate THEN vl.DebitAmount - vl.CreditAmount ELSE 0 END) AS Opening,
            SUM(CASE WHEN v.PostDate >= @FromDate AND v.PostDate <= @ToDate THEN vl.DebitAmount ELSE 0 END) AS DrAmt,
            SUM(CASE WHEN v.PostDate >= @FromDate AND v.PostDate <= @ToDate THEN vl.CreditAmount ELSE 0 END) AS CrAmt
        FROM accounting.VoucherLine vl
        INNER JOIN accounting.Voucher v ON v.VoucherId = vl.VoucherId
        WHERE v.CompanyId = @CompanyId
          AND v.VoucherStatus = N'Approved'
          AND v.PostDate <= @ToDate
        GROUP BY vl.AccountId
    ) mov ON mov.AccountId = a.AccountId
    WHERE a.CompanyId = @CompanyId
    ORDER BY cat.CategoryCode, am.MainCode, mp.MapCode, a.SerialNo;
END