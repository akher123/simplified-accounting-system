
CREATE   PROCEDURE accounting.UpdateCurrency
    @CurrencyId     BIGINT,
    @CompanyId      BIGINT,
    @CurrencyCode   NVARCHAR(40),
    @CurrencyName   NVARCHAR(200),
    @ExchangeRate   DECIMAL(18, 6),
    @Remarks        NVARCHAR(500) = NULL,
    @Success        BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @CurrencyId <= 0 OR @CompanyId <= 0
       OR LTRIM(RTRIM(ISNULL(@CurrencyCode, N''))) = N''
       OR LTRIM(RTRIM(ISNULL(@CurrencyName, N''))) = N''
       OR @ExchangeRate IS NULL
       OR @ExchangeRate <= 0
        RETURN;

    BEGIN TRY
        UPDATE accounting.Currency
        SET
            CompanyId     = @CompanyId,
            CurrencyCode  = @CurrencyCode,
            CurrencyName  = @CurrencyName,
            ExchangeRate  = @ExchangeRate,
            Remarks       = @Remarks
        WHERE CurrencyId = @CurrencyId;

        SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2627, 2601)
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END