
CREATE   PROCEDURE [accounting].[DeleteSupplier]
    @SupplierID INT,
    @Success    BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE accounting.Supplier
    SET IsActive = 0
    WHERE SupplierID = @SupplierID
      AND IsActive = 1;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END