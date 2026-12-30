
CREATE   PROCEDURE accounting.CreateAccountMap
    @CompanyId            BIGINT,
    @AccountMainId        BIGINT,
    @ParentAccountMapId   BIGINT = NULL,
    @MapName              NVARCHAR(150),
    @AccountMapId         BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @AccountMapId = 0;

    IF @CompanyId <= 0 OR @AccountMainId <= 0 OR LTRIM(RTRIM(ISNULL(@MapName, N''))) = N''
        RETURN;

    IF NOT EXISTS (
        SELECT 1 FROM accounting.AccountMain
        WHERE AccountMainId = @AccountMainId AND CompanyId = @CompanyId
    )
        RETURN;

    IF @ParentAccountMapId IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM accounting.AccountMap
        WHERE AccountMapId = @ParentAccountMapId AND CompanyId = @CompanyId AND AccountMainId = @AccountMainId
    )
        RETURN;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Next INT;
        SELECT @Next = ISNULL(MAX(TRY_CAST(MapCode AS INT)), 0) + 1
        FROM accounting.AccountMap WITH (UPDLOCK, HOLDLOCK)
        WHERE CompanyId = @CompanyId;

        IF @Next > 9999
        BEGIN
            ROLLBACK TRANSACTION;
            RETURN;
        END

        DECLARE @MapCode NVARCHAR(4) = RIGHT(N'0000' + CAST(@Next AS NVARCHAR(10)), 4);

        INSERT INTO accounting.AccountMap (CompanyId, AccountMainId, ParentAccountMapId, MapCode, MapName)
        VALUES (@CompanyId, @AccountMainId, @ParentAccountMapId, @MapCode, LTRIM(RTRIM(@MapName)));

        SET @AccountMapId = SCOPE_IDENTITY();
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @AccountMapId = 0;
    END CATCH
END