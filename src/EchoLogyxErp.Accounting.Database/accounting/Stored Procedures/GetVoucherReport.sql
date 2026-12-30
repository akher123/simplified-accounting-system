
CREATE   PROCEDURE accounting.GetVoucherReport
    @CompanyId BIGINT,
    @VoucherId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF @CompanyId IS NULL OR @CompanyId <= 0
    BEGIN
        RAISERROR(N'CompanyId is required.', 16, 1);
        RETURN;
    END;

    IF @VoucherId IS NULL OR @VoucherId <= 0
    BEGIN
        RAISERROR(N'VoucherId is required.', 16, 1);
        RETURN;
    END;

    DECLARE @total DECIMAL(18, 2) = (
        SELECT ISNULL(SUM(vl.DebitAmount), 0)
        FROM accounting.VoucherLine vl
        INNER JOIN accounting.Voucher v ON v.VoucherId = vl.VoucherId
        WHERE v.VoucherId = @VoucherId AND v.CompanyId = @CompanyId
    );

    SELECT
        m.PostNo                                          AS POST_ID,
        CAST(m.PostDate AS DATETIME)                      AS POST_DATE,
        c.CompanyName                                     AS COMPANY_NAME,
        m.VoucherNo                                       AS VOUCHER_NO,
        t.TypeName                                        AS VOUCHER_TYPE_NAME,
        m.Description                                     AS DESCRIPTION,
        ISNULL(u.DisplayName, CAST(m.CreatedBy AS NVARCHAR(20))) AS EMPLOYEE_NAME,
        m.ChequeNo                                        AS CHQ_NO,
        m.ChequeDate                                      AS CHQ_DATE,
        c.Address                                         AS ADDRESS,
        cc.CostCenterName                                 AS COST_CENTER_NAME,
        CAST(vl.DebitAmount AS FLOAT)                     AS DR_AMT,
        CAST(vl.CreditAmount AS FLOAT)                    AS CR_AMT,
        a.AccountName                                     AS SUB_CLASS_NAME,
        a.AccountCode                                     AS GL_CODE,
        vl.Description                                    AS REMARKS,
        accounting.fn_amount_in_words(@total)             AS AMOUNT_IN_WORD,
        CAST(N'' AS NVARCHAR(10))                         AS XSTATUS,
        ISNULL(p.ModeName, N'')                           AS PAYMENT_MODE,
        CAST(ISNULL(m.PaymentModeId, 0) AS BIGINT)        AS PAYMENT_MODE_ID,
        vl.BillNo                                         AS BILL_NO,
        CAST(m.VoucherTypeId AS INT)                      AS VOUCHER_TYPE_ID
    FROM accounting.Voucher m
    INNER JOIN accounting.VoucherLine vl ON vl.VoucherId = m.VoucherId
    INNER JOIN accounting.Company c ON c.CompanyId = m.CompanyId
    INNER JOIN accounting.VoucherType t ON t.VoucherTypeId = m.VoucherTypeId
    INNER JOIN accounting.Account a ON a.AccountId = vl.AccountId AND a.CompanyId = m.CompanyId
    INNER JOIN accounting.CostCenter cc ON cc.CostCenterId = vl.CostCenterId AND cc.CompanyId = m.CompanyId
    LEFT JOIN accounting.PaymentMode p ON p.PaymentModeId = m.PaymentModeId
    LEFT JOIN accounting.AppUser u ON u.UserId = m.CreatedBy
    WHERE m.VoucherId = @VoucherId
      AND m.CompanyId = @CompanyId
    ORDER BY vl.VoucherLineId;
END;