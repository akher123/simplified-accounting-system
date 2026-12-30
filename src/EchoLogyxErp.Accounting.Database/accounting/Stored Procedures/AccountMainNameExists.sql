
CREATE   PROCEDURE accounting.AccountMainNameExists
    @CompanyId      BIGINT,
    @MainName       NVARCHAR(150),
    @ExcludeMainId  BIGINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CASE WHEN EXISTS (
        SELECT 1 FROM accounting.AccountMain
        WHERE CompanyId = @CompanyId
          AND MainName = @MainName
          AND (@ExcludeMainId IS NULL OR AccountMainId <> @ExcludeMainId)
    ) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END;
END