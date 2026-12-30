
CREATE   PROCEDURE inventory.GetMaterialReceives
    @CompanyId       BIGINT,
    @SearchMRRNo     VARCHAR(8)   = NULL,
    @SearchReceiveNo NVARCHAR(30) = NULL,
    @SearchReceiveDate DATE = NULL,
    @SearchPoNo      VARCHAR(50)  = NULL,
    @SupplierId      INT = NULL,
    @PageNumber      INT = 1,
    @PageSize        INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 200 SET @PageSize = 50;

    ;WITH Filtered AS
    (
        SELECT
            mr.MaterialReceiveId,
            mr.MRRNo,
            mr.PoNo,
            mr.CompanyId,
            mr.SupplierId,
            mr.ReceiveNo,
            mr.ReceiveDate,
            mr.BillNo,
            mr.BillDate,
            mr.AccountId,
            mr.Remarks,
            mr.CreatedDate,
            ISNULL(s.SupplierName, N'') AS SupplierName,
            ISNULL(
                (SELECT SUM(d.Amount) FROM inventory.MaterialReceiveDetail d WHERE d.MaterialReceiveId = mr.MaterialReceiveId),
                0) AS LineTotal
        FROM inventory.MaterialReceive mr
        LEFT JOIN accounting.Supplier s ON s.SupplierID = mr.SupplierId
        WHERE mr.CompanyId = @CompanyId
          AND (@SearchMRRNo IS NULL OR @SearchMRRNo = N'' OR mr.MRRNo LIKE N'%' + @SearchMRRNo + N'%')
          AND (@SearchReceiveNo IS NULL OR @SearchReceiveNo = N'' OR mr.ReceiveNo LIKE N'%' + @SearchReceiveNo + N'%')
          AND (@SearchPoNo IS NULL OR @SearchPoNo = N'' OR mr.PoNo LIKE N'%' + @SearchPoNo + N'%')
          AND (@SearchReceiveDate IS NULL OR mr.ReceiveDate = @SearchReceiveDate)
          AND (@SupplierId IS NULL OR @SupplierId <= 0 OR mr.SupplierId = @SupplierId)
    )
    SELECT *
    FROM Filtered
    ORDER BY ReceiveDate DESC, MaterialReceiveId DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END