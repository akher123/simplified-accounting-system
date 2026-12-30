
CREATE   PROCEDURE accounting.UpdateAccountMap
    @AccountMapId BIGINT,
    @CompanyId    BIGINT,
    @MapName      NVARCHAR(150),
    @Success      BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @AccountMapId <= 0 OR LTRIM(RTRIM(ISNULL(@MapName, N''))) = N''
        RETURN;

    UPDATE accounting.AccountMap
    SET MapName = LTRIM(RTRIM(@MapName))
    WHERE AccountMapId = @AccountMapId AND CompanyId = @CompanyId;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END