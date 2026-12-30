
CREATE   PROCEDURE inventory.GetMaterialReceiveById
    @MaterialReceiveId BIGINT,
    @CompanyId         BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        mr.MaterialReceiveId,
        mr.MRRNo,
        mr.PoNo,
        mr.CompanyId,
        mr.SupplierId,
        mr.ReceiveNo,
        mr.ReceiveDate,
        mr.BillNo,
        mr.BillDate,
        mr.AccountId,
        mr.Remarks,
        mr.CreatedDate,
        ISNULL(s.SupplierName, N'') AS SupplierName,
        ISNULL(a.AccountCode, N'') AS AccountCode,
        ISNULL(a.AccountName, N'') AS AccountName
    FROM inventory.MaterialReceive mr
    LEFT JOIN accounting.Supplier s ON s.SupplierID = mr.SupplierId
    LEFT JOIN accounting.Account a ON a.AccountId = mr.AccountId
    WHERE mr.MaterialReceiveId = @MaterialReceiveId
      AND mr.CompanyId = @CompanyId;
END