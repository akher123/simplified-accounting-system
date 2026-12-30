
CREATE   PROCEDURE accounting.UpdateUser
    @UserId           BIGINT,
    @UserName         NVARCHAR(100),
    @DisplayName      NVARCHAR(200),
    @Email            NVARCHAR(256) = NULL,
    @PasswordHash     NVARCHAR(500) = NULL,
    @UpdatePassword   BIT,
    @RoleId           BIGINT,
    @CompanyId        BIGINT,
    @IsActive         BIT,
    @UpdatedBy        BIGINT,
    @Success          BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @CompanyId <= 0
    BEGIN
        SET @Success = 0;
        RETURN;
    END

    UPDATE accounting.AppUser
    SET
        UserName     = @UserName,
        DisplayName  = @DisplayName,
        Email        = @Email,
        PasswordHash = CASE WHEN @UpdatePassword = 1 THEN @PasswordHash ELSE PasswordHash END,
        RoleId       = @RoleId,
        CompanyId    = @CompanyId,
        IsActive     = @IsActive,
        UpdatedBy    = @UpdatedBy,
        UpdatedDate  = SYSUTCDATETIME()
    WHERE UserId = @UserId;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END