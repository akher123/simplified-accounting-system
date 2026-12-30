
CREATE   PROCEDURE accounting.GetVouchers
    @CompanyId    BIGINT,
    @SearchPostNo VARCHAR(10)  = NULL,
    @SearchVoucherNo VARCHAR(20) = NULL,
    @SearchDate   DATE = NULL,
    @VoucherStatus VARCHAR(20) = NULL,
    @PageNumber   INT = 1,
    @PageSize     INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF ISNULL(@PageNumber, 0) < 1 SET @PageNumber = 1;
    IF ISNULL(@PageSize, 0) < 1 SET @PageSize = 20;

    ;WITH src AS
    (
        SELECT
            v.VoucherId,
            v.CompanyId,
            v.PostNo,
            v.VoucherNo,
            vt.TypeCode,
            vt.TypeName,
            v.PostDate,
            v.VoucherTypeId,
            v.Description,
            v.ChequeNo,
            v.ChequeDate,
            v.AccountName,
            v.VoucherStatus,
            v.RejectionReason,
            ISNULL(approver.DisplayName, approver.UserName) AS ApprovedByDisplayName,
            ISNULL(lineTotals.TotalAmount, 0) AS TotalAmount
        FROM accounting.Voucher v
        INNER JOIN accounting.VoucherType vt ON vt.VoucherTypeId = v.VoucherTypeId
        LEFT JOIN accounting.AppUser approver ON approver.UserId = v.ApprovedBy
        LEFT JOIN (
            SELECT vl.VoucherId, SUM(vl.DebitAmount) AS TotalAmount
            FROM accounting.VoucherLine vl
            GROUP BY vl.VoucherId
        ) lineTotals ON lineTotals.VoucherId = v.VoucherId
        WHERE v.CompanyId = @CompanyId
          AND (@SearchPostNo IS NULL OR @SearchPostNo = '' OR v.PostNo LIKE '%' + @SearchPostNo + '%')
          AND (@SearchVoucherNo IS NULL OR @SearchVoucherNo = '' OR v.VoucherNo LIKE '%' + @SearchVoucherNo + '%')
          AND (@SearchDate IS NULL OR v.PostDate = @SearchDate)
          AND (@VoucherStatus IS NULL OR @VoucherStatus = '' OR v.VoucherStatus = @VoucherStatus)
    )
    SELECT *, COUNT(*) OVER() AS TotalRecords
    FROM src
    ORDER BY PostDate DESC, VoucherId DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END