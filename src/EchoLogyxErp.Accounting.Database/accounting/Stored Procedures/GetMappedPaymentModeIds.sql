
CREATE   PROCEDURE accounting.GetMappedPaymentModeIds
    @CompanyId     BIGINT,
    @VoucherTypeId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT PaymentModeId
    FROM accounting.VoucherTypePaymentMode
    WHERE CompanyId = @CompanyId
      AND VoucherTypeId = @VoucherTypeId
    ORDER BY PaymentModeId;
END