
CREATE   PROCEDURE accounting.DeleteCostCenterGroup
    @CostCenterGroupId BIGINT,
    @Success           BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @CostCenterGroupId <= 0
        RETURN;

    IF EXISTS (
        SELECT 1 FROM accounting.CostCenter
        WHERE CostCenterGroupId = @CostCenterGroupId
    )
        RETURN;

    BEGIN TRY
        DELETE FROM accounting.CostCenterGroup
        WHERE CostCenterGroupId = @CostCenterGroupId;

        SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END