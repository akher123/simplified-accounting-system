
CREATE   PROCEDURE accounting.CreateAccount
    @CompanyId     BIGINT,
    @AccountMapId  BIGINT,
    @AccountName   NVARCHAR(150),
    @AccountId     BIGINT OUTPUT,
    @ErrorMessage  NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @AccountId = 0;
    SET @ErrorMessage = NULL;

    IF @CompanyId <= 0 OR @AccountMapId <= 0
    BEGIN
        SET @ErrorMessage = N'Company and map class are required.';
        RETURN;
    END

    IF LTRIM(RTRIM(ISNULL(@AccountName, N''))) = N''
    BEGIN
        SET @ErrorMessage = N'Account name is required.';
        RETURN;
    END

    DECLARE @AccountMainId BIGINT;
    DECLARE @ClassCode NVARCHAR(2);
    DECLARE @MainCode NVARCHAR(2);

    SELECT
        @AccountMainId = m.AccountMainId,
        @MainCode = main.MainCode,
        @ClassCode = c.ClassCode
    FROM accounting.AccountMap m
    INNER JOIN accounting.AccountMain main ON main.AccountMainId = m.AccountMainId
    INNER JOIN accounting.AccountClass c ON c.AccountClassId = main.AccountClassId
    WHERE m.AccountMapId = @AccountMapId AND m.CompanyId = @CompanyId;

    IF @AccountMainId IS NULL
    BEGIN
        SET @ErrorMessage = N'Map class was not found for the selected company.';
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM accounting.AccountMap
        WHERE ParentAccountMapId = @AccountMapId AND CompanyId = @CompanyId
    )
    BEGIN
        SET @ErrorMessage = N'Cannot add an account head under a map that has child maps. Select a leaf map.';
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Next INT;
        SELECT @Next = ISNULL(MAX(TRY_CAST(SerialNo AS INT)), 0) + 1
        FROM accounting.Account WITH (UPDLOCK, HOLDLOCK)
        WHERE CompanyId = @CompanyId AND AccountMainId = @AccountMainId;

        IF @Next > 9999
        BEGIN
            ROLLBACK TRANSACTION;
            SET @ErrorMessage = N'Account code sequence is full (9999) for this main group.';
            RETURN;
        END

        DECLARE @SerialNo NVARCHAR(4) = RIGHT(N'0000' + CAST(@Next AS NVARCHAR(10)), 4);
        DECLARE @AccountCode NVARCHAR(20) = @ClassCode + @MainCode + @SerialNo;

        INSERT INTO accounting.Account (CompanyId, AccountMainId, AccountMapId, AccountCode, AccountName, SerialNo)
        VALUES (@CompanyId, @AccountMainId, @AccountMapId, @AccountCode, LTRIM(RTRIM(@AccountName)), @SerialNo);

        SET @AccountId = SCOPE_IDENTITY();
        SET @ErrorMessage = NULL;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @AccountId = 0;
        SET @ErrorMessage = LEFT(ERROR_MESSAGE(), 500);
    END CATCH
END