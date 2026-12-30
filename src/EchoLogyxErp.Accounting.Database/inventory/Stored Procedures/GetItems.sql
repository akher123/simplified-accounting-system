
CREATE   PROCEDURE inventory.GetItems
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        i.ItemId,
        i.ItemCode,
        i.ItemName,
        i.Uom
    FROM inventory.Item i
    WHERE i.IsActive = 1
    ORDER BY i.ItemCode;
END