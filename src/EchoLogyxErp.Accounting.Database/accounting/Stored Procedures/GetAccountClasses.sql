
CREATE   PROCEDURE accounting.GetAccountClasses
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.AccountClassId,
        c.CompanyId,
        c.AccountCategoryId,
        c.ClassCode,
        c.ClassName,
        cat.CategoryCode
    FROM accounting.AccountClass c
    INNER JOIN accounting.AccountCategory cat
        ON cat.AccountCategoryId = c.AccountCategoryId AND cat.CompanyId = c.CompanyId
  WHERE c.CompanyId = @CompanyId
    ORDER BY cat.CategoryCode, c.ClassCode;
END