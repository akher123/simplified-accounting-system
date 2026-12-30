
CREATE   PROCEDURE accounting.GetBillableMaterialReceives
    @CompanyId         BIGINT,
    @SupplierId        INT,
    @SupplierBillId    BIGINT = NULL,
    @ReceiveDateFrom   DATE = NULL,
    @ReceiveDateTo     DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @SupplierId <= 0
    BEGIN
        RETURN;
    END

    SELECT
        mr.MaterialReceiveId,
        mr.MRRNo,
        mr.BillNo AS InvoiceNo,
        mr.BillDate AS InvoiceDate,
        mr.PoNo,
        mr.ReceiveNo,
        mr.ReceiveDate,
        ISNULL(
            (SELECT SUM(x.Amount) FROM inventory.MaterialReceiveDetail x WHERE x.MaterialReceiveId = mr.MaterialReceiveId),
            0) AS LineTotal,
        CAST(CASE WHEN d.SupplierBillDetailId IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS IsSelected
    FROM inventory.MaterialReceive mr
    LEFT JOIN accounting.SupplierBillDetail d
        ON d.MaterialReceiveId = mr.MaterialReceiveId
        AND (@SupplierBillId IS NOT NULL AND d.SupplierBillId = @SupplierBillId)
    WHERE mr.CompanyId = @CompanyId
      AND mr.SupplierId = @SupplierId
      AND (
            d.SupplierBillDetailId IS NOT NULL
            OR NOT EXISTS (
                SELECT 1 FROM accounting.SupplierBillDetail od
                WHERE od.MaterialReceiveId = mr.MaterialReceiveId)
          )
      AND (
            (@ReceiveDateFrom IS NULL AND @ReceiveDateTo IS NULL)
            OR d.SupplierBillDetailId IS NOT NULL
            OR (
                (@ReceiveDateFrom IS NULL OR mr.ReceiveDate >= @ReceiveDateFrom)
                AND (@ReceiveDateTo IS NULL OR mr.ReceiveDate <= @ReceiveDateTo)
            )
          )
    ORDER BY mr.ReceiveDate DESC, mr.MRRNo DESC;
END