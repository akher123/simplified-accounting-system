
CREATE   PROCEDURE accounting.CreateCurrency
    @CompanyId      BIGINT,
    @CurrencyCode   NVARCHAR(40),
    @CurrencyName   NVARCHAR(200),
    @ExchangeRate   DECIMAL(18, 6),
    @Remarks        NVARCHAR(500) = NULL,
    @CurrencyId     BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @CurrencyId = 0;

    IF @CompanyId <= 0
       OR LTRIM(RTRIM(ISNULL(@CurrencyCode, N''))) = N''
       OR LTRIM(RTRIM(ISNULL(@CurrencyName, N''))) = N''
       OR @ExchangeRate IS NULL
       OR @ExchangeRate <= 0
        RETURN;

    BEGIN TRY
        INSERT INTO accounting.Currency (CompanyId, CurrencyCode, CurrencyName, ExchangeRate, Remarks)
        VALUES (@CompanyId, @CurrencyCode, @CurrencyName, @ExchangeRate, @Remarks);

        SET @CurrencyId = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2627, 2601)
            SET @CurrencyId = 0;
        ELSE
            THROW;
    END CATCH
END