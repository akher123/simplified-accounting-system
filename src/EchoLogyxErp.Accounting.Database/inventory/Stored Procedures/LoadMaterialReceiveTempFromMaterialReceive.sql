
CREATE   PROCEDURE inventory.LoadMaterialReceiveTempFromMaterialReceive
    @MaterialReceiveId BIGINT,
    @CompanyId         BIGINT,
    @UserId            BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    EXEC inventory.ClearMaterialReceiveTempDetails @CompanyId = @CompanyId, @UserId = @UserId;

    INSERT INTO inventory.MaterialReceiveTempDetail
        (CompanyId, UserId, ItemId, Quantity, Rate, Amount)
    SELECT
        @CompanyId,
        @UserId,
        d.ItemId,
        d.Quantity,
        d.Rate,
        d.Amount
    FROM inventory.MaterialReceiveDetail d
    INNER JOIN inventory.MaterialReceive mr ON mr.MaterialReceiveId = d.MaterialReceiveId
    WHERE d.MaterialReceiveId = @MaterialReceiveId
      AND mr.CompanyId = @CompanyId;
END