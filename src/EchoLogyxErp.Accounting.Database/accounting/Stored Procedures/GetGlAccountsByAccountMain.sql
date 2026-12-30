
CREATE   PROCEDURE accounting.GetGlAccountsByAccountMain
    @CompanyId     BIGINT,
    @AccountMainId BIGINT,
    @SearchText    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @CompanyId IS NULL OR @CompanyId <= 0
    BEGIN
        RAISERROR(N'CompanyId is required.', 16, 1);
        RETURN;
    END;

    IF @AccountMainId IS NULL OR @AccountMainId <= 0
    BEGIN
        RAISERROR(N'AccountMainId is required.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM accounting.AccountMain main
        WHERE main.AccountMainId = @AccountMainId AND main.CompanyId = @CompanyId
    )
    BEGIN
        RAISERROR(N'Account main not found for this company.', 16, 1);
        RETURN;
    END;

    DECLARE @term NVARCHAR(200) = LTRIM(RTRIM(ISNULL(@SearchText, N'')));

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
      AND a.AccountMainId = @AccountMainId
      AND (
          @term = N''
          OR a.AccountCode LIKE N'%' + @term + N'%'
          OR a.AccountName LIKE N'%' + @term + N'%'
          OR ISNULL(a.LegacyCode, N'') LIKE N'%' + @term + N'%'
      )
    ORDER BY a.AccountCode;
END