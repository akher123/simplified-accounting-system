
CREATE   PROCEDURE [accounting].[GetSuppliersForCompany]
    @CompanyId        BIGINT,
    @IncludeInactive  BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF @CompanyId IS NULL OR @CompanyId <= 0
    BEGIN
        RAISERROR(N'CompanyId is required.', 16, 1);
        RETURN;
    END;

    DECLARE @PayableAccountMainId BIGINT = 16;

    SELECT
        s.SupplierID,
        s.SupplierName,
        s.ContactPerson,
        s.Phone,
        s.Email,
        s.Address,
        s.City,
        s.Country,
        s.PayableAccountId,
        s.CreatedDate,
        s.IsActive
    FROM accounting.Supplier s
    INNER JOIN accounting.Account a
        ON a.AccountId = s.PayableAccountId
       AND a.CompanyId = @CompanyId
       AND a.AccountMainId = @PayableAccountMainId
    WHERE s.PayableAccountId IS NOT NULL
      AND (@IncludeInactive = 1 OR s.IsActive = 1 OR s.IsActive IS NULL)
    ORDER BY s.SupplierName;
END;