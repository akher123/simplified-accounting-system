
CREATE   PROCEDURE accounting.GetAccountMains
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.AccountMainId,
        m.CompanyId,
        m.AccountClassId,
        m.MainCode,
        m.MainName,
        c.ClassCode
    FROM accounting.AccountMain m
    INNER JOIN accounting.AccountClass c ON c.AccountClassId = m.AccountClassId
    WHERE m.CompanyId = @CompanyId
    ORDER BY c.ClassCode, m.MainCode;
END