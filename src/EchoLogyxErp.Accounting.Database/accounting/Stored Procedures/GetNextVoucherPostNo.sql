
CREATE   PROCEDURE accounting.GetNextVoucherPostNo
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaxPostNo VARCHAR(10);
    SELECT @MaxPostNo = ISNULL(MAX(PostNo), N'0000000000')
    FROM accounting.Voucher
    WHERE CompanyId = @CompanyId;

    DECLARE @Num BIGINT = TRY_CAST(@MaxPostNo AS BIGINT);
    IF @Num IS NULL SET @Num = 0;
    SET @Num = @Num + 1;

    SELECT RIGHT(REPLICATE(N'0', 10) + CAST(@Num AS VARCHAR(10)), 10) AS PostNo;
END