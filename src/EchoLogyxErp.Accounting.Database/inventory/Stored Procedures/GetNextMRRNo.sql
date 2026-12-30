
CREATE   PROCEDURE inventory.GetNextMRRNo
    @CompanyId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaxMRRNo VARCHAR(8);
    SELECT @MaxMRRNo = ISNULL(MAX(MRRNo), N'00000000')
    FROM inventory.MaterialReceive
    WHERE CompanyId = @CompanyId;

    DECLARE @Num BIGINT = TRY_CAST(@MaxMRRNo AS BIGINT);
    IF @Num IS NULL SET @Num = 0;
    SET @Num = @Num + 1;

    SELECT RIGHT(REPLICATE(N'0', 8) + CAST(@Num AS VARCHAR(8)), 8) AS MRRNo;
END