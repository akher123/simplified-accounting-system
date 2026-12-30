
CREATE   PROCEDURE accounting.UpdateAccountMain
    @AccountMainId BIGINT,
    @CompanyId     BIGINT,
    @MainName      NVARCHAR(150),
    @Success       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @AccountMainId <= 0 OR LTRIM(RTRIM(ISNULL(@MainName, N''))) = N''
        RETURN;

    UPDATE accounting.AccountMain
    SET MainName = LTRIM(RTRIM(@MainName))
    WHERE AccountMainId = @AccountMainId AND CompanyId = @CompanyId;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END