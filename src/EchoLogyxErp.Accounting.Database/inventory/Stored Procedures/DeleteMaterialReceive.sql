
CREATE   PROCEDURE inventory.DeleteMaterialReceive
    @MaterialReceiveId BIGINT,
    @CompanyId         BIGINT,
    @Success           BIT OUTPUT,
    @Message           NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1 FROM inventory.MaterialReceive
            WHERE MaterialReceiveId = @MaterialReceiveId AND CompanyId = @CompanyId)
        BEGIN
            ROLLBACK TRANSACTION;
            SET @Message = N'Material receive not found.';
            RETURN;
        END

        DELETE FROM inventory.MaterialReceiveDetail WHERE MaterialReceiveId = @MaterialReceiveId;
        DELETE FROM inventory.MaterialReceive WHERE MaterialReceiveId = @MaterialReceiveId AND CompanyId = @CompanyId;

        COMMIT TRANSACTION;
        SET @Success = 1;
        SET @Message = N'Material receive deleted.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END