
CREATE   PROCEDURE [accounting].[UpdateSupplier]
    @SupplierID         INT,
    @SupplierName       NVARCHAR(200),
    @ContactPerson      NVARCHAR(100) = NULL,
    @Phone              NVARCHAR(50)  = NULL,
    @Email              NVARCHAR(256) = NULL,
    @Address            NVARCHAR(500) = NULL,
    @City               NVARCHAR(100) = NULL,
    @Country            NVARCHAR(100) = NULL,
    @Success            BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    DECLARE @PayableAccountId BIGINT;
    DECLARE @CompanyId BIGINT;
    DECLARE @UpdateMsg NVARCHAR(4000);

    IF @SupplierID <= 0 OR LTRIM(RTRIM(ISNULL(@SupplierName, N''))) = N''
        RETURN;

    SET @SupplierName = LTRIM(RTRIM(@SupplierName));

    SELECT
        @PayableAccountId = s.PayableAccountId,
        @CompanyId = a.CompanyId
    FROM [accounting].Supplier s
    LEFT JOIN accounting.Account a ON a.AccountId = s.PayableAccountId
    WHERE s.SupplierID = @SupplierID
      AND s.IsActive = 1;

    IF @@ROWCOUNT = 0
        RETURN;

    IF @PayableAccountId IS NOT NULL
       AND EXISTS (
           SELECT 1
           FROM accounting.Account
           WHERE CompanyId = @CompanyId
             AND AccountName = @SupplierName
             AND AccountId <> @PayableAccountId
       )
    BEGIN
        RAISERROR(N'An account head with this supplier name already exists in the chart of accounts.', 16, 1);
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE [accounting].Supplier
        SET
            SupplierName  = @SupplierName,
            ContactPerson = @ContactPerson,
            Phone         = @Phone,
            Email         = @Email,
            Address       = @Address,
            City          = @City,
            Country       = @Country
        WHERE SupplierID = @SupplierID
          AND IsActive = 1;

        IF @@ROWCOUNT = 0
        BEGIN
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF @PayableAccountId IS NOT NULL
        BEGIN
            UPDATE accounting.Account
            SET AccountName = @SupplierName
            WHERE AccountId = @PayableAccountId;
        END;

        SET @Success = 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SET @Success = 0;
        SET @UpdateMsg = ERROR_MESSAGE();
        RAISERROR(@UpdateMsg, 16, 1);
    END CATCH
END