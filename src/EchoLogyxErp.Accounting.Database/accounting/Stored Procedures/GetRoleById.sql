
CREATE   PROCEDURE accounting.GetRoleById
    @RoleId BIGINT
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
    WHERE RoleId = @RoleId;
END