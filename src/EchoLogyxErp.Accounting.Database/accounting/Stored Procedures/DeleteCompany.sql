
CREATE   PROCEDURE accounting.DeleteCompany
    @CompanyId BIGINT,
    @Success   BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM accounting.Company
    WHERE CompanyId = @CompanyId;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END