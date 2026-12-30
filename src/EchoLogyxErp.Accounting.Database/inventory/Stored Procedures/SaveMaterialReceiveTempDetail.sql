
CREATE   PROCEDURE inventory.SaveMaterialReceiveTempDetail
    @MaterialReceiveTempDetailId BIGINT = NULL,
    @CompanyId                    BIGINT,
    @UserId                       BIGINT,
    @ItemId                       INT,
    @Quantity                     DECIMAL(18, 3),
    @Rate                         DECIMAL(18, 3),
    @NewTempDetailId              BIGINT OUTPUT,
    @Success                      BIT OUTPUT,
    @Message                      NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;
    SET @NewTempDetailId = 0;

    IF @ItemId <= 0 OR NOT EXISTS (SELECT 1 FROM inventory.Item WHERE ItemId = @ItemId AND IsActive = 1)
    BEGIN
        SET @Message = N'Select a valid active item.';
        RETURN;
    END

    IF @Quantity <= 0
    BEGIN
        SET @Message = N'Quantity must be greater than zero.';
        RETURN;
    END

    IF @Rate < 0
    BEGIN
        SET @Message = N'Rate cannot be negative.';
        RETURN;
    END

    DECLARE @Amount DECIMAL(18, 3) = @Quantity * @Rate;

    IF ISNULL(@MaterialReceiveTempDetailId, 0) > 0
    BEGIN
        UPDATE inventory.MaterialReceiveTempDetail
        SET ItemId = @ItemId,
            Quantity = @Quantity,
            Rate = @Rate,
            Amount = @Amount
        WHERE MaterialReceiveTempDetailId = @MaterialReceiveTempDetailId
          AND CompanyId = @CompanyId
          AND UserId = @UserId;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @Message = N'Temp line not found.';
            RETURN;
        END

        SET @NewTempDetailId = @MaterialReceiveTempDetailId;
    END
    ELSE
    BEGIN
        INSERT INTO inventory.MaterialReceiveTempDetail
            (CompanyId, UserId, ItemId, Quantity, Rate, Amount)
        VALUES
            (@CompanyId, @UserId, @ItemId, @Quantity, @Rate, @Amount);

        SET @NewTempDetailId = SCOPE_IDENTITY();
    END

    SET @Success = 1;
END