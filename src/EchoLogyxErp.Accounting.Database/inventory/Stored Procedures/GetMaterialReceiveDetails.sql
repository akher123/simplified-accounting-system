
CREATE   PROCEDURE inventory.GetMaterialReceiveDetails
    @MaterialReceiveId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.MaterialReceiveDetailId,
        d.MaterialReceiveId,
        d.ItemId,
        d.Quantity,
        d.Rate,
        d.Amount,
        i.ItemCode,
        i.ItemName,
        i.Uom
    FROM inventory.MaterialReceiveDetail d
    INNER JOIN inventory.Item i ON i.ItemId = d.ItemId
    WHERE d.MaterialReceiveId = @MaterialReceiveId
    ORDER BY d.MaterialReceiveDetailId;
END