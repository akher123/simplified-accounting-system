
CREATE   PROCEDURE accounting.GetCurrencyById
    @CurrencyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CurrencyId,
        CompanyId,
        CurrencyCode,
        CurrencyName,
        ExchangeRate,
        Remarks
    FROM accounting.Currency
    WHERE CurrencyId = @CurrencyId;
END