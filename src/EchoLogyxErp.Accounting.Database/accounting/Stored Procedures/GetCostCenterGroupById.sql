
CREATE   PROCEDURE accounting.GetCostCenterGroupById
    @CostCenterGroupId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CostCenterGroupId,
        CompanyId,
        GroupName,
        Remarks
    FROM accounting.CostCenterGroup
    WHERE CostCenterGroupId = @CostCenterGroupId;
END