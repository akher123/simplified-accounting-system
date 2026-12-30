
CREATE   PROCEDURE accounting.GetCostCenterGroups
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CostCenterGroupId,
        CompanyId,
        GroupName,
        Remarks
    FROM accounting.CostCenterGroup
    WHERE CompanyId = @CompanyId
    ORDER BY GroupName;
END