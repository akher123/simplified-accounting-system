
CREATE   PROCEDURE accounting.GetCurrencies
    @CompanyId BIGINT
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
    WHERE CompanyId = @CompanyId
    ORDER BY CurrencyCode;
END