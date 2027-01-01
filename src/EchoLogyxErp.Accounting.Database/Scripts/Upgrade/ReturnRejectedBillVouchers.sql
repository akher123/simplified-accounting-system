-- Run once after publishing the role access rules: bills whose voucher was already rejected
-- are returned to the preparer, so that they can be corrected and verified again.
UPDATE sb
SET Status = N'Returned',
    RejectionReason = v.RejectionReason
FROM accounting.SupplierBill sb
INNER JOIN accounting.Voucher v ON v.VoucherId = sb.VoucherId
WHERE v.VoucherStatus = N'Rejected'
  AND sb.Status = N'Accepted';
