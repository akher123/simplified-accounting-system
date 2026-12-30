
CREATE   PROCEDURE accounting.GetAccounts
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.AccountId,
        a.CompanyId,
        a.AccountMainId,
        a.AccountMapId,
        a.AccountCode,
        a.AccountName,
        a.LegacyCode,
        a.SerialNo,
        m.MapCode,
        main.MainCode,
        c.ClassCode
    FROM accounting.Account a
    INNER JOIN accounting.AccountMap m ON m.AccountMapId = a.AccountMapId
    INNER JOIN accounting.AccountMain main ON main.AccountMainId = a.AccountMainId
    INNER JOIN accounting.AccountClass c ON c.AccountClassId = main.AccountClassId
    WHERE a.CompanyId = @CompanyId
    ORDER BY a.AccountCode;
END