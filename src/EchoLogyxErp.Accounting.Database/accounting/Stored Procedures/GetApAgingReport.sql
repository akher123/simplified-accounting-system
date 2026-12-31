CREATE PROCEDURE [accounting].[GetApAgingReport]
    @CompanyId   BIGINT,
    @UserId      BIGINT,
    @AsOfDate    DATE,
    @SupplierId  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    ------------------------------------------------------------
    -- 1. VALIDATION
    ------------------------------------------------------------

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

    ------------------------------------------------------------
    -- 2. VARIABLES
    ------------------------------------------------------------

    DECLARE @PayableAccountMainId BIGINT = 16;

    DECLARE @compName NVARCHAR(200);
    DECLARE @compAddr NVARCHAR(500);
    DECLARE @AsOfLabel NVARCHAR(50);

    SET @AsOfLabel =
        N'As of ' + FORMAT(@AsOfDate, 'dd MMM yyyy', 'en-US');

    SELECT
        @compName = c.CompanyName,
        @compAddr = c.[Address]
    FROM accounting.Company c
    WHERE c.CompanyId = @CompanyId;

    ------------------------------------------------------------
    -- 3. SEED PAYABLE ACCOUNTS
    ------------------------------------------------------------

    CREATE TABLE #AccountAgingReport
    (
        AccountId       BIGINT          NOT NULL,
        CompanyId       BIGINT          NOT NULL,
        AccountMainId   BIGINT          NOT NULL,
        AccountMapId    BIGINT          NULL,
        AccountCode     NVARCHAR(50)    NULL,
        AccountName     NVARCHAR(250)   NULL,
        LegacyCode      NVARCHAR(50)    NULL,
        SerialNo        INT             NULL,

        D1              DECIMAL(18, 2)  NOT NULL DEFAULT (0), -- 0-30 Days
        D2              DECIMAL(18, 2)  NOT NULL DEFAULT (0), -- 31-60 Days
        D3              DECIMAL(18, 2)  NOT NULL DEFAULT (0), -- 61-90 Days
        D4              DECIMAL(18, 2)  NOT NULL DEFAULT (0), -- Over 90 Days
        P1              DECIMAL(18, 2)  NOT NULL DEFAULT (0)  -- Payments within 90 Days
    );

    INSERT INTO #AccountAgingReport
    (
        AccountId,
        CompanyId,
        AccountMainId,
        AccountMapId,
        AccountCode,
        AccountName,
        LegacyCode,
        SerialNo
    )
    SELECT
        a.AccountId,
        a.CompanyId,
        a.AccountMainId,
        a.AccountMapId,
        a.AccountCode,
        a.AccountName,
        a.LegacyCode,
        a.SerialNo
    FROM accounting.Account a
    WHERE
        a.CompanyId = @CompanyId
        AND a.AccountMainId = @PayableAccountMainId
        AND
        (
            @SupplierId IS NULL
            OR EXISTS
            (
                SELECT 1
                FROM accounting.Supplier s
                WHERE s.SupplierID = @SupplierId
                  AND s.PayableAccountId = a.AccountId
            )
        );

    IF NOT EXISTS (SELECT 1 FROM #AccountAgingReport)
        RETURN;

    ------------------------------------------------------------
    -- 4. ROLLING BUCKETS AND FIFO PAYMENT ALLOCATION
    --    Buckets by voucher PostDate; allocation D4 -> D3 -> D2 -> D1
    ------------------------------------------------------------

    ;WITH RawAging AS
    (
        SELECT
            vl.AccountId,
            v.CompanyId,

             -- D1: Bills 0-30 days
            SUM(CASE
                WHEN v.PostDate >= DATEADD(DAY, -30, @AsOfDate)
                 AND v.PostDate < DATEADD(DAY, 1, @AsOfDate)
                THEN ISNULL(vl.CreditAmount, 0)
                ELSE 0
            END) AS BillD1,

             -- D2: Bills 31-60 days
            SUM(CASE
                WHEN v.PostDate >= DATEADD(DAY, -60, @AsOfDate)
                 AND v.PostDate < DATEADD(DAY, -30, @AsOfDate)
                THEN ISNULL(vl.CreditAmount, 0)
                ELSE 0
            END) AS BillD2,

             -- D3: Bills 61-90 days
            SUM(CASE
                WHEN v.PostDate >= DATEADD(DAY, -90, @AsOfDate)
                 AND v.PostDate < DATEADD(DAY, -60, @AsOfDate)
                THEN ISNULL(vl.CreditAmount, 0)
                ELSE 0
            END) AS BillD3,

              -- D4: Historical balance older than 90 days
            SUM(CASE
                WHEN v.PostDate < DATEADD(DAY, -90, @AsOfDate)
                THEN ISNULL(vl.CreditAmount, 0)
                   - ISNULL(vl.DebitAmount, 0)
                ELSE 0
            END) AS BillD4,

             -- P1: Payments within last 90 days
            SUM(CASE
                WHEN v.PostDate >= DATEADD(DAY, -90, @AsOfDate)
                 AND v.PostDate < DATEADD(DAY, 1, @AsOfDate)
                THEN ISNULL(vl.DebitAmount, 0)
                ELSE 0
            END) AS P1

        FROM accounting.VoucherLine vl
        INNER JOIN accounting.Voucher v
            ON v.VoucherId = vl.VoucherId
        INNER JOIN #AccountAgingReport ar
            ON ar.AccountId = vl.AccountId
           AND ar.CompanyId = v.CompanyId
        WHERE
            v.CompanyId = @CompanyId
            AND v.VoucherStatus = N'Approved'
            AND v.PostDate < DATEADD(DAY, 1, @AsOfDate)
        GROUP BY
            vl.AccountId,
            v.CompanyId
    ),

    PaymentAllocation AS
    (
        SELECT
            *,

            CASE
                WHEN P1 > BillD4
                THEN P1 - BillD4
                ELSE 0
            END AS PayAfterD4,

            CASE
                WHEN BillD4 > P1
                THEN BillD4 - P1
                ELSE 0
            END AS FinalD4

        FROM RawAging
    ),

    AllocationD3 AS
    (
        SELECT
            *,

            CASE
                WHEN PayAfterD4 > BillD3
                THEN PayAfterD4 - BillD3
                ELSE 0
            END AS PayAfterD3,

            CASE
                WHEN BillD3 > PayAfterD4
                THEN BillD3 - PayAfterD4
                ELSE 0
            END AS FinalD3

        FROM PaymentAllocation
    ),

    AllocationD2 AS
    (
        SELECT
            *,

            CASE
                WHEN PayAfterD3 > BillD2
                THEN PayAfterD3 - BillD2
                ELSE 0
            END AS PayAfterD2,

            CASE
                WHEN BillD2 > PayAfterD3
                THEN BillD2 - PayAfterD3
                ELSE 0
            END AS FinalD2

        FROM AllocationD3
    ),

    FinalCalculation AS
    (
        SELECT
            *,

            CASE
                WHEN BillD1 > PayAfterD2
                THEN BillD1 - PayAfterD2
                ELSE 0
            END AS FinalD1

        FROM AllocationD2
    )

    UPDATE AR
    SET
        AR.D1 = ISNULL(FC.FinalD1, 0),
        AR.D2 = ISNULL(FC.FinalD2, 0),
        AR.D3 = ISNULL(FC.FinalD3, 0),
        AR.D4 = ISNULL(FC.FinalD4, 0),
        AR.P1 = ISNULL(FC.P1, 0)
    FROM #AccountAgingReport AR
    LEFT JOIN FinalCalculation FC
        ON FC.AccountId = AR.AccountId
       AND FC.CompanyId = AR.CompanyId
    WHERE AR.CompanyId = @CompanyId;

    ------------------------------------------------------------
    -- 5. RETURN REPORT (detail rows + grand total)
    ------------------------------------------------------------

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
            @compName AS COMP_NAME,
            @compAddr AS COMP_ADDRESS,
            CAST(@AsOfDate AS DATETIME) AS AS_OF_DATE,
            @AsOfLabel AS AS_OF_LABEL,
            CAST(@UserId AS BIGINT) AS USER_ID,
            ar.AccountCode AS SUPPLIER_CODE,
            s.SupplierName AS SUPPLIER_NAME,
            CAST(ar.D1 AS DECIMAL(18, 2)) AS AMT_0_30,
            CAST(ar.D2 AS DECIMAL(18, 2)) AS AMT_31_60,
            CAST(ar.D3 AS DECIMAL(18, 2)) AS AMT_61_90,
            CAST(ar.D4 AS DECIMAL(18, 2)) AS AMT_OVER_90,
            CAST(ar.D1 + ar.D2 + ar.D3 + ar.D4 AS DECIMAL(18, 2)) AS TOTAL_PAYABLE,
            0 AS SortOrder,
            ar.SerialNo,
            ar.AccountCode
        FROM #AccountAgingReport ar
        INNER JOIN accounting.Supplier s
            ON s.PayableAccountId = ar.AccountId
        WHERE
            ar.CompanyId = @CompanyId
            AND ar.AccountMainId = @PayableAccountMainId
            AND (@SupplierId IS NULL OR s.SupplierID = @SupplierId)
            AND ar.D1 + ar.D2 + ar.D3 + ar.D4 > 0

        UNION ALL

        SELECT
            @compName,
            @compAddr,
            CAST(@AsOfDate AS DATETIME),
            @AsOfLabel,
            CAST(@UserId AS BIGINT),
            N'TOTAL',
            N'',
            CAST(SUM(ar.D1) AS DECIMAL(18, 2)),
            CAST(SUM(ar.D2) AS DECIMAL(18, 2)),
            CAST(SUM(ar.D3) AS DECIMAL(18, 2)),
            CAST(SUM(ar.D4) AS DECIMAL(18, 2)),
            CAST(SUM(ar.D1 + ar.D2 + ar.D3 + ar.D4) AS DECIMAL(18, 2)),
            1 AS SortOrder,
            NULL,
            NULL
        FROM #AccountAgingReport ar
        INNER JOIN accounting.Supplier s
            ON s.PayableAccountId = ar.AccountId
        WHERE
            ar.CompanyId = @CompanyId
            AND ar.AccountMainId = @PayableAccountMainId
            AND (@SupplierId IS NULL OR s.SupplierID = @SupplierId)
            AND ar.D1 + ar.D2 + ar.D3 + ar.D4 > 0
        HAVING COUNT(*) > 0
    ) AS r
    ORDER BY
        r.SortOrder,
        r.SerialNo,
        r.AccountCode;

    DROP TABLE #AccountAgingReport;

END;
GO