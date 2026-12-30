
CREATE   PROCEDURE accounting.CreateCostCenterGroup
    @CompanyId           BIGINT,
    @GroupName           NVARCHAR(150),
    @Remarks             NVARCHAR(250) = NULL,
    @CostCenterGroupId   BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @CostCenterGroupId = 0;

    IF @CompanyId <= 0 OR LTRIM(RTRIM(ISNULL(@GroupName, N''))) = N''
        RETURN;

    BEGIN TRY
        INSERT INTO accounting.CostCenterGroup (CompanyId, GroupName, Remarks)
        VALUES (@CompanyId, @GroupName, @Remarks);

        SET @CostCenterGroupId = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2627, 2601)
            SET @CostCenterGroupId = 0;
        ELSE
            THROW;
    END CATCH
END