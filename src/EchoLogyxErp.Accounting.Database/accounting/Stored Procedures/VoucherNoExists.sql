
CREATE   PROCEDURE accounting.VoucherNoExists
    @CompanyId         BIGINT,
    @VoucherTypeId     BIGINT,
    @VoucherNo         VARCHAR(20),
    @ExcludeVoucherId  BIGINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CASE WHEN EXISTS (
        SELECT 1
        FROM accounting.Voucher
        WHERE CompanyId = @CompanyId
          AND VoucherTypeId = @VoucherTypeId
          AND VoucherNo = @VoucherNo
          AND (@ExcludeVoucherId IS NULL OR VoucherId <> @ExcludeVoucherId)
    ) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END;
END