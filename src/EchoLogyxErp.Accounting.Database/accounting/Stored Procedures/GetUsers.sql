

CREATE   PROCEDURE accounting.GetUsers
    @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.UserId,
        u.UserName,
        u.DisplayName,
        u.Email,
        u.RoleId,
        r.RoleCode,
        r.RoleName,
        u.CompanyId,
        c.CompanyName,
        u.IsActive,
        u.LastLoginDate,
        u.CreatedBy,
        u.CreatedDate,
        u.UpdatedBy,
        u.UpdatedDate
    FROM accounting.AppUser AS u
    INNER JOIN accounting.Role AS r ON r.RoleId = u.RoleId
    INNER JOIN accounting.Company AS c ON c.CompanyId = u.CompanyId
    WHERE @IncludeInactive = 1 OR u.IsActive = 1
    ORDER BY u.UserName;
END