
CREATE   PROCEDURE accounting.SubmitSupplierBill
    @SupplierBillId BIGINT,
    @CompanyId      BIGINT,
    @UserId         BIGINT,
    @Success        BIT OUTPUT,
    @Message        NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;

    DECLARE @Status VARCHAR(20);

    SELECT @Status = Status
    FROM accounting.SupplierBill
    WHERE SupplierBillId = @SupplierBillId AND CompanyId = @CompanyId;

    IF @Status IS NULL
    BEGIN
        SET @Message = N'Supplier bill not found.';
        RETURN;
    END

    IF @Status NOT IN (N'Draft', N'Returned')
    BEGIN
        SET @Message = N'Only draft or returned bills can be submitted.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM accounting.SupplierBillDetail WHERE SupplierBillId = @SupplierBillId)
    BEGIN
        SET @Message = N'Add at least one MRR line before submitting.';
        RETURN;
    END

    UPDATE accounting.SupplierBill
    SET Status = N'Submitted',
        SubmittedBy = @UserId,
        SubmittedDate = SYSUTCDATETIME(),
        RejectionReason = NULL
    WHERE SupplierBillId = @SupplierBillId AND CompanyId = @CompanyId;

    SET @Success = 1;
    SET @Message = N'Supplier bill submitted for verification.';
END