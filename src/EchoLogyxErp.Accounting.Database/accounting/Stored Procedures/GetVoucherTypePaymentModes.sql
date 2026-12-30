
CREATE   PROCEDURE accounting.GetVoucherTypePaymentModes
    @CompanyId      BIGINT,
    @VoucherTypeId  BIGINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.VoucherTypePaymentModeId,
        m.CompanyId,
        m.VoucherTypeId,
        vt.TypeCode,
        vt.TypeName,
        m.PaymentModeId,
        pm.ModeCode,
        pm.ModeName
    FROM accounting.VoucherTypePaymentMode m
    INNER JOIN accounting.VoucherType vt ON vt.VoucherTypeId = m.VoucherTypeId
    INNER JOIN accounting.PaymentMode pm ON pm.PaymentModeId = m.PaymentModeId
    WHERE m.CompanyId = @CompanyId
      AND (@VoucherTypeId IS NULL OR m.VoucherTypeId = @VoucherTypeId)
    ORDER BY vt.TypeCode, pm.ModeCode;
END