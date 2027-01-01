
CREATE   PROCEDURE accounting.VerifySupplierBill
    @SupplierBillId   BIGINT,
    @CompanyId        BIGINT,
    @UserId           BIGINT,
    @Action           VARCHAR(20),
    @Reason           NVARCHAR(500) = NULL,
    @Success          BIT OUTPUT,
    @Message          NVARCHAR(500) OUTPUT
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

    IF @Status <> N'Submitted'
    BEGIN
        SET @Message = N'Only submitted bills can be verified.';
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM accounting.SupplierBill
        WHERE SupplierBillId = @SupplierBillId AND @UserId IN (CreatedBy, SubmittedBy))
    BEGIN
        SET @Message = N'You cannot verify a bill that you created or submitted.';
        RETURN;
    END

    SET @Action = UPPER(LTRIM(RTRIM(@Action)));

    IF @Action = N'ACCEPT'
    BEGIN
        DECLARE @NewVoucherId BIGINT;
        DECLARE @NewPostNo VARCHAR(10);

        EXEC accounting.CreateBvVoucherFromSupplierBill
            @SupplierBillId = @SupplierBillId,
            @CompanyId = @CompanyId,
            @UserId = @UserId,
            @VoucherId = @NewVoucherId OUTPUT,
            @PostNo = @NewPostNo OUTPUT,
            @Success = @Success OUTPUT,
            @Message = @Message OUTPUT;

        RETURN;
    END

    IF @Action = N'REJECT'
    BEGIN
        IF NULLIF(LTRIM(RTRIM(@Reason)), N'') IS NULL
        BEGIN
            SET @Message = N'Rejection reason is required.';
            RETURN;
        END

        UPDATE accounting.SupplierBill
        SET Status = N'Rejected',
            VerifiedBy = @UserId,
            VerifiedDate = SYSUTCDATETIME(),
            RejectionReason = @Reason
        WHERE SupplierBillId = @SupplierBillId AND CompanyId = @CompanyId;

        SET @Success = 1;
        SET @Message = N'Supplier bill rejected.';
        RETURN;
    END

    IF @Action = N'RETURN'
    BEGIN
        UPDATE accounting.SupplierBill
        SET Status = N'Returned',
            VerifiedBy = @UserId,
            VerifiedDate = SYSUTCDATETIME(),
            RejectionReason = @Reason
        WHERE SupplierBillId = @SupplierBillId AND CompanyId = @CompanyId;

        SET @Success = 1;
        SET @Message = N'Supplier bill returned for correction.';
        RETURN;
    END

    SET @Message = N'Invalid verification action.';
END