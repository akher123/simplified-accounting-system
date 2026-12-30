
CREATE   PROCEDURE accounting.GetSupplierBills
    @CompanyId       BIGINT,
    @SearchBillNo    VARCHAR(20)  = NULL,
    @SupplierId      INT          = NULL,
    @Status          VARCHAR(20)  = NULL,
    @SearchBillDate  DATE         = NULL,
    @PageNumber      INT          = 1,
    @PageSize        INT          = 50
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 200 SET @PageSize = 50;

    ;WITH Filtered AS
    (
        SELECT
            sb.SupplierBillId,
            sb.SupplierBillNo,
            sb.CompanyId,
            sb.SupplierId,
            sb.BillDate,
            sb.TotalAmount,
            sb.Status,
            sb.Remarks,
            sb.CreatedDate,
            sb.VoucherId,
            sb.PostedDate,
            ISNULL(s.SupplierName, N'') AS SupplierName,
            ISNULL(v.PostNo, N'') AS VoucherPostNo,
            ISNULL(v.VoucherStatus, N'') AS VoucherStatus
        FROM accounting.SupplierBill sb
        LEFT JOIN accounting.Supplier s ON s.SupplierID = sb.SupplierId
        LEFT JOIN accounting.Voucher v ON v.VoucherId = sb.VoucherId
        WHERE sb.CompanyId = @CompanyId
          AND (@SearchBillNo IS NULL OR @SearchBillNo = N'' OR sb.SupplierBillNo LIKE N'%' + @SearchBillNo + N'%')
          AND (@SupplierId IS NULL OR @SupplierId <= 0 OR sb.SupplierId = @SupplierId)
          AND (@Status IS NULL OR @Status = N'' OR sb.Status = @Status)
          AND (@SearchBillDate IS NULL OR sb.BillDate = @SearchBillDate)
    )
    SELECT *
    FROM Filtered
    ORDER BY BillDate DESC, SupplierBillId DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END