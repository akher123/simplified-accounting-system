
CREATE   PROCEDURE accounting.CreateBvVoucherFromSupplierBill
    @SupplierBillId BIGINT,
    @CompanyId      BIGINT,
    @UserId         BIGINT,
    @VoucherId      BIGINT OUTPUT,
    @PostNo         VARCHAR(10) OUTPUT,
    @Success        BIT OUTPUT,
    @Message        NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;
    SET @VoucherId = 0;
    SET @PostNo = NULL;

    DECLARE @Status VARCHAR(20);
    DECLARE @ExistingVoucherId BIGINT;
    DECLARE @SupplierId INT;
    DECLARE @PayableAccountId BIGINT;
    DECLARE @SupplierBillNo VARCHAR(20);
    DECLARE @BillDate DATE;
    DECLARE @TotalAmount DECIMAL(18, 3);
    DECLARE @SupplierName NVARCHAR(200);
    DECLARE @VoucherTypeId BIGINT;
    DECLARE @CostCenterId BIGINT;
    DECLARE @BdtCurrencyId BIGINT;
    DECLARE @BdtExchangeRate DECIMAL(18, 6);
    DECLARE @TotalDebit DECIMAL(18, 2);
    DECLARE @TotalCredit DECIMAL(18, 2);
    DECLARE @MaxPostNo VARCHAR(10);
    DECLARE @VoucherNo VARCHAR(20);

    SELECT
        @Status = sb.Status,
        @ExistingVoucherId = sb.VoucherId,
        @SupplierId = sb.SupplierId,
        @SupplierBillNo = sb.SupplierBillNo,
        @BillDate = sb.BillDate,
        @TotalAmount = sb.TotalAmount
    FROM accounting.SupplierBill sb
    WHERE sb.SupplierBillId = @SupplierBillId AND sb.CompanyId = @CompanyId;

    IF @Status IS NULL
    BEGIN
        SET @Message = N'Supplier bill not found.';
        RETURN;
    END

    IF @Status <> N'Submitted'
    BEGIN
        SET @Message = N'Only submitted bills can be accepted and vouchered.';
        RETURN;
    END

    -- A bill returned after its voucher was rejected rewrites that voucher, keeping its numbers.
    IF @ExistingVoucherId IS NOT NULL
    BEGIN
        SELECT @PostNo = PostNo
        FROM accounting.Voucher
        WHERE VoucherId = @ExistingVoucherId AND CompanyId = @CompanyId AND VoucherStatus = N'Rejected';

        IF @PostNo IS NULL
        BEGIN
            SET @Message = N'Supplier bill already has a voucher.';
            RETURN;
        END
    END

    SELECT @PayableAccountId = s.PayableAccountId, @SupplierName = s.SupplierName
    FROM accounting.Supplier s
    WHERE s.SupplierID = @SupplierId;

    IF @PayableAccountId IS NULL OR @PayableAccountId <= 0
    BEGIN
        SET @Message = N'Supplier payable GL account is not configured.';
        RETURN;
    END

    SELECT @VoucherTypeId = vt.VoucherTypeId
    FROM accounting.VoucherType vt
    WHERE vt.TypeCode = N'BV';

    IF @VoucherTypeId IS NULL
    BEGIN
        SET @Message = N'Bill voucher type (BV) is not configured.';
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM accounting.SupplierBillDetail d
        INNER JOIN inventory.MaterialReceive mr ON mr.MaterialReceiveId = d.MaterialReceiveId
        WHERE d.SupplierBillId = @SupplierBillId
          AND (mr.AccountId IS NULL OR mr.AccountId <= 0))
    BEGIN
        SET @Message = N'Every linked MRR must have a store GL account.';
        RETURN;
    END

    SELECT
        @BdtCurrencyId = cur.CurrencyId,
        @BdtExchangeRate = cur.ExchangeRate
    FROM accounting.Currency cur
    WHERE cur.CompanyId = @CompanyId
      AND cur.CurrencyCode = N'BDT';

    IF @BdtCurrencyId IS NULL
    BEGIN
        SET @Message = N'BDT currency is not configured for this company. Add BDT in Currencies master setup.';
        RETURN;
    END

    SET @CostCenterId = 1;

    IF NOT EXISTS (
        SELECT 1
        FROM accounting.CostCenter c
        WHERE c.CostCenterId = @CostCenterId
          AND c.CompanyId = @CompanyId)
    BEGIN
        SET @Message = N'Cost center 1 is not found for this company.';
        RETURN;
    END

    SELECT @TotalDebit = ISNULL(SUM(ROUND(d.Amount, 2)), 0)
    FROM accounting.SupplierBillDetail d
    WHERE d.SupplierBillId = @SupplierBillId;

    SET @TotalCredit = ROUND(@TotalAmount, 2);

    IF @TotalDebit <> @TotalCredit
    BEGIN
        SET @Message = N'Bill line totals do not match the bill header amount after rounding.';
        RETURN;
    END

    IF @ExistingVoucherId IS NULL
    BEGIN

    SELECT @MaxPostNo = ISNULL(MAX(PostNo), N'0000000000')
    FROM accounting.Voucher WITH (TABLOCKX)
    WHERE CompanyId = @CompanyId;

    DECLARE @Num BIGINT = TRY_CAST(@MaxPostNo AS BIGINT);
    IF @Num IS NULL SET @Num = 0;
    SET @Num = @Num + 1;
    SET @PostNo = RIGHT(REPLICATE(N'0', 10) + CAST(@Num AS VARCHAR(10)), 10);
    SET @VoucherNo = @SupplierBillNo;

    IF EXISTS (
        SELECT 1 FROM accounting.Voucher
        WHERE CompanyId = @CompanyId AND VoucherTypeId = @VoucherTypeId AND VoucherNo = @VoucherNo)
    BEGIN
        SET @VoucherNo = @PostNo;
    END

    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @ExistingVoucherId IS NULL
        BEGIN

        INSERT INTO accounting.Voucher
        (
            CompanyId, VoucherTypeId, PaymentModeId, PostNo, PostDate, VoucherNo,
            Description, ReferenceNo, VoucherStatus, CreatedBy, CreatedDate
        )
        VALUES
        (
            @CompanyId, @VoucherTypeId, NULL, @PostNo, @BillDate, @VoucherNo,
            LEFT(N'BV — ' + ISNULL(@SupplierName, N'') + N' — ' + @SupplierBillNo, 250),
            @SupplierBillNo, N'Submitted', @UserId, SYSUTCDATETIME()
        );

        SET @VoucherId = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            SET @VoucherId = @ExistingVoucherId;

            UPDATE accounting.Voucher
            SET PostDate = @BillDate,
                Description = LEFT(N'BV — ' + ISNULL(@SupplierName, N'') + N' — ' + @SupplierBillNo, 250),
                VoucherStatus = N'Submitted',
                RejectionReason = NULL,
                UpdatedBy = @UserId,
                UpdatedDate = SYSUTCDATETIME()
            WHERE VoucherId = @VoucherId;

            DELETE FROM accounting.VoucherLine WHERE VoucherId = @VoucherId;
        END

        INSERT INTO accounting.VoucherLine
        (
            VoucherId, AccountId, CostCenterId, CurrencyId,
            DebitAmount, CreditAmount, Description,
            ExchangeRate,
            BillNo, BillDate, BillReferenceNo, BillDetailNo, BillKey
        )
        SELECT
            @VoucherId,
            mr.AccountId,
            @CostCenterId,
            @BdtCurrencyId,
            ROUND(d.Amount, 2),
            0,
            LEFT(N'MRR ' + mr.MRRNo, 250),
            @BdtExchangeRate,
            mr.BillNo,
            mr.BillDate,
            @SupplierBillNo,
            CAST(d.SupplierBillDetailId AS VARCHAR(50)),
            @SupplierBillNo + N'|' + CAST(mr.AccountId AS VARCHAR(20)) + N'|' + CAST(d.SupplierBillDetailId AS VARCHAR(20))
        FROM accounting.SupplierBillDetail d
        INNER JOIN inventory.MaterialReceive mr ON mr.MaterialReceiveId = d.MaterialReceiveId
        WHERE d.SupplierBillId = @SupplierBillId;

        INSERT INTO accounting.VoucherLine
        (
            VoucherId, AccountId, CostCenterId, CurrencyId,
            DebitAmount, CreditAmount, Description,
            ExchangeRate,
            BillNo, BillDate, BillReferenceNo, BillDetailNo, BillKey
        )
        VALUES
        (
            @VoucherId,
            @PayableAccountId,
            @CostCenterId,
            @BdtCurrencyId,
            0,
            @TotalCredit,
            LEFT(N'AP — ' + ISNULL(@SupplierName, N''), 250),
            @BdtExchangeRate,
            @SupplierBillNo,
            @BillDate,
            @SupplierBillNo,
            N'AP',
            @SupplierBillNo + N'|' + CAST(@PayableAccountId AS VARCHAR(20)) + N'|AP'
        );

        UPDATE accounting.SupplierBill
        SET Status = N'Accepted',
            VerifiedBy = @UserId,
            VerifiedDate = SYSUTCDATETIME(),
            RejectionReason = NULL,
            VoucherId = @VoucherId
        WHERE SupplierBillId = @SupplierBillId AND CompanyId = @CompanyId;

        COMMIT TRANSACTION;
        SET @Success = 1;
        SET @Message = N'Supplier bill accepted. BV ref ' + @PostNo + N' created (pending senior approval).';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @VoucherId = 0;
        SET @PostNo = NULL;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END