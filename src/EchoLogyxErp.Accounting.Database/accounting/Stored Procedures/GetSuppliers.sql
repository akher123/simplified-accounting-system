
CREATE   PROCEDURE [accounting].[GetSuppliers]
    @IncludeInactive BIT = 0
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
    FROM accounting.Supplier
    WHERE @IncludeInactive = 1 OR IsActive = 1
    ORDER BY SupplierName;
END