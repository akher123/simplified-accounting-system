
CREATE   PROCEDURE accounting.DeleteAccount
    @AccountId BIGINT,
    @CompanyId BIGINT,
    @Success   BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @AccountId <= 0 OR @CompanyId <= 0
        RETURN;

    IF OBJECT_ID(N'accounting.VoucherLine', N'U') IS NOT NULL
    BEGIN
        IF EXISTS (SELECT 1 FROM accounting.VoucherLine WHERE AccountId = @AccountId)
            RETURN;
    END

    DELETE FROM accounting.Account
    WHERE AccountId = @AccountId AND CompanyId = @CompanyId;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END