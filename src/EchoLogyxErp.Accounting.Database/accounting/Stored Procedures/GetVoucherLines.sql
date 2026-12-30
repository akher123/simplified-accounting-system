
CREATE   PROCEDURE accounting.GetVoucherLines
    @VoucherId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        vl.VoucherLineId,
        vl.VoucherId,
        vl.AccountId,
        a.AccountCode,
        a.AccountName,
        vl.CostCenterId,
        cc.CostCenterName,
        vl.CurrencyId,
        vl.DebitAmount,
        vl.CreditAmount,
        vl.Description,
        vl.ExchangeRate,
        vl.BillNo,
        vl.BillReferenceNo,
        vl.BillDetailNo,
        vl.BillKey
    FROM accounting.VoucherLine vl
    INNER JOIN accounting.Account a ON a.AccountId = vl.AccountId
    INNER JOIN accounting.CostCenter cc ON cc.CostCenterId = vl.CostCenterId
    WHERE vl.VoucherId = @VoucherId
    ORDER BY vl.VoucherLineId;
END