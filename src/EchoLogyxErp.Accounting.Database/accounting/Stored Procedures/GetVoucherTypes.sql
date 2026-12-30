
CREATE   PROCEDURE accounting.GetVoucherTypes
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        VoucherTypeId,
        TypeCode,
        TypeName,
        Remarks
    FROM accounting.VoucherType
    ORDER BY TypeName;
END