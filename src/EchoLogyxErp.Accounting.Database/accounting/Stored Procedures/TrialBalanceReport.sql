
CREATE   PROCEDURE accounting.TrialBalanceReport
    @CompanyId BIGINT,
    @FromDate  DATE,
    @ToDate    DATE,
    @UserId    BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        cls.ClassCode AS AC_CODE,
        mn.MainCode AS MAIN_CODE,
        a.AccountCode AS SUB_CODE,
        a.AccountName AS SUB_NAME,
        ISNULL(opn.Opening, 0) AS OPENING,
        ISNULL(prd.DebitAmount, 0) AS DR_AMT,
        ISNULL(prd.CreditAmount, 0) AS CR_AMT,
        CAST(@UserId AS DECIMAL(18, 2)) AS USER_ID,
        CAST(@FromDate AS DATETIME) AS FROM_DATE,
        CAST(@ToDate AS DATETIME) AS TO_DATE,
        cls.ClassName AS AC_NAME,
        mn.MainName AS MAIN_NAME,
        c.CompanyName AS COMP_NAME,
        c.Address AS COMP_ADDRESS,
        cat.CategoryName AS PRNT_NAME,
        ISNULL(mp.MapName, mn.MainName) AS MAP_NAME,
        mp.MapCode AS MAP_CODE,
        cat.CategoryCode AS PARENT_CODE
    FROM accounting.Account a
    INNER JOIN accounting.Company c ON c.CompanyId = a.CompanyId
    INNER JOIN accounting.AccountMap mp ON mp.AccountMapId = a.AccountMapId
    INNER JOIN accounting.AccountMain mn ON mn.AccountMainId = a.AccountMainId
    INNER JOIN accounting.AccountClass cls ON cls.AccountClassId = mn.AccountClassId
    INNER JOIN accounting.AccountCategory cat ON cat.AccountCategoryId = cls.AccountCategoryId
    LEFT JOIN (
        SELECT vl.AccountId, SUM(vl.DebitAmount - vl.CreditAmount) AS Opening
        FROM accounting.VoucherLine vl
        INNER JOIN accounting.Voucher v ON v.VoucherId = vl.VoucherId
        WHERE v.CompanyId = @CompanyId
          AND v.PostDate < @FromDate
        GROUP BY vl.AccountId
    ) opn ON opn.AccountId = a.AccountId
    LEFT JOIN (
        SELECT vl.AccountId, SUM(vl.DebitAmount) AS DebitAmount, SUM(vl.CreditAmount) AS CreditAmount
        FROM accounting.VoucherLine vl
        INNER JOIN accounting.Voucher v ON v.VoucherId = vl.VoucherId
        WHERE v.CompanyId = @CompanyId
          AND v.PostDate BETWEEN @FromDate AND @ToDate
        GROUP BY vl.AccountId
    ) prd ON prd.AccountId = a.AccountId
    WHERE a.CompanyId = @CompanyId
    ORDER BY cls.ClassCode, mn.MainCode, mp.MapCode, a.AccountCode;
END