
CREATE   PROCEDURE accounting.GetVoucherTempLines
    @CompanyId BIGINT,
    @UserId    BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.VoucherTempLineId,
        t.CompanyId,
        t.UserId,
        t.VoucherTypeId,
        t.AccountId,
        a.AccountCode,
        a.AccountName,
        t.CostCenterId,
        cc.CostCenterName,
        t.CurrencyId,
        t.DebitAmount,
        t.CreditAmount,
        t.Description,
        t.ExchangeRate,
        t.BillNo,
        t.BillReferenceNo,
        t.BillDetailNo,
        t.BillKey
    FROM accounting.VoucherTempLine t
    INNER JOIN accounting.Account a ON a.AccountId = t.AccountId
    INNER JOIN accounting.CostCenter cc ON cc.CostCenterId = t.CostCenterId
    WHERE t.CompanyId = @CompanyId AND t.UserId = @UserId
    ORDER BY t.VoucherTempLineId;
END