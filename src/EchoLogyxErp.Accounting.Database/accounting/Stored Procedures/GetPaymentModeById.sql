
CREATE   PROCEDURE accounting.GetPaymentModeById
    @PaymentModeId BIGINT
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
    WHERE PaymentModeId = @PaymentModeId;
END