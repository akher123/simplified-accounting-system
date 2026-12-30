
CREATE   PROCEDURE inventory.SaveMaterialReceive
    @MaterialReceiveId BIGINT = NULL,
    @CompanyId         BIGINT,
    @UserId            BIGINT,
    @PoNo              VARCHAR(50),
    @SupplierId        INT,
    @ReceiveNo         NVARCHAR(30),
    @ReceiveDate       DATE,
    @BillNo            NVARCHAR(50) = NULL,
    @BillDate          DATE = NULL,
    @AccountId         BIGINT,
    @Remarks           NVARCHAR(250) = NULL,
    @Success           BIT OUTPUT,
    @Message           NVARCHAR(500) OUTPUT,
    @SavedMaterialReceiveId BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;
    SET @SavedMaterialReceiveId = 0;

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

    IF @AccountId <= 0
    BEGIN
        SET @Message = N'Inventory account is required.';
        RETURN;
    END

    IF @ReceiveNo IS NULL OR LTRIM(RTRIM(@ReceiveNo)) = N''
    BEGIN
        SET @Message = N'Receive number is required.';
        RETURN;
    END

    IF @PoNo IS NULL OR LTRIM(RTRIM(@PoNo)) = N''
    BEGIN
        SET @Message = N'PO number is required.';
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM inventory.MaterialReceiveTempDetail
        WHERE CompanyId = @CompanyId AND UserId = @UserId)
    BEGIN
        SET @Message = N'Add at least one item line before saving.';
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF ISNULL(@MaterialReceiveId, 0) > 0
        BEGIN
            IF NOT EXISTS (
                SELECT 1 FROM inventory.MaterialReceive
                WHERE MaterialReceiveId = @MaterialReceiveId AND CompanyId = @CompanyId)
            BEGIN
                ROLLBACK TRANSACTION;
                SET @Message = N'Material receive not found.';
                RETURN;
            END

            UPDATE inventory.MaterialReceive
            SET PoNo = @PoNo,
                SupplierId = @SupplierId,
                ReceiveNo = @ReceiveNo,
                ReceiveDate = @ReceiveDate,
                BillNo = @BillNo,
                BillDate = @BillDate,
                AccountId = @AccountId,
                Remarks = @Remarks
            WHERE MaterialReceiveId = @MaterialReceiveId
              AND CompanyId = @CompanyId;

            DELETE FROM inventory.MaterialReceiveDetail WHERE MaterialReceiveId = @MaterialReceiveId;
            SET @SavedMaterialReceiveId = @MaterialReceiveId;
        END
        ELSE
        BEGIN
            DECLARE @MRRNo VARCHAR(8);
            DECLARE @MaxMRRNo VARCHAR(8);
            SELECT @MaxMRRNo = ISNULL(MAX(MRRNo), N'00000000')
            FROM inventory.MaterialReceive
            WHERE CompanyId = @CompanyId;

            DECLARE @Num BIGINT = TRY_CAST(@MaxMRRNo AS BIGINT);
            IF @Num IS NULL SET @Num = 0;
            SET @Num = @Num + 1;
            SET @MRRNo = RIGHT(REPLICATE(N'0', 8) + CAST(@Num AS VARCHAR(8)), 8);

            INSERT INTO inventory.MaterialReceive
            (
                MRRNo, PoNo, CompanyId, SupplierId, ReceiveNo, ReceiveDate,
                BillNo, BillDate, AccountId, Remarks, CreatedDate
            )
            VALUES
            (
                @MRRNo, @PoNo, @CompanyId, @SupplierId, @ReceiveNo, @ReceiveDate,
                @BillNo, @BillDate, @AccountId, @Remarks, SYSUTCDATETIME()
            );

            SET @SavedMaterialReceiveId = SCOPE_IDENTITY();
        END

        INSERT INTO inventory.MaterialReceiveDetail
            (MaterialReceiveId, ItemId, Quantity, Rate, Amount)
        SELECT
            @SavedMaterialReceiveId,
            t.ItemId,
            t.Quantity,
            t.Rate,
            t.Amount
        FROM inventory.MaterialReceiveTempDetail t
        WHERE t.CompanyId = @CompanyId AND t.UserId = @UserId;

        EXEC inventory.ClearMaterialReceiveTempDetails @CompanyId = @CompanyId, @UserId = @UserId;

        COMMIT TRANSACTION;
        SET @Success = 1;
        SET @Message = N'Material receive saved successfully.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END