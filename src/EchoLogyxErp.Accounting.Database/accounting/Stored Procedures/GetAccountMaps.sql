
CREATE   PROCEDURE accounting.GetAccountMaps
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.AccountMapId,
        m.CompanyId,
        m.AccountMainId,
        m.ParentAccountMapId,
        m.MapCode,
        m.MapName,
        main.MainCode,
        c.ClassCode,
        ISNULL(p.MapCode, N'0000') AS ParentMapCode
    FROM accounting.AccountMap m
    INNER JOIN accounting.AccountMain main ON main.AccountMainId = m.AccountMainId
    INNER JOIN accounting.AccountClass c ON c.AccountClassId = main.AccountClassId
    LEFT JOIN accounting.AccountMap p ON p.AccountMapId = m.ParentAccountMapId
    WHERE m.CompanyId = @CompanyId
    ORDER BY c.ClassCode, main.MainCode, m.MapCode;
END