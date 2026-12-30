
CREATE   PROCEDURE accounting.UpdateUserLastLogin
    @UserId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE accounting.AppUser
    SET LastLoginDate = SYSUTCDATETIME()
    WHERE UserId = @UserId;
END