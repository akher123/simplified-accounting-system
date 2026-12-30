
CREATE   PROCEDURE accounting.CreateUser
    @UserName     NVARCHAR(100),
    @DisplayName  NVARCHAR(200),
    @Email        NVARCHAR(256) = NULL,
    @PasswordHash NVARCHAR(500),
    @RoleId       BIGINT,
    @CompanyId    BIGINT,
    @IsActive     BIT,
    @CreatedBy    BIGINT,
    @UserId       BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @UserId = 0;

    IF @CompanyId <= 0
        RETURN;

    INSERT INTO accounting.AppUser
    (
        UserName,
        DisplayName,
        Email,
        PasswordHash,
        RoleId,
        CompanyId,
        IsActive,
        CreatedBy,
        UpdatedBy
    )
    VALUES
    (
        @UserName,
        @DisplayName,
        @Email,
        @PasswordHash,
        @RoleId,
        @CompanyId,
        @IsActive,
        @CreatedBy,
        @CreatedBy
    );

    SET @UserId = SCOPE_IDENTITY();
END