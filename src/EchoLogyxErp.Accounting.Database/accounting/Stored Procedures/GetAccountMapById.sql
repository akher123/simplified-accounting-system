
CREATE   PROCEDURE accounting.GetAccountMapById
    @AccountMapId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT AccountMapId, CompanyId, AccountMainId, ParentAccountMapId, MapCode, MapName
    FROM accounting.AccountMap
    WHERE AccountMapId = @AccountMapId;
END