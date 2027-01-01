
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

    IF EXISTS (SELECT 1 FROM accounting.SupplierBill WHERE VoucherId = @VoucherId AND CompanyId = @CompanyId)
    BEGIN
        SET @Message = N'This voucher comes from a supplier bill and cannot be edited';
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- A payment may not be more than what is still due on its bill.
        IF NOT EXISTS (SELECT 1 FROM accounting.VoucherType WHERE VoucherTypeId = @VoucherTypeId AND TypeCode = N'BV')
        BEGIN
            -- Holds other payments of the same bills until this one is saved.
            DECLARE @LockedBills INT;
            SELECT @LockedBills = COUNT(*)
            FROM accounting.Voucher WITH (UPDLOCK)
            WHERE CompanyId = @CompanyId
              AND PostNo IN (SELECT BillReferenceNo FROM accounting.VoucherTempLine
                             WHERE CompanyId = @CompanyId AND UserId = @UserId);

            IF EXISTS (
                SELECT 1
                FROM accounting.Voucher v
                INNER JOIN accounting.VoucherType vt ON vt.VoucherTypeId = v.VoucherTypeId AND vt.TypeCode = N'BV'
                INNER JOIN accounting.VoucherLine d ON d.VoucherId = v.VoucherId AND d.CreditAmount > 0
                CROSS APPLY
                (
                    SELECT SUM(t.DebitAmount) AS Amount
                    FROM accounting.VoucherTempLine t
                    WHERE t.CompanyId = @CompanyId AND t.UserId = @UserId
                      AND t.BillReferenceNo = v.PostNo AND t.AccountId = d.AccountId
                      AND (t.BillDetailNo = CAST(d.VoucherLineId AS VARCHAR(50))
                        OR (t.BillDetailNo IS NULL AND t.BillKey = v.PostNo + N'|' + CAST(d.AccountId AS VARCHAR(20)) + N'|' + CAST(d.VoucherLineId AS VARCHAR(20))))
                ) paying
                OUTER APPLY
                (
                    SELECT SUM(pl.DebitAmount) AS Amount
                    FROM accounting.VoucherLine pl
                    INNER JOIN accounting.Voucher pm ON pm.VoucherId = pl.VoucherId
                    INNER JOIN accounting.VoucherType pvt ON pvt.VoucherTypeId = pm.VoucherTypeId
                    WHERE pm.CompanyId = @CompanyId AND pvt.TypeCode <> N'BV'
                      AND pm.VoucherStatus <> N'Rejected'
                      AND pm.VoucherId <> ISNULL(@VoucherId, 0)
                      AND pl.BillReferenceNo = v.PostNo AND pl.AccountId = d.AccountId
                      AND (pl.BillDetailNo = CAST(d.VoucherLineId AS VARCHAR(50))
                        OR (pl.BillDetailNo IS NULL AND pl.BillKey = v.PostNo + N'|' + CAST(d.AccountId AS VARCHAR(20)) + N'|' + CAST(d.VoucherLineId AS VARCHAR(20))))
                ) paid
                WHERE v.CompanyId = @CompanyId
                  AND paying.Amount > 0
                  -- Nothing is due on a bill voucher that is not approved.
                  AND paying.Amount > CASE WHEN v.VoucherStatus = N'Approved'
                                           THEN d.CreditAmount - ISNULL(paid.Amount, 0) ELSE 0 END
            )
            BEGIN
                ROLLBACK TRANSACTION;
                SET @Message = N'A payment is more than the amount still due on its bill';
                RETURN;
            END
        END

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