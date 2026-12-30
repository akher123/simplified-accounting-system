
CREATE   PROCEDURE accounting.GetCostCenters
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.CostCenterId,
        c.CompanyId,
        c.CostCenterGroupId,
        c.CostCenterCode,
        c.CostCenterName,
        c.Remarks,
        g.GroupName
    FROM accounting.CostCenter c
    INNER JOIN accounting.CostCenterGroup g ON g.CostCenterGroupId = c.CostCenterGroupId
    WHERE c.CompanyId = @CompanyId
    ORDER BY c.CostCenterCode;
END