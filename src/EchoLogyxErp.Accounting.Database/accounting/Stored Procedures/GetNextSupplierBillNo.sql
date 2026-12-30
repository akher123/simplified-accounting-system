
CREATE   PROCEDURE accounting.GetNextSupplierBillNo
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaxNo VARCHAR(20);
    SELECT @MaxNo = ISNULL(MAX(SupplierBillNo), N'00000000')
    FROM accounting.SupplierBill
    WHERE CompanyId = @CompanyId;

    DECLARE @Num BIGINT = TRY_CAST(@MaxNo AS BIGINT);
    IF @Num IS NULL SET @Num = 0;
    SET @Num = @Num + 1;

    SELECT RIGHT(REPLICATE(N'0', 8) + CAST(@Num AS VARCHAR(8)), 8) AS SupplierBillNo;
END