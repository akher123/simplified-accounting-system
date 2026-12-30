
CREATE   PROCEDURE accounting.GetCompanies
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
    ORDER BY CompanyName;
END