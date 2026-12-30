
CREATE   PROCEDURE accounting.GetCostCenterById
    @CostCenterId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CostCenterId,
        CompanyId,
        CostCenterGroupId,
        CostCenterCode,
        CostCenterName,
        Remarks
    FROM accounting.CostCenter
    WHERE CostCenterId = @CostCenterId;
END