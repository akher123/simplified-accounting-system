
CREATE   PROCEDURE accounting.UpdateCompany
    @CompanyId     BIGINT,
    @CompanyCode   NVARCHAR(50),
    @CompanyName   NVARCHAR(200),
    @Description   NVARCHAR(500) = NULL,
    @Prefix        NVARCHAR(20)  = NULL,
    @Address       NVARCHAR(500) = NULL,
    @UpdatedBy     BIGINT,
    @Success       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE accounting.Company
    SET
        CompanyCode   = @CompanyCode,
        CompanyName   = @CompanyName,
        Description   = @Description,
        Prefix        = @Prefix,
        Address       = @Address,
        UpdatedBy     = @UpdatedBy,
        UpdatedDate   = SYSUTCDATETIME()
    WHERE CompanyId = @CompanyId;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END