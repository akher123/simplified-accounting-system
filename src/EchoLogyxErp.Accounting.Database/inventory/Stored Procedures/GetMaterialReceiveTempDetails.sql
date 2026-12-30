
CREATE   PROCEDURE inventory.GetMaterialReceiveTempDetails
    @CompanyId BIGINT,
    @UserId    BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.MaterialReceiveTempDetailId,
        t.CompanyId,
        t.UserId,
        t.ItemId,
        t.Quantity,
        t.Rate,
        t.Amount,
        i.ItemCode,
        i.ItemName,
        i.Uom
    FROM inventory.MaterialReceiveTempDetail t
    INNER JOIN inventory.Item i ON i.ItemId = t.ItemId
    WHERE t.CompanyId = @CompanyId AND t.UserId = @UserId
    ORDER BY t.MaterialReceiveTempDetailId;
END