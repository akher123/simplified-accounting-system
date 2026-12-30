
CREATE   PROCEDURE accounting.ClearVoucherTempLines
    @CompanyId BIGINT,
    @UserId    BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM accounting.VoucherTempLine
    WHERE CompanyId = @CompanyId AND UserId = @UserId;
END