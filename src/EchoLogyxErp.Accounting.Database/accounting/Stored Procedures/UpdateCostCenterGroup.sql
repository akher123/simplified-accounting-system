
CREATE   PROCEDURE accounting.UpdateCostCenterGroup
    @CostCenterGroupId BIGINT,
    @CompanyId         BIGINT,
    @GroupName         NVARCHAR(150),
    @Remarks           NVARCHAR(250) = NULL,
    @Success           BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @CostCenterGroupId <= 0 OR @CompanyId <= 0
       OR LTRIM(RTRIM(ISNULL(@GroupName, N''))) = N''
        RETURN;

    BEGIN TRY
        UPDATE accounting.CostCenterGroup
        SET
            CompanyId = @CompanyId,
            GroupName = @GroupName,
            Remarks   = @Remarks
        WHERE CostCenterGroupId = @CostCenterGroupId;

        SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2627, 2601)
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END