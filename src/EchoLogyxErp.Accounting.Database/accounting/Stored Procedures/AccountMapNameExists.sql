
CREATE   PROCEDURE accounting.AccountMapNameExists
    @CompanyId     BIGINT,
    @MapName       NVARCHAR(150),
    @ExcludeMapId  BIGINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CASE WHEN EXISTS (
        SELECT 1 FROM accounting.AccountMap
        WHERE CompanyId = @CompanyId
          AND MapName = @MapName
          AND (@ExcludeMapId IS NULL OR AccountMapId <> @ExcludeMapId)
    ) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END;
END