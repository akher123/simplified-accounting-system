
CREATE   PROCEDURE accounting.CreateVoucherType
    @TypeCode      VARCHAR(10),
    @TypeName      NVARCHAR(200),
    @Remarks       NVARCHAR(100) = NULL,
    @VoucherTypeId BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @VoucherTypeId = 0;

    IF LTRIM(RTRIM(ISNULL(@TypeCode, N''))) = N''
        OR LTRIM(RTRIM(ISNULL(@TypeName, N''))) = N''
        RETURN;

    BEGIN TRY
        INSERT INTO accounting.VoucherType (TypeCode, TypeName, Remarks)
        VALUES (@TypeCode, @TypeName, @Remarks);

        SET @VoucherTypeId = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2627, 2601)
            SET @VoucherTypeId = 0;
        ELSE
            THROW;
    END CATCH
END