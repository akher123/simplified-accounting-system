
CREATE   PROCEDURE accounting.SetVoucherApproval
    @VoucherId        BIGINT,
    @CompanyId        BIGINT,
    @UserId           BIGINT,
    @Approve          BIT,
    @RejectionReason  NVARCHAR(500) = NULL,
    @Success          BIT OUTPUT,
    @Message          NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;

    DECLARE @CurrentStatus VARCHAR(20);

    SELECT @CurrentStatus = VoucherStatus
    FROM accounting.Voucher
    WHERE VoucherId = @VoucherId AND CompanyId = @CompanyId;

    IF @CurrentStatus IS NULL
    BEGIN
        SET @Message = N'Voucher not found';
        RETURN;
    END

    IF @CurrentStatus <> N'Submitted'
    BEGIN
        SET @Message = N'Only submitted vouchers can be approved or rejected';
        RETURN;
    END

    IF @Approve = 1
    BEGIN
        UPDATE accounting.Voucher
        SET VoucherStatus = N'Approved',
            ApprovedBy = @UserId,
            ApprovedDate = SYSUTCDATETIME(),
            RejectionReason = NULL,
            UpdatedBy = @UserId,
            UpdatedDate = SYSUTCDATETIME()
        WHERE VoucherId = @VoucherId AND CompanyId = @CompanyId;

        UPDATE accounting.SupplierBill
        SET PostedDate = SYSUTCDATETIME()
        WHERE VoucherId = @VoucherId AND CompanyId = @CompanyId;

        SET @Success = 1;
        SET @Message = N'Voucher approved';
        RETURN;
    END

    IF NULLIF(LTRIM(RTRIM(@RejectionReason)), N'') IS NULL
    BEGIN
        SET @Message = N'Rejection reason is required';
        RETURN;
    END

    UPDATE accounting.Voucher
    SET VoucherStatus = N'Rejected',
        ApprovedBy = NULL,
        ApprovedDate = NULL,
        RejectionReason = @RejectionReason,
        UpdatedBy = @UserId,
        UpdatedDate = SYSUTCDATETIME()
    WHERE VoucherId = @VoucherId AND CompanyId = @CompanyId;

    SET @Success = 1;
    SET @Message = N'Voucher rejected';
END