
CREATE   PROCEDURE accounting.GetUserByUserName
    @UserName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.UserId,
        u.UserName,
        u.DisplayName,
        u.Email,
        u.PasswordHash,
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
    WHERE u.UserName = @UserName;
END