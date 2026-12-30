
CREATE   PROCEDURE accounting.CreateCompany
    @CompanyCode   NVARCHAR(50),
    @CompanyName   NVARCHAR(200),
    @Description   NVARCHAR(500) = NULL,
    @Prefix        NVARCHAR(20)  = NULL,
    @Address       NVARCHAR(500) = NULL,
    @CreatedBy     BIGINT,
    @CompanyId     BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO accounting.Company
    (
        CompanyCode,
        CompanyName,
        Description,
        Prefix,
        Address,
        CreatedBy,
        UpdatedBy
    )
    VALUES
    (
        @CompanyCode,
        @CompanyName,
        @Description,
        @Prefix,
        @Address,
        @CreatedBy,
        @CreatedBy
    );

    SET @CompanyId = SCOPE_IDENTITY();
END