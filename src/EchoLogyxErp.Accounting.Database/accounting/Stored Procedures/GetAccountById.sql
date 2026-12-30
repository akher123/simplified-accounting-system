
CREATE   PROCEDURE accounting.GetAccountById
    @AccountId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT AccountId, CompanyId, AccountMainId, AccountMapId, AccountCode, AccountName, LegacyCode, SerialNo
    FROM accounting.Account
    WHERE AccountId = @AccountId;
END