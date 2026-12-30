
CREATE   PROCEDURE accounting.UpdateCostCenter
    @CostCenterId        BIGINT,
    @CompanyId           BIGINT,
    @CostCenterGroupId   BIGINT,
    @CostCenterName      NVARCHAR(150),
    @Remarks             NVARCHAR(250) = NULL,
    @Success             BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @CostCenterId <= 0 OR @CompanyId <= 0 OR @CostCenterGroupId <= 0
       OR LTRIM(RTRIM(ISNULL(@CostCenterName, N''))) = N''
        RETURN;

    IF NOT EXISTS (
        SELECT 1 FROM accounting.CostCenterGroup
        WHERE CostCenterGroupId = @CostCenterGroupId AND CompanyId = @CompanyId
    )
        RETURN;

    BEGIN TRY
        UPDATE accounting.CostCenter
        SET
            CompanyId         = @CompanyId,
            CostCenterGroupId = @CostCenterGroupId,
            CostCenterName    = @CostCenterName,
            Remarks           = @Remarks
        WHERE CostCenterId = @CostCenterId;

        SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2627, 2601)
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END