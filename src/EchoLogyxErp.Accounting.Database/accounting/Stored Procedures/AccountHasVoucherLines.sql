
CREATE   PROCEDURE accounting.AccountHasVoucherLines
    @AccountId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF OBJECT_ID(N'accounting.VoucherLine', N'U') IS NULL
    BEGIN
        SELECT CAST(0 AS BIT);
        RETURN;
    END

    SELECT CASE WHEN EXISTS (
        SELECT 1 FROM accounting.VoucherLine WHERE AccountId = @AccountId
    ) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END;
END