
CREATE   PROCEDURE accounting.CreateAccountMain
    @CompanyId       BIGINT,
    @AccountClassId  BIGINT,
    @MainName        NVARCHAR(150),
    @AccountMainId   BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @AccountMainId = 0;

    IF @CompanyId <= 0 OR @AccountClassId <= 0 OR LTRIM(RTRIM(ISNULL(@MainName, N''))) = N''
        RETURN;

    IF NOT EXISTS (
        SELECT 1 FROM accounting.AccountClass
        WHERE AccountClassId = @AccountClassId AND CompanyId = @CompanyId
    )
        RETURN;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Next INT;
        SELECT @Next = ISNULL(MAX(TRY_CAST(MainCode AS INT)), 0) + 1
        FROM accounting.AccountMain WITH (UPDLOCK, HOLDLOCK)
        WHERE CompanyId = @CompanyId AND AccountClassId = @AccountClassId;

        IF @Next > 99
        BEGIN
            ROLLBACK TRANSACTION;
            RETURN;
        END

        DECLARE @MainCode NVARCHAR(2) = RIGHT(N'0' + CAST(@Next AS NVARCHAR(10)), 2);

        INSERT INTO accounting.AccountMain (CompanyId, AccountClassId, MainCode, MainName)
        VALUES (@CompanyId, @AccountClassId, @MainCode, LTRIM(RTRIM(@MainName)));

        SET @AccountMainId = SCOPE_IDENTITY();
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @AccountMainId = 0;
    END CATCH
END