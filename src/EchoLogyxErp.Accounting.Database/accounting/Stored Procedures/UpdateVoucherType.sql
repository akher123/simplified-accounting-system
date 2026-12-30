
CREATE   PROCEDURE accounting.UpdateVoucherType
    @VoucherTypeId BIGINT,
    @TypeCode      VARCHAR(10),
    @TypeName      NVARCHAR(200),
    @Remarks       NVARCHAR(100) = NULL,
    @Success       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @VoucherTypeId <= 0
       OR LTRIM(RTRIM(ISNULL(@TypeCode, N''))) = N''
       OR LTRIM(RTRIM(ISNULL(@TypeName, N''))) = N''
        RETURN;

    BEGIN TRY
        UPDATE accounting.VoucherType
        SET
            TypeCode = @TypeCode,
            TypeName = @TypeName,
            Remarks  = @Remarks
        WHERE VoucherTypeId = @VoucherTypeId;

        SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2627, 2601)
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END