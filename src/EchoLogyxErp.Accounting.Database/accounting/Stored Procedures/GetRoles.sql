
CREATE   PROCEDURE accounting.GetRoles
    @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RoleId,
        RoleCode,
        RoleName,
        Description,
        IsActive
    FROM accounting.Role
    WHERE @IncludeInactive = 1 OR IsActive = 1
    ORDER BY RoleName;
END