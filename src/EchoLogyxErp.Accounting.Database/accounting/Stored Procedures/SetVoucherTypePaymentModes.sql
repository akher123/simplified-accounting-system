
CREATE   PROCEDURE accounting.SetVoucherTypePaymentModes
    @CompanyId      BIGINT,
    @VoucherTypeId  BIGINT,
    @PaymentModeIds NVARCHAR(MAX) = NULL,
    @Success        BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @CompanyId <= 0 OR @VoucherTypeId <= 0
        RETURN;

    IF NOT EXISTS (SELECT 1 FROM accounting.VoucherType WHERE VoucherTypeId = @VoucherTypeId)
        RETURN;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM accounting.VoucherTypePaymentMode
        WHERE CompanyId = @CompanyId
          AND VoucherTypeId = @VoucherTypeId;

        IF @PaymentModeIds IS NOT NULL AND LTRIM(RTRIM(@PaymentModeIds)) <> N''
        BEGIN
            INSERT INTO accounting.VoucherTypePaymentMode (CompanyId, VoucherTypeId, PaymentModeId)
            SELECT
                @CompanyId,
                @VoucherTypeId,
                ids.PaymentModeId
            FROM (
                SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(value)) AS BIGINT) AS PaymentModeId
                FROM STRING_SPLIT(@PaymentModeIds, N',')
            ) ids
            INNER JOIN accounting.PaymentMode pm
                ON pm.PaymentModeId = ids.PaymentModeId
               AND pm.CompanyId = @CompanyId
            WHERE ids.PaymentModeId IS NOT NULL;
        END

        SET @Success = 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        IF ERROR_NUMBER() IN (2627, 2601)
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END