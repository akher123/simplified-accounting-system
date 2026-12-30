
CREATE   PROCEDURE accounting.GetSupplierBillDetails
    @SupplierBillId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.SupplierBillDetailId,
        d.SupplierBillId,
        d.MaterialReceiveId,
        d.Amount,
        mr.MRRNo,
        mr.BillNo AS InvoiceNo,
        mr.BillDate AS InvoiceDate,
        mr.PoNo,
        mr.ReceiveNo,
        mr.ReceiveDate,
        mr.AccountId,
        ISNULL(a.AccountCode, N'') AS AccountCode,
        ISNULL(a.AccountName, N'') AS AccountName
    FROM accounting.SupplierBillDetail d
    INNER JOIN inventory.MaterialReceive mr ON mr.MaterialReceiveId = d.MaterialReceiveId
    LEFT JOIN accounting.Account a ON a.AccountId = mr.AccountId
    WHERE d.SupplierBillId = @SupplierBillId
    ORDER BY mr.ReceiveDate, mr.MRRNo;
END