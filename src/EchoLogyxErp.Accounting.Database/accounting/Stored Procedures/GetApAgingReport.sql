
CREATE   PROCEDURE accounting.GetApAgingReport
    @CompanyId   BIGINT,
    @UserId      BIGINT,
    @AsOfDate    DATE,
    @SupplierId  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @CompanyId IS NULL OR @CompanyId <= 0
    BEGIN
        RAISERROR(N'CompanyId is required.', 16, 1);
        RETURN;
    END;

    IF @AsOfDate IS NULL
    BEGIN
        RAISERROR(N'AsOfDate is required.', 16, 1);
        RETURN;
    END;

    DECLARE @PayableAccountMainId BIGINT = 16;
    DECLARE @compName NVARCHAR(200);
    DECLARE @compAddr NVARCHAR(500);
    DECLARE @AsOfLabel NVARCHAR(50) = N'As of ' + FORMAT(@AsOfDate, 'dd MMM yyyy', 'en-US');

    SELECT
        @compName = c.CompanyName,
        @compAddr = c.Address
    FROM accounting.Company c
    WHERE c.CompanyId = @CompanyId;

    CREATE TABLE #Movements
    (
        SUPPLIER_ID      INT           NOT NULL,
        SUPPLIER_CODE    NVARCHAR(50)  NULL,
        SUPPLIER_NAME    NVARCHAR(200) NULL,
        VOUCHER_LINE_ID  BIGINT        NOT NULL,
        POST_DATE        DATETIME      NOT NULL,
        AGING_DATE       DATE          NOT NULL,
        DEBIT_AMOUNT     DECIMAL(18, 2) NOT NULL,
        CREDIT_AMOUNT    DECIMAL(18, 2) NOT NULL
    );

    INSERT INTO #Movements
    (
        SUPPLIER_ID,
        SUPPLIER_CODE,
        SUPPLIER_NAME,
        VOUCHER_LINE_ID,
        POST_DATE,
        AGING_DATE,
        DEBIT_AMOUNT,
        CREDIT_AMOUNT
    )
    SELECT
        s.SupplierID,
        a.AccountCode,
        s.SupplierName,
        vl.VoucherLineId,
        CAST(v.PostDate AS DATETIME),
        CAST(COALESCE(vl.BillDate, v.PostDate) AS DATE),
        ISNULL(vl.DebitAmount, 0),
        ISNULL(vl.CreditAmount, 0)
    FROM accounting.Supplier s
    INNER JOIN accounting.Account a
        ON a.AccountId = s.PayableAccountId
       AND a.CompanyId = @CompanyId
       AND a.AccountMainId = @PayableAccountMainId
    INNER JOIN accounting.VoucherLine vl
        ON vl.AccountId = s.PayableAccountId
    INNER JOIN accounting.Voucher v
        ON v.VoucherId = vl.VoucherId
       AND v.CompanyId = @CompanyId
    WHERE s.PayableAccountId IS NOT NULL
      AND (s.IsActive = 1 OR s.IsActive IS NULL)
      AND (@SupplierId IS NULL OR s.SupplierID = @SupplierId)
      AND v.VoucherStatus = N'Approved'
      AND v.PostDate <= @AsOfDate
      AND (vl.DebitAmount <> 0 OR vl.CreditAmount <> 0);

    IF NOT EXISTS (SELECT 1 FROM #Movements)
    BEGIN
        RETURN;
    END;

    CREATE TABLE #SupplierNet
    (
        SUPPLIER_ID    INT            NOT NULL PRIMARY KEY,
        SUPPLIER_CODE  NVARCHAR(50)   NULL,
        SUPPLIER_NAME  NVARCHAR(200)  NULL,
        TotalDebit     DECIMAL(18, 2) NOT NULL,
        TotalCredit    DECIMAL(18, 2) NOT NULL,
        NetPayable     DECIMAL(18, 2) NOT NULL
    );

    INSERT INTO #SupplierNet
    (
        SUPPLIER_ID,
        SUPPLIER_CODE,
        SUPPLIER_NAME,
        TotalDebit,
        TotalCredit,
        NetPayable
    )
    SELECT
        m.SUPPLIER_ID,
        MAX(m.SUPPLIER_CODE),
        MAX(m.SUPPLIER_NAME),
        SUM(m.DEBIT_AMOUNT),
        SUM(m.CREDIT_AMOUNT),
        SUM(m.DEBIT_AMOUNT) - SUM(m.CREDIT_AMOUNT)
    FROM #Movements m
    GROUP BY m.SUPPLIER_ID
    HAVING SUM(m.DEBIT_AMOUNT) - SUM(m.CREDIT_AMOUNT) > 0;

    IF NOT EXISTS (SELECT 1 FROM #SupplierNet)
    BEGIN
        RETURN;
    END;

    CREATE TABLE #OpenDebits
    (
        SUPPLIER_ID     INT            NOT NULL,
        VOUCHER_LINE_ID BIGINT         NOT NULL,
        AGING_DATE      DATE           NOT NULL,
        POST_DATE       DATETIME       NOT NULL,
        Remaining       DECIMAL(18, 2) NOT NULL,
        PRIMARY KEY (SUPPLIER_ID, VOUCHER_LINE_ID)
    );

    INSERT INTO #OpenDebits
    (
        SUPPLIER_ID,
        VOUCHER_LINE_ID,
        AGING_DATE,
        POST_DATE,
        Remaining
    )
    SELECT
        m.SUPPLIER_ID,
        m.VOUCHER_LINE_ID,
        m.AGING_DATE,
        m.POST_DATE,
        m.DEBIT_AMOUNT
    FROM #Movements m
    INNER JOIN #SupplierNet sn
        ON sn.SUPPLIER_ID = m.SUPPLIER_ID
    WHERE m.DEBIT_AMOUNT > 0;

    DECLARE @Sid INT;
    DECLARE @PaymentPool DECIMAL(18, 2);
    DECLARE @VoucherLineId BIGINT;
    DECLARE @Remaining DECIMAL(18, 2);
    DECLARE @Applied DECIMAL(18, 2);

    DECLARE supplier_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT SUPPLIER_ID, TotalCredit
        FROM #SupplierNet;

    OPEN supplier_cursor;
    FETCH NEXT FROM supplier_cursor INTO @Sid, @PaymentPool;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        WHILE @PaymentPool > 0
        BEGIN
            SELECT TOP (1)
                @VoucherLineId = od.VOUCHER_LINE_ID,
                @Remaining = od.Remaining
            FROM #OpenDebits od
            WHERE od.SUPPLIER_ID = @Sid
              AND od.Remaining > 0
            ORDER BY od.AGING_DATE, od.POST_DATE, od.VOUCHER_LINE_ID;

            IF @@ROWCOUNT = 0
                BREAK;

            SET @Applied = CASE WHEN @PaymentPool >= @Remaining THEN @Remaining ELSE @PaymentPool END;

            UPDATE #OpenDebits
            SET Remaining = Remaining - @Applied
            WHERE SUPPLIER_ID = @Sid
              AND VOUCHER_LINE_ID = @VoucherLineId;

            SET @PaymentPool = @PaymentPool - @Applied;
        END;

        FETCH NEXT FROM supplier_cursor INTO @Sid, @PaymentPool;
    END;

    CLOSE supplier_cursor;
    DEALLOCATE supplier_cursor;

    CREATE TABLE #SupplierBuckets
    (
        SUPPLIER_ID     INT            NOT NULL PRIMARY KEY,
        SUPPLIER_CODE   NVARCHAR(50)   NULL,
        SUPPLIER_NAME   NVARCHAR(200)  NULL,
        NetPayable      DECIMAL(18, 2) NOT NULL,
        AMT_0_30        DECIMAL(18, 2) NOT NULL,
        AMT_31_60       DECIMAL(18, 2) NOT NULL,
        AMT_61_90       DECIMAL(18, 2) NOT NULL,
        AMT_OVER_90     DECIMAL(18, 2) NOT NULL,
        TOTAL_PAYABLE   DECIMAL(18, 2) NOT NULL
    );

    INSERT INTO #SupplierBuckets
    (
        SUPPLIER_ID,
        SUPPLIER_CODE,
        SUPPLIER_NAME,
        NetPayable,
        AMT_0_30,
        AMT_31_60,
        AMT_61_90,
        AMT_OVER_90,
        TOTAL_PAYABLE
    )
    SELECT
        sn.SUPPLIER_ID,
        sn.SUPPLIER_CODE,
        sn.SUPPLIER_NAME,
        sn.NetPayable,
        ISNULL(SUM(CASE
            WHEN od.Remaining <= 0 THEN 0
            WHEN CASE WHEN DATEDIFF(DAY, od.AGING_DATE, @AsOfDate) < 0 THEN 0 ELSE DATEDIFF(DAY, od.AGING_DATE, @AsOfDate) END <= 30
                THEN od.Remaining
            ELSE 0
        END), 0),
        ISNULL(SUM(CASE
            WHEN od.Remaining <= 0 THEN 0
            WHEN CASE WHEN DATEDIFF(DAY, od.AGING_DATE, @AsOfDate) < 0 THEN 0 ELSE DATEDIFF(DAY, od.AGING_DATE, @AsOfDate) END BETWEEN 31 AND 60
                THEN od.Remaining
            ELSE 0
        END), 0),
        ISNULL(SUM(CASE
            WHEN od.Remaining <= 0 THEN 0
            WHEN CASE WHEN DATEDIFF(DAY, od.AGING_DATE, @AsOfDate) < 0 THEN 0 ELSE DATEDIFF(DAY, od.AGING_DATE, @AsOfDate) END BETWEEN 61 AND 90
                THEN od.Remaining
            ELSE 0
        END), 0),
        ISNULL(SUM(CASE
            WHEN od.Remaining <= 0 THEN 0
            WHEN CASE WHEN DATEDIFF(DAY, od.AGING_DATE, @AsOfDate) < 0 THEN 0 ELSE DATEDIFF(DAY, od.AGING_DATE, @AsOfDate) END > 90
                THEN od.Remaining
            ELSE 0
        END), 0),
        0
    FROM #SupplierNet sn
    LEFT JOIN #OpenDebits od
        ON od.SUPPLIER_ID = sn.SUPPLIER_ID
    GROUP BY
        sn.SUPPLIER_ID,
        sn.SUPPLIER_CODE,
        sn.SUPPLIER_NAME,
        sn.NetPayable;

    UPDATE b
    SET AMT_OVER_90 = b.AMT_OVER_90 + (b.NetPayable - (b.AMT_0_30 + b.AMT_31_60 + b.AMT_61_90 + b.AMT_OVER_90))
    FROM #SupplierBuckets b
    WHERE b.NetPayable > (b.AMT_0_30 + b.AMT_31_60 + b.AMT_61_90 + b.AMT_OVER_90) + 0.005;

    UPDATE #SupplierBuckets
    SET TOTAL_PAYABLE = AMT_0_30 + AMT_31_60 + AMT_61_90 + AMT_OVER_90;

    DELETE FROM #SupplierBuckets
    WHERE TOTAL_PAYABLE <= 0;

    IF NOT EXISTS (SELECT 1 FROM #SupplierBuckets)
    BEGIN
        RETURN;
    END;

    SELECT
        r.COMP_NAME,
        r.COMP_ADDRESS,
        r.AS_OF_DATE,
        r.AS_OF_LABEL,
        r.USER_ID,
        r.SUPPLIER_CODE,
        r.SUPPLIER_NAME,
        r.AMT_0_30,
        r.AMT_31_60,
        r.AMT_61_90,
        r.AMT_OVER_90,
        r.TOTAL_PAYABLE
    FROM
    (
        SELECT
            @compName                    AS COMP_NAME,
            @compAddr                    AS COMP_ADDRESS,
            CAST(@AsOfDate AS DATETIME)  AS AS_OF_DATE,
            @AsOfLabel                   AS AS_OF_LABEL,
            CAST(@UserId AS BIGINT)      AS USER_ID,
            b.SUPPLIER_CODE              AS SUPPLIER_CODE,
            b.SUPPLIER_NAME              AS SUPPLIER_NAME,
            b.AMT_0_30                   AS AMT_0_30,
            b.AMT_31_60                  AS AMT_31_60,
            b.AMT_61_90                  AS AMT_61_90,
            b.AMT_OVER_90                AS AMT_OVER_90,
            b.TOTAL_PAYABLE              AS TOTAL_PAYABLE
        FROM #SupplierBuckets b

        UNION ALL

        SELECT
            @compName                    AS COMP_NAME,
            @compAddr                    AS COMP_ADDRESS,
            CAST(@AsOfDate AS DATETIME)  AS AS_OF_DATE,
            @AsOfLabel                   AS AS_OF_LABEL,
            CAST(@UserId AS BIGINT)      AS USER_ID,
            N'TOTAL'                     AS SUPPLIER_CODE,
            N''                          AS SUPPLIER_NAME,
            SUM(b.AMT_0_30)              AS AMT_0_30,
            SUM(b.AMT_31_60)             AS AMT_31_60,
            SUM(b.AMT_61_90)             AS AMT_61_90,
            SUM(b.AMT_OVER_90)           AS AMT_OVER_90,
            SUM(b.TOTAL_PAYABLE)         AS TOTAL_PAYABLE
        FROM #SupplierBuckets b
    ) AS r
    ORDER BY
        CASE WHEN r.SUPPLIER_CODE = N'TOTAL' THEN 1 ELSE 0 END,
        r.SUPPLIER_CODE;
END;