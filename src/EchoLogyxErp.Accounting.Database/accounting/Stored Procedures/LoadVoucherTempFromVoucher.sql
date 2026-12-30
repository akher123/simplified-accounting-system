
CREATE   PROCEDURE accounting.LoadVoucherTempFromVoucher
    @VoucherId     BIGINT,
    @CompanyId     BIGINT,
    @UserId        BIGINT,
    @VoucherTypeId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    EXEC accounting.ClearVoucherTempLines @CompanyId = @CompanyId, @UserId = @UserId;

    INSERT INTO accounting.VoucherTempLine
    (
        CompanyId, UserId, VoucherTypeId, AccountId, CostCenterId, CurrencyId,
        DebitAmount, CreditAmount, Description, ExchangeRate,
        BillNo, BillReferenceNo, BillDetailNo, BillKey
    )
    SELECT
        @CompanyId, @UserId, @VoucherTypeId, vl.AccountId, vl.CostCenterId, vl.CurrencyId,
        vl.DebitAmount, vl.CreditAmount, vl.Description, vl.ExchangeRate,
        vl.BillNo, vl.BillReferenceNo, vl.BillDetailNo, vl.BillKey
    FROM accounting.VoucherLine vl
    WHERE vl.VoucherId = @VoucherId;
END