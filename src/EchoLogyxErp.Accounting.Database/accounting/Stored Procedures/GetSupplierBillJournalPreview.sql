
CREATE   PROCEDURE accounting.GetSupplierBillJournalPreview
    @SupplierBillId BIGINT,
    @CompanyId      BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SupplierId INT;
    DECLARE @PayableAccountId BIGINT;
    DECLARE @SupplierBillNo VARCHAR(20);
    DECLARE @BillDate DATE;
    DECLARE @Status VARCHAR(20);
    DECLARE @TotalAmount DECIMAL(18, 3);
    DECLARE @CostCenterId BIGINT;

    SELECT
        @SupplierId = sb.SupplierId,
        @SupplierBillNo = sb.SupplierBillNo,
        @BillDate = sb.BillDate,
        @Status = sb.Status,
        @TotalAmount = sb.TotalAmount
    FROM accounting.SupplierBill sb
    WHERE sb.SupplierBillId = @SupplierBillId AND sb.CompanyId = @CompanyId;

    IF @Status IS NULL
    BEGIN
        RETURN;
    END

    SELECT @PayableAccountId = s.PayableAccountId
    FROM accounting.Supplier s
    WHERE s.SupplierID = @SupplierId;

    SELECT TOP 1 @CostCenterId = c.CostCenterId
    FROM accounting.CostCenter c
    WHERE c.CompanyId = @CompanyId
    ORDER BY c.CostCenterCode;

    SELECT
        N'Debit' AS LineType,
        d.SupplierBillDetailId,
        mr.AccountId,
        ISNULL(a.AccountCode, N'') AS AccountCode,
        ISNULL(a.AccountName, N'') AS AccountName,
        ROUND(d.Amount, 2) AS DebitAmount,
        CAST(0 AS DECIMAL(18, 2)) AS CreditAmount,
        mr.BillNo AS BillNo,
        mr.BillDate AS BillDate,
        mr.MRRNo AS LineDescription
    FROM accounting.SupplierBillDetail d
    INNER JOIN inventory.MaterialReceive mr ON mr.MaterialReceiveId = d.MaterialReceiveId
    LEFT JOIN accounting.Account a ON a.AccountId = mr.AccountId
    WHERE d.SupplierBillId = @SupplierBillId

    UNION ALL

    SELECT
        N'Credit' AS LineType,
        CAST(NULL AS BIGINT) AS SupplierBillDetailId,
        @PayableAccountId AS AccountId,
        ISNULL(ap.AccountCode, N'') AS AccountCode,
        ISNULL(ap.AccountName, N'') AS AccountName,
        CAST(0 AS DECIMAL(18, 2)) AS DebitAmount,
        ROUND(@TotalAmount, 2) AS CreditAmount,
        @SupplierBillNo AS BillNo,
        @BillDate AS BillDate,
        N'Supplier payable' AS LineDescription
    FROM (SELECT 1 AS x) dummy
    LEFT JOIN accounting.Account ap ON ap.AccountId = @PayableAccountId

    ORDER BY LineType DESC, SupplierBillDetailId;
END