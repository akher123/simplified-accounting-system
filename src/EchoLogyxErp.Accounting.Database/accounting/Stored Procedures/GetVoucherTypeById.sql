
CREATE   PROCEDURE accounting.GetVoucherTypeById
    @VoucherTypeId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        VoucherTypeId,
        TypeCode,
        TypeName,
        Remarks
    FROM accounting.VoucherType
    WHERE VoucherTypeId = @VoucherTypeId;
END