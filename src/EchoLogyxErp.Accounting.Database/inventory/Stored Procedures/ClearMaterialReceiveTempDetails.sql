
CREATE   PROCEDURE inventory.ClearMaterialReceiveTempDetails
    @CompanyId BIGINT,
    @UserId    BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM inventory.MaterialReceiveTempDetail
    WHERE CompanyId = @CompanyId AND UserId = @UserId;
END