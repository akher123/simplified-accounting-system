
CREATE   PROCEDURE accounting.GetAccountCategories
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        AccountCategoryId,
        CompanyId,
        CategoryCode,
        CategoryName
    FROM accounting.AccountCategory
    WHERE CompanyId = @CompanyId
    ORDER BY CategoryCode;
END