
CREATE   PROCEDURE accounting.CreateCostCenter
    @CompanyId           BIGINT,
    @CostCenterGroupId   BIGINT,
    @CostCenterName      NVARCHAR(150),
    @Remarks             NVARCHAR(250) = NULL,
    @CostCenterId        BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @CostCenterId = 0;

    IF @CompanyId <= 0 OR @CostCenterGroupId <= 0
       OR LTRIM(RTRIM(ISNULL(@CostCenterName, N''))) = N''
        RETURN;

    IF NOT EXISTS (
        SELECT 1 FROM accounting.CostCenterGroup
        WHERE CostCenterGroupId = @CostCenterGroupId AND CompanyId = @CompanyId
    )
        RETURN;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Next INT;
        DECLARE @AssignedCode VARCHAR(20);

        SELECT @Next = ISNULL(MAX(TRY_CAST(CostCenterCode AS INT)), 0) + 1
        FROM accounting.CostCenter WITH (UPDLOCK, HOLDLOCK)
        WHERE CompanyId = @CompanyId;

        IF @Next > 999
        BEGIN
            ROLLBACK TRANSACTION;
            RETURN;
        END

        SET @AssignedCode = RIGHT(CONCAT('000', CAST(@Next AS VARCHAR(10))), 3);

        INSERT INTO accounting.CostCenter
        (
            CompanyId,
            CostCenterGroupId,
            CostCenterCode,
            CostCenterName,
            Remarks
        )
        VALUES
        (
            @CompanyId,
            @CostCenterGroupId,
            @AssignedCode,
            @CostCenterName,
            @Remarks
        );

        SET @CostCenterId = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        IF ERROR_NUMBER() IN (2627, 2601)
            SET @CostCenterId = 0;
        ELSE
            THROW;
    END CATCH
END