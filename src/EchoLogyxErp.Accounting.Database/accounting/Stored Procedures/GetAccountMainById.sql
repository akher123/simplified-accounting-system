
CREATE   PROCEDURE accounting.GetAccountMainById
    @AccountMainId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT AccountMainId, CompanyId, AccountClassId, MainCode, MainName
    FROM accounting.AccountMain
    WHERE AccountMainId = @AccountMainId;
END