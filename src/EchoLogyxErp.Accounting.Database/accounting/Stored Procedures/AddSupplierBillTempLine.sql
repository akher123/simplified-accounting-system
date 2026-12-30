
CREATE   PROCEDURE accounting.AddSupplierBillTempLine
    @CompanyId               BIGINT,
    @UserId                  BIGINT,
    @SupplierBillId          BIGINT = NULL,
    @SupplierId              INT,
    @MaterialReceiveLineId   BIGINT,
    @Description             NVARCHAR(250) = NULL,
    @Quantity                DECIMAL(18, 4) = NULL,
    @Rate                    DECIMAL(18, 6) = NULL,
    @Amount                  DECIMAL(18, 2) = NULL,
    @Success                 BIT OUTPUT,
    @Message                 NVARCHAR(500) OUTPUT,
    @SavedTempLineId         BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;
    SET @SavedTempLineId = 0;

    DECLARE @MrCompanyId BIGINT;
    DECLARE @MrSupplierId INT;
    DECLARE @ProductName NVARCHAR(200);
    DECLARE @SrcQty DECIMAL(18, 4);
    DECLARE @SrcRate DECIMAL(18, 6);
    DECLARE @SrcAmount DECIMAL(18, 2);
    DECLARE @SrcCostCenterId BIGINT;
    DECLARE @SrcInventoryAccountId BIGINT;
    DECLARE @HeaderInventoryAccountId BIGINT;
    DECLARE @LineNo INT;
    DECLARE @ExistingSupplierId INT;

    SELECT
        @MrCompanyId = mr.CompanyId,
        @MrSupplierId = mr.SupplierId,
        @ProductName = mrl.ProductName,
        @SrcQty = mrl.Quantity,
        @SrcRate = mrl.Rate,
        @SrcAmount = mrl.Amount,
        @SrcCostCenterId = mrl.CostCenterId,
        @SrcInventoryAccountId = COALESCE(mrl.InventoryAccountId, mr.InventoryAccountId),
        @HeaderInventoryAccountId = mr.InventoryAccountId
    FROM accounting.MaterialReceiveLine mrl
    INNER JOIN accounting.MaterialReceive mr ON mr.MaterialReceiveId = mrl.MaterialReceiveId
    WHERE mrl.MaterialReceiveLineId = @MaterialReceiveLineId;

    IF @MrCompanyId IS NULL
    BEGIN
        SET @Message = N'Material receive line not found';
        RETURN;
    END

    IF @MrCompanyId <> @CompanyId
    BEGIN
        SET @Message = N'Receive line belongs to another company';
        RETURN;
    END

    IF @MrSupplierId <> @SupplierId
    BEGIN
        SET @Message = N'Receive line supplier does not match the bill supplier';
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM accounting.MaterialReceiveLine
        WHERE MaterialReceiveLineId = @MaterialReceiveLineId AND IsBilled = 1
    )
    BEGIN
        SET @Message = N'Receive line is already billed';
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM accounting.SupplierBillLine bl
        INNER JOIN accounting.SupplierBill b ON b.SupplierBillId = bl.SupplierBillId
        WHERE bl.MaterialReceiveLineId = @MaterialReceiveLineId
          AND b.BillStatus IN (N'Draft', N'Submitted')
          AND (@SupplierBillId IS NULL OR b.SupplierBillId <> @SupplierBillId)
    )
    BEGIN
        SET @Message = N'Receive line is already on another supplier bill';
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM accounting.SupplierBillTempLine
        WHERE CompanyId = @CompanyId
          AND UserId = @UserId
          AND MaterialReceiveLineId = @MaterialReceiveLineId
    )
    BEGIN
        SET @Message = N'Receive line is already in your bill workspace';
        RETURN;
    END

    SELECT TOP 1 @ExistingSupplierId = SupplierId
    FROM accounting.SupplierBillTempLine
    WHERE CompanyId = @CompanyId AND UserId = @UserId;

    IF @ExistingSupplierId IS NOT NULL AND @ExistingSupplierId <> @SupplierId
    BEGIN
        SET @Message = N'All lines on a bill must be for the same supplier';
        RETURN;
    END

    IF @SupplierBillId IS NOT NULL
       AND NOT EXISTS (
           SELECT 1
           FROM accounting.SupplierBill
           WHERE SupplierBillId = @SupplierBillId
             AND CompanyId = @CompanyId
             AND BillStatus = N'Draft'
             AND SupplierId = @SupplierId
       )
    BEGIN
        SET @Message = N'Draft supplier bill not found or supplier mismatch';
        RETURN;
    END

    SET @LineNo = ISNULL((
        SELECT MAX([LineNo])
        FROM accounting.SupplierBillTempLine
        WHERE CompanyId = @CompanyId AND UserId = @UserId
    ), 0) + 1;

    IF @Quantity IS NULL SET @Quantity = @SrcQty;
    IF @Rate IS NULL SET @Rate = @SrcRate;
    IF @Amount IS NULL SET @Amount = @SrcAmount;
    IF @Description IS NULL OR @Description = N'' SET @Description = @ProductName;

    INSERT INTO accounting.SupplierBillTempLine (
        CompanyId, UserId, SupplierBillId, SupplierId, MaterialReceiveLineId,
        [LineNo], Description, Quantity, Rate, Amount, CostCenterId, InventoryAccountId
    )
    VALUES (
        @CompanyId, @UserId, @SupplierBillId, @SupplierId, @MaterialReceiveLineId,
        @LineNo, @Description, @Quantity, @Rate, @Amount,
        @SrcCostCenterId, @SrcInventoryAccountId
    );

    SET @SavedTempLineId = SCOPE_IDENTITY();
    SET @Success = 1;
    SET @Message = N'Line added to workspace';
END