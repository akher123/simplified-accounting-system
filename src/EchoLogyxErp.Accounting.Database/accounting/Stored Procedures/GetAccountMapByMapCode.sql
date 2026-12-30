
CREATE   PROCEDURE accounting.GetAccountMapByMapCode
    @CompanyId BIGINT,
    @MapCode   NVARCHAR(4)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT AccountMapId, CompanyId, AccountMainId, ParentAccountMapId, MapCode, MapName
    FROM accounting.AccountMap
    WHERE CompanyId = @CompanyId AND MapCode = @MapCode;
END