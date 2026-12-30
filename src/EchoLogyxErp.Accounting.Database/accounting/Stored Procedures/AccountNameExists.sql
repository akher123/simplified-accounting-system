
CREATE   PROCEDURE accounting.AccountNameExists
    @CompanyId        BIGINT,
    @AccountName      NVARCHAR(150),
    @ExcludeAccountId BIGINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CASE WHEN EXISTS (
        SELECT 1 FROM accounting.Account
        WHERE CompanyId = @CompanyId
          AND AccountName = @AccountName
          AND (@ExcludeAccountId IS NULL OR AccountId <> @ExcludeAccountId)
    ) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END;
END