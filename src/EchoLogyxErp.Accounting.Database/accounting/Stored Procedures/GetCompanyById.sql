
CREATE   PROCEDURE accounting.GetCompanyById
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CompanyId,
        CompanyCode,
        CompanyName,
        Description,
        Prefix,
        Address,
        CreatedBy,
        CreatedDate,
        UpdatedBy,
        UpdatedDate
    FROM accounting.Company
    WHERE CompanyId = @CompanyId;
END