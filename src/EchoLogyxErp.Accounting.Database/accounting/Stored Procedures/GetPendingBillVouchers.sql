
CREATE   PROCEDURE accounting.GetPendingBillVouchers
    @CompanyId  BIGINT,
    @AccountId  BIGINT,
    @FromDate   DATE = NULL,
    @ToDate     DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        v.PostNo AS BillReferenceNo,
        v.VoucherNo,
        v.ChequeNo AS BillNo,
        v.PostDate,
        ISNULL(d.Description, v.Description) AS Description,
        d.CreditAmount AS BillAmount,
        ISNULL(p.PayAmount, 0) AS PayAmount,
        d.CreditAmount - ISNULL(p.PayAmount, 0) AS FinalAmount,
        d.VoucherLineId AS SourceVoucherLineId,
        CAST(d.VoucherLineId AS VARCHAR(50)) AS BillDetailNo,
        v.PostNo + N'|' + CAST(d.AccountId AS VARCHAR(20)) + N'|' + CAST(d.VoucherLineId AS VARCHAR(20)) AS BillKey,
        a.AccountCode,
        a.AccountName
    FROM accounting.Voucher v
    INNER JOIN accounting.VoucherType vt ON vt.VoucherTypeId = v.VoucherTypeId
    INNER JOIN accounting.VoucherLine d ON d.VoucherId = v.VoucherId
    INNER JOIN accounting.Account a ON a.AccountId = d.AccountId
    OUTER APPLY
    (
        SELECT SUM(pl.DebitAmount) AS PayAmount
        FROM accounting.VoucherLine pl
        INNER JOIN accounting.Voucher pm ON pm.VoucherId = pl.VoucherId
        INNER JOIN accounting.VoucherType pvt ON pvt.VoucherTypeId = pm.VoucherTypeId
        WHERE pm.CompanyId = @CompanyId
          AND pvt.TypeCode <> N'BV'
          AND pm.VoucherStatus <> N'Rejected'
          AND pl.BillReferenceNo = v.PostNo
          AND pl.AccountId = d.AccountId
          AND (
              pl.BillDetailNo = CAST(d.VoucherLineId AS VARCHAR(50))
              OR (pl.BillDetailNo IS NULL AND pl.BillKey = v.PostNo + N'|' + CAST(d.AccountId AS VARCHAR(20)) + N'|' + CAST(d.VoucherLineId AS VARCHAR(20)))
          )
    ) p
    WHERE v.CompanyId = @CompanyId
      AND v.VoucherStatus = N'Approved'
      AND vt.TypeCode = N'BV'
      AND d.AccountId = @AccountId
      AND d.CreditAmount > 0
      AND (@FromDate IS NULL OR v.PostDate >= @FromDate)
      AND (@ToDate IS NULL OR v.PostDate <= @ToDate)
      AND d.CreditAmount - ISNULL(p.PayAmount, 0) > 0
    ORDER BY v.PostDate DESC, v.VoucherId DESC;
END