
CREATE   PROCEDURE accounting.SaveVoucherTempLine
    @VoucherTempLineId BIGINT = NULL,
    @CompanyId         BIGINT,
    @UserId            BIGINT,
    @VoucherTypeId     BIGINT,
    @AccountId         BIGINT,
    @CostCenterId      BIGINT,
    @CurrencyId        BIGINT = NULL,
    @DebitAmount       DECIMAL(18, 2) = 0,
    @CreditAmount      DECIMAL(18, 2) = 0,
    @Description       NVARCHAR(250) = NULL,
    @ExchangeRate      DECIMAL(18, 6) = NULL,
    @BillNo            VARCHAR(50) = NULL,
    @BillReferenceNo   VARCHAR(50) = NULL,
    @BillDetailNo      VARCHAR(50) = NULL,
    @BillKey           VARCHAR(100) = NULL,
    @NewTempLineId     BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @NewTempLineId = 0;

    IF ISNULL(@VoucherTempLineId, 0) > 0
    BEGIN
        UPDATE accounting.VoucherTempLine
        SET VoucherTypeId = @VoucherTypeId,
            AccountId = @AccountId,
            CostCenterId = @CostCenterId,
            CurrencyId = @CurrencyId,
            DebitAmount = ISNULL(@DebitAmount, 0),
            CreditAmount = ISNULL(@CreditAmount, 0),
            Description = @Description,
            ExchangeRate = @ExchangeRate,
            BillNo = @BillNo,
            BillReferenceNo = @BillReferenceNo,
            BillDetailNo = @BillDetailNo,
            BillKey = @BillKey
        WHERE VoucherTempLineId = @VoucherTempLineId
          AND CompanyId = @CompanyId
          AND UserId = @UserId;

        SET @NewTempLineId = @VoucherTempLineId;
        RETURN;
    END

    INSERT INTO accounting.VoucherTempLine
    (
        CompanyId, UserId, VoucherTypeId, AccountId, CostCenterId, CurrencyId,
        DebitAmount, CreditAmount, Description, ExchangeRate,
        BillNo, BillReferenceNo, BillDetailNo, BillKey
    )
    VALUES
    (
        @CompanyId, @UserId, @VoucherTypeId, @AccountId, @CostCenterId, @CurrencyId,
        ISNULL(@DebitAmount, 0), ISNULL(@CreditAmount, 0), @Description, @ExchangeRate,
        @BillNo, @BillReferenceNo, @BillDetailNo, @BillKey
    );

    SET @NewTempLineId = SCOPE_IDENTITY();
END