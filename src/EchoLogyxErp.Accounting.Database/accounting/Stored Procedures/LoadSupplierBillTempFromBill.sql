
CREATE   PROCEDURE accounting.LoadSupplierBillTempFromBill
    @SupplierBillId BIGINT,
    @CompanyId      BIGINT,
    @UserId         BIGINT,
    @Success        BIT OUTPUT,
    @Message        NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;

    IF NOT EXISTS (
        SELECT 1
        FROM accounting.SupplierBill
        WHERE SupplierBillId = @SupplierBillId
          AND CompanyId = @CompanyId
          AND BillStatus = N'Draft'
    )
    BEGIN
        SET @Message = N'Only draft bills can be loaded for editing';
        RETURN;
    END

    DELETE FROM accounting.SupplierBillTempLine
    WHERE CompanyId = @CompanyId AND UserId = @UserId;

    INSERT INTO accounting.SupplierBillTempLine (
        CompanyId, UserId, SupplierBillId, SupplierId, MaterialReceiveLineId,
        [LineNo], Description, Quantity, Rate, Amount, CostCenterId, InventoryAccountId
    )
    SELECT
        @CompanyId,
        @UserId,
        @SupplierBillId,
        b.SupplierId,
        bl.MaterialReceiveLineId,
        bl.[LineNo],
        bl.Description,
        bl.Quantity,
        bl.Rate,
        bl.Amount,
        bl.CostCenterId,
        bl.InventoryAccountId
    FROM accounting.SupplierBillLine bl
    INNER JOIN accounting.SupplierBill b ON b.SupplierBillId = bl.SupplierBillId
    WHERE bl.SupplierBillId = @SupplierBillId
      AND b.CompanyId = @CompanyId;

    SET @Success = 1;
    SET @Message = N'Bill lines loaded into workspace';
END