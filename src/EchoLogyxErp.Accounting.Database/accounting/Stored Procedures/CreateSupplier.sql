
CREATE   PROCEDURE [accounting].[CreateSupplier]
    @CompanyId          BIGINT,
    @SupplierName       NVARCHAR(200),
    @ContactPerson      NVARCHAR(100) = NULL,
    @Phone              NVARCHAR(50)  = NULL,
    @Email              NVARCHAR(256) = NULL,
    @Address            NVARCHAR(500) = NULL,
    @City               NVARCHAR(100) = NULL,
    @Country            NVARCHAR(100) = NULL,
    @SupplierID         INT OUTPUT,
    @PayableAccountId   BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @SupplierID = 0;
    SET @PayableAccountId = 0;

    DECLARE @AccountMapId BIGINT;
    DECLARE @AccountId BIGINT;
    DECLARE @ErrorMessage NVARCHAR(500);
    DECLARE @CreateAccountMsg NVARCHAR(500);
    DECLARE @CreateCatchMsg NVARCHAR(4000);

    IF @CompanyId IS NULL OR @CompanyId <= 0
    BEGIN
        RAISERROR(N'CompanyId is required.', 16, 1);
        RETURN;
    END;

    IF LTRIM(RTRIM(ISNULL(@SupplierName, N''))) = N''
    BEGIN
        RAISERROR(N'SupplierName is required.', 16, 1);
        RETURN;
    END;

    SET @SupplierName = LTRIM(RTRIM(@SupplierName));

    SELECT TOP (1)
        @AccountMapId = m.AccountMapId
    FROM accounting.AccountMap m
    INNER JOIN accounting.AccountMain main ON main.AccountMainId = m.AccountMainId AND main.CompanyId = m.CompanyId
    INNER JOIN accounting.AccountClass c ON c.AccountClassId = main.AccountClassId AND c.CompanyId = m.CompanyId
    WHERE m.CompanyId = @CompanyId
      AND c.ClassCode IN (N'04', N'05')
      AND LTRIM(RTRIM(m.MapName)) IN (N'Suppliers Bills Payable')
      AND NOT EXISTS (
          SELECT 1
          FROM accounting.AccountMap child
          WHERE child.CompanyId = m.CompanyId
            AND child.ParentAccountMapId = m.AccountMapId
      )
    ORDER BY
        CASE LTRIM(RTRIM(m.MapName))
            WHEN N'Suppliers Bills Payable' THEN 1
            ELSE 2
        END,
        m.AccountMapId;

    IF @AccountMapId IS NULL
    BEGIN
        RAISERROR(
            N'Create a leaf chart map named Suppliers (Suppliers Bills Payable) under payables class 04 or 05 before adding suppliers.',
            16,
            1);
        RETURN;
    END;

    IF EXISTS (
        SELECT 1
        FROM accounting.Account
        WHERE CompanyId = @CompanyId
          AND AccountName = @SupplierName
    )
    BEGIN
        RAISERROR(N'An account head with this supplier name already exists in the chart of accounts.', 16, 1);
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        SET @AccountId = 0;
        SET @ErrorMessage = NULL;

        EXEC accounting.CreateAccount
            @CompanyId = @CompanyId,
            @AccountMapId = @AccountMapId,
            @AccountName = @SupplierName,
            @AccountId = @AccountId OUTPUT,
            @ErrorMessage = @ErrorMessage OUTPUT;

        IF @AccountId IS NULL OR @AccountId <= 0
        BEGIN
            ROLLBACK TRANSACTION;
            SET @CreateAccountMsg = ISNULL(NULLIF(LTRIM(RTRIM(@ErrorMessage)), N''), N'Payable account head could not be created.');
            RAISERROR(@CreateAccountMsg, 16, 1);
            RETURN;
        END;

        INSERT INTO accounting.Supplier
        (
            SupplierName,
            ContactPerson,
            Phone,
            Email,
            Address,
            City,
            Country,
            PayableAccountId
        )
        VALUES
        (
            @SupplierName,
            @ContactPerson,
            @Phone,
            @Email,
            @Address,
            @City,
            @Country,
            @AccountId
        );

        SET @SupplierID = SCOPE_IDENTITY();
        SET @PayableAccountId = @AccountId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SET @CreateCatchMsg = ERROR_MESSAGE();
        RAISERROR(@CreateCatchMsg, 16, 1);
    END CATCH
END