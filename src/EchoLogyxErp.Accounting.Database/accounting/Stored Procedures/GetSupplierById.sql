
CREATE   PROCEDURE [accounting].[GetSupplierById]
    @SupplierID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        SupplierID,
        SupplierName,
        ContactPerson,
        Phone,
        Email,
        Address,
        City,
        Country,
        PayableAccountId,
        CreatedDate,
        IsActive
    FROM [accounting].Supplier
    WHERE SupplierID = @SupplierID;
END