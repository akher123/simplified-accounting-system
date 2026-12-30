
CREATE   PROCEDURE accounting.SaveVoucher
    @VoucherId        BIGINT = NULL,
    @CompanyId        BIGINT,
    @UserId           BIGINT,
    @VoucherTypeId    BIGINT,
    @PaymentModeId    BIGINT = NULL,
    @PostNo           VARCHAR(10),
    @PostDate         DATE,
    @VoucherNo        VARCHAR(20),
    @Description      NVARCHAR(250) = NULL,
    @ReferenceNo      VARCHAR(50) = NULL,
    @DinNo            VARCHAR(50) = NULL,
    @ChequeNo         VARCHAR(50) = NULL,
    @ChequeDate       DATE = NULL,
    @PayType          VARCHAR(10) = NULL,
    @AccountName      NVARCHAR(150) = NULL,
    @VoucherStatus    VARCHAR(20) = N'Submitted',
    @Success          BIT OUTPUT,
    @Message          NVARCHAR(500) OUTPUT,
    @SavedVoucherId   BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;
    SET @SavedVoucherId = 0;

    DECLARE @Dr DECIMAL(18, 2);
    DECLARE @Cr DECIMAL(18, 2);
    DECLARE @CurrentStatus VARCHAR(20);

    SET @VoucherStatus = N'Submitted';

    SELECT @Dr = ISNULL(SUM(DebitAmount), 0), @Cr = ISNULL(SUM(CreditAmount), 0)
    FROM accounting.VoucherTempLine
    WHERE CompanyId = @CompanyId AND UserId = @UserId;

    IF @Dr = 0 AND @Cr = 0
    BEGIN
        SET @Message = N'Voucher has no detail lines';
        RETURN;
    END

    IF @Dr <> @Cr
    BEGIN
        SET @Message = N'Debit and credit must be equal';
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM accounting.Voucher
        WHERE CompanyId = @CompanyId
          AND VoucherTypeId = @VoucherTypeId
          AND VoucherNo = @VoucherNo
          AND (@VoucherId IS NULL OR VoucherId <> @VoucherId)
    )
    BEGIN
        SET @Message = N'Voucher number already exists for this voucher type';
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF ISNULL(@VoucherId, 0) > 0
        BEGIN
            SELECT @CurrentStatus = VoucherStatus
            FROM accounting.Voucher
            WHERE VoucherId = @VoucherId AND CompanyId = @CompanyId;

            IF @CurrentStatus IS NULL
            BEGIN
                ROLLBACK TRANSACTION;
                SET @Message = N'Voucher not found';
                RETURN;
            END

            IF @CurrentStatus = N'Approved'
            BEGIN
                ROLLBACK TRANSACTION;
                SET @Message = N'Approved vouchers cannot be edited';
                RETURN;
            END

            UPDATE accounting.Voucher
            SET VoucherTypeId = @VoucherTypeId,
                PaymentModeId = @PaymentModeId,
                PostDate = @PostDate,
                VoucherNo = @VoucherNo,
                Description = @Description,
                ReferenceNo = @ReferenceNo,
                DinNo = @DinNo,
                ChequeNo = @ChequeNo,
                ChequeDate = @ChequeDate,
                PayType = @PayType,
                AccountName = @AccountName,
                VoucherStatus = N'Submitted',
                ApprovedBy = NULL,
                ApprovedDate = NULL,
                RejectionReason = NULL,
                UpdatedBy = @UserId,
                UpdatedDate = SYSUTCDATETIME()
            WHERE VoucherId = @VoucherId AND CompanyId = @CompanyId;

            DELETE FROM accounting.VoucherLine WHERE VoucherId = @VoucherId;
            SET @SavedVoucherId = @VoucherId;
        END
        ELSE
        BEGIN
            INSERT INTO accounting.Voucher
            (
                CompanyId, VoucherTypeId, PaymentModeId, PostNo, PostDate, VoucherNo,
                Description, ReferenceNo, DinNo, ChequeNo, ChequeDate, PayType, AccountName,
                VoucherStatus, CreatedBy, CreatedDate
            )
            VALUES
            (
                @CompanyId, @VoucherTypeId, @PaymentModeId, @PostNo, @PostDate, @VoucherNo,
                @Description, @ReferenceNo, @DinNo, @ChequeNo, @ChequeDate, @PayType, @AccountName,
                @VoucherStatus, @UserId, SYSUTCDATETIME()
            );
            SET @SavedVoucherId = SCOPE_IDENTITY();
        END

        INSERT INTO accounting.VoucherLine
        (
            VoucherId, AccountId, CostCenterId, CurrencyId,
            DebitAmount, CreditAmount, Description, ExchangeRate,
            BillNo, BillReferenceNo, BillDetailNo, BillKey
        )
        SELECT
            @SavedVoucherId, AccountId, CostCenterId, CurrencyId,
            DebitAmount, CreditAmount, Description, ExchangeRate,
            BillNo, BillReferenceNo, BillDetailNo, BillKey
        FROM accounting.VoucherTempLine
        WHERE CompanyId = @CompanyId AND UserId = @UserId;

        EXEC accounting.ClearVoucherTempLines @CompanyId = @CompanyId, @UserId = @UserId;

        COMMIT TRANSACTION;
        SET @Success = 1;
        SET @Message = N'Voucher saved successfully';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END