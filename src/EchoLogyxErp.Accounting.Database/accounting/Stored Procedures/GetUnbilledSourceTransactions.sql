
CREATE   PROCEDURE accounting.GetUnbilledSourceTransactions
    @CompanyId              BIGINT,
    @SupplierId             INT = NULL,
    @SourceType             VARCHAR(20) = NULL,
    @FromDate               DATE = NULL,
    @ToDate                 DATE = NULL,
    @ExcludeSupplierBillId  BIGINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        st.SourceTransactionId,
        st.CompanyId,
        st.SupplierId,
        s.SupplierName,
        st.SourceType,
        st.TransactionDate,
        st.ReferenceNo,
        st.Description,
        st.Quantity,
        st.Rate,
        st.Amount,
        st.CostCenterId,
        st.ExpenseAccountId,
        st.CreatedDate
    FROM accounting.SourceTransaction st
    INNER JOIN dbo.Supplier s ON s.SupplierID = st.SupplierId
    WHERE st.CompanyId = @CompanyId
      AND st.IsBilled = 0
      AND st.SupplierBillLineId IS NULL
      AND (@SupplierId IS NULL OR st.SupplierId = @SupplierId)
      AND (@SourceType IS NULL OR @SourceType = '' OR st.SourceType = @SourceType)
      AND (@FromDate IS NULL OR st.TransactionDate >= @FromDate)
      AND (@ToDate IS NULL OR st.TransactionDate <= @ToDate)
      AND NOT EXISTS (
          SELECT 1
          FROM accounting.SupplierBillLine bl
          INNER JOIN accounting.SupplierBill b ON b.SupplierBillId = bl.SupplierBillId
          WHERE bl.SourceTransactionId = st.SourceTransactionId
            AND b.BillStatus IN (N'Draft', N'Submitted')
            AND (@ExcludeSupplierBillId IS NULL OR b.SupplierBillId <> @ExcludeSupplierBillId)
      )
    ORDER BY st.TransactionDate, st.SourceTransactionId;
END