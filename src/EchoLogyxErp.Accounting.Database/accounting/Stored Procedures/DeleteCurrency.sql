
CREATE   PROCEDURE accounting.DeleteCurrency
    @CurrencyId BIGINT,
    @Success    BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @CurrencyId <= 0
        RETURN;

    BEGIN TRY
        DELETE FROM accounting.Currency
        WHERE CurrencyId = @CurrencyId;

        SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END