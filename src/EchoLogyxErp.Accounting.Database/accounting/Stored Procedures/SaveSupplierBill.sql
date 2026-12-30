
CREATE   PROCEDURE accounting.SaveSupplierBill
    @SupplierBillId     BIGINT = NULL,
    @CompanyId          BIGINT,
    @UserId             BIGINT,
    @SupplierId         INT,
    @BillDate           DATE,
    @Remarks            NVARCHAR(250) = NULL,
    @MaterialReceiveIds accounting.SupplierBillMaterialReceiveIdList READONLY,
    @Success            BIT OUTPUT,
    @Message            NVARCHAR(500) OUTPUT,
    @SavedSupplierBillId BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;
    SET @SavedSupplierBillId = 0;

    IF @CompanyId <= 0 OR @UserId <= 0
    BEGIN
        SET @Message = N'Company and user are required.';
        RETURN;
    END

    IF @SupplierId <= 0
    BEGIN
        SET @Message = N'Supplier is required.';
        RETURN;
    END

  IF NOT EXISTS (SELECT 1 FROM @MaterialReceiveIds)
    BEGIN
        SET @Message = N'Select at least one material receive (MRR).';
        RETURN;
    END

    DECLARE @CurrentStatus VARCHAR(20);
    DECLARE @BillNo VARCHAR(20);

    BEGIN TRY
        BEGIN TRANSACTION;

        IF ISNULL(@SupplierBillId, 0) > 0
        BEGIN
            SELECT @CurrentStatus = Status, @BillNo = SupplierBillNo
            FROM accounting.SupplierBill WITH (UPDLOCK, HOLDLOCK)
            WHERE SupplierBillId = @SupplierBillId AND CompanyId = @CompanyId;

            IF @CurrentStatus IS NULL
            BEGIN
                SET @Message = N'Supplier bill not found.';
                ROLLBACK TRANSACTION;
                RETURN;
            END

            IF @CurrentStatus NOT IN (N'Draft', N'Returned')
            BEGIN
                SET @Message = N'Only draft or returned bills can be edited.';
                ROLLBACK TRANSACTION;
                RETURN;
            END
        END
        ELSE
        BEGIN
            SET @CurrentStatus = N'Draft';
            DECLARE @MaxNo VARCHAR(20);
            SELECT @MaxNo = ISNULL(MAX(SupplierBillNo), N'00000000')
            FROM accounting.SupplierBill WITH (TABLOCKX)
            WHERE CompanyId = @CompanyId;
            DECLARE @Num BIGINT = TRY_CAST(@MaxNo AS BIGINT);
            IF @Num IS NULL SET @Num = 0;
            SET @Num = @Num + 1;
            SET @BillNo = RIGHT(REPLICATE(N'0', 8) + CAST(@Num AS VARCHAR(8)), 8);

            INSERT INTO accounting.SupplierBill
            (
                SupplierBillNo, CompanyId, SupplierId, BillDate, TotalAmount, Status, Remarks, CreatedBy, CreatedDate
            )
            VALUES
            (
                @BillNo, @CompanyId, @SupplierId, @BillDate, 0, N'Draft', @Remarks, @UserId, SYSUTCDATETIME()
            );

            SET @SupplierBillId = SCOPE_IDENTITY();
        END

        -- Validate MRR rows: same company & supplier, not billed elsewhere
        IF EXISTS
        (
            SELECT 1
            FROM @MaterialReceiveIds ids
            LEFT JOIN inventory.MaterialReceive mr ON mr.MaterialReceiveId = ids.MaterialReceiveId
            WHERE mr.MaterialReceiveId IS NULL
               OR mr.CompanyId <> @CompanyId
               OR mr.SupplierId <> @SupplierId
        )
        BEGIN
            SET @Message = N'One or more MRRs are invalid for this company or supplier.';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF EXISTS
        (
            SELECT 1
            FROM @MaterialReceiveIds ids
            INNER JOIN accounting.SupplierBillDetail d ON d.MaterialReceiveId = ids.MaterialReceiveId
            WHERE d.SupplierBillId <> @SupplierBillId
        )
        BEGIN
            SET @Message = N'One or more MRRs are already linked to another supplier bill.';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF ISNULL(@SupplierBillId, 0) > 0 AND @CurrentStatus IN (N'Draft', N'Returned')
        BEGIN
            UPDATE accounting.SupplierBill
            SET SupplierId = @SupplierId,
                BillDate = @BillDate,
                Remarks = @Remarks
            WHERE SupplierBillId = @SupplierBillId AND CompanyId = @CompanyId;

            DELETE FROM accounting.SupplierBillDetail WHERE SupplierBillId = @SupplierBillId;
        END

        INSERT INTO accounting.SupplierBillDetail (SupplierBillId, MaterialReceiveId, Amount)
        SELECT
            @SupplierBillId,
            ids.MaterialReceiveId,
            ISNULL(
                (SELECT SUM(x.Amount) FROM inventory.MaterialReceiveDetail x WHERE x.MaterialReceiveId = ids.MaterialReceiveId),
                0)
        FROM @MaterialReceiveIds ids;

        DECLARE @Total DECIMAL(18, 3);
        SELECT @Total = ISNULL(SUM(Amount), 0) FROM accounting.SupplierBillDetail WHERE SupplierBillId = @SupplierBillId;

        UPDATE accounting.SupplierBill
        SET TotalAmount = @Total
        WHERE SupplierBillId = @SupplierBillId;

        COMMIT TRANSACTION;
        SET @SavedSupplierBillId = @SupplierBillId;
        SET @Success = 1;
        SET @Message = N'Supplier bill saved.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END