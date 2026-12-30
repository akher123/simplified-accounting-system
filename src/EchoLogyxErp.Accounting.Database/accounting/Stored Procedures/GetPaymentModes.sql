
CREATE   PROCEDURE accounting.GetPaymentModes
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PaymentModeId,
        CompanyId,
        ModeName,
        ModeCode,
        ShortName,
        Remarks
    FROM accounting.PaymentMode
    WHERE CompanyId = @CompanyId
    ORDER BY ModeName;
END