CREATE PROCEDURE accounting.UpdateUserPassword
    @UserId       BIGINT,
    @PasswordHash NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE accounting.AppUser
    SET PasswordHash = @PasswordHash,
        UpdatedBy    = @UserId,
        UpdatedDate  = SYSUTCDATETIME()
    WHERE UserId = @UserId;
END
