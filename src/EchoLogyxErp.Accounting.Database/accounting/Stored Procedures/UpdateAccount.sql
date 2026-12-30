
CREATE   PROCEDURE accounting.UpdateAccount
    @AccountId    BIGINT,
    @CompanyId    BIGINT,
    @AccountName  NVARCHAR(150),
    @Success      BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @AccountId <= 0 OR LTRIM(RTRIM(ISNULL(@AccountName, N''))) = N''
        RETURN;

    UPDATE accounting.Account
    SET AccountName = LTRIM(RTRIM(@AccountName))
    WHERE AccountId = @AccountId AND CompanyId = @CompanyId;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END