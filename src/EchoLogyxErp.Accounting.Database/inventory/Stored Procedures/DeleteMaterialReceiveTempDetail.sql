
CREATE   PROCEDURE inventory.DeleteMaterialReceiveTempDetail
    @MaterialReceiveTempDetailId BIGINT,
    @CompanyId                    BIGINT,
    @UserId                       BIGINT,
    @Success                      BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    DELETE FROM inventory.MaterialReceiveTempDetail
    WHERE MaterialReceiveTempDetailId = @MaterialReceiveTempDetailId
      AND CompanyId = @CompanyId
      AND UserId = @UserId;

    IF @@ROWCOUNT > 0 SET @Success = 1;
END