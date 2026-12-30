using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface ISupplierBillRepository
    {
        string GetNextSupplierBillNo(long companyId);

        IEnumerable<SupplierBillListItem> GetSupplierBills(
            long companyId,
            string searchBillNo,
            int? supplierId,
            string status,
            DateTime? searchBillDate,
            int pageNumber,
            int pageSize);

        SupplierBill GetSupplierBillById(long supplierBillId, long companyId);

        IEnumerable<SupplierBillDetailListItem> GetSupplierBillDetails(long supplierBillId);

        IEnumerable<BillableMaterialReceiveListItem> GetBillableMaterialReceives(
            long companyId,
            int supplierId,
            long? supplierBillId,
            DateTime? receiveDateFrom,
            DateTime? receiveDateTo);

        SupplierBillSaveResult SaveSupplierBill(
            long? supplierBillId,
            long companyId,
            long userId,
            int supplierId,
            DateTime billDate,
            string remarks,
            IEnumerable<long> materialReceiveIds);

        SupplierBillActionResult SubmitSupplierBill(long supplierBillId, long companyId, long userId);

        SupplierBillActionResult VerifySupplierBill(
            long supplierBillId,
            long companyId,
            long userId,
            string action,
            string reason);

        IEnumerable<SupplierBillJournalPreviewLine> GetSupplierBillJournalPreview(
            long supplierBillId,
            long companyId);
    }

    public class SupplierBillRepository : ISupplierBillRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public SupplierBillRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public string GetNextSupplierBillNo(long companyId)
        {
            return _dbContext.DbConnection.QuerySingle<string>(
                SupplierBillStoredProcedures.GetNextSupplierBillNo,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<SupplierBillListItem> GetSupplierBills(
            long companyId,
            string searchBillNo,
            int? supplierId,
            string status,
            DateTime? searchBillDate,
            int pageNumber,
            int pageSize)
        {
            return _dbContext.DbConnection.Query<SupplierBillListItem>(
                SupplierBillStoredProcedures.GetSupplierBills,
                new
                {
                    CompanyId = companyId,
                    SearchBillNo = string.IsNullOrWhiteSpace(searchBillNo) ? null : searchBillNo.Trim(),
                    SupplierId = supplierId,
                    Status = string.IsNullOrWhiteSpace(status) ? null : status.Trim(),
                    SearchBillDate = searchBillDate,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                },
                commandType: CommandType.StoredProcedure);
        }

        public SupplierBill GetSupplierBillById(long supplierBillId, long companyId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<SupplierBill>(
                SupplierBillStoredProcedures.GetSupplierBillById,
                new { SupplierBillId = supplierBillId, CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<SupplierBillDetailListItem> GetSupplierBillDetails(long supplierBillId)
        {
            return _dbContext.DbConnection.Query<SupplierBillDetailListItem>(
                SupplierBillStoredProcedures.GetSupplierBillDetails,
                new { SupplierBillId = supplierBillId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<BillableMaterialReceiveListItem> GetBillableMaterialReceives(
            long companyId,
            int supplierId,
            long? supplierBillId,
            DateTime? receiveDateFrom,
            DateTime? receiveDateTo)
        {
            return _dbContext.DbConnection.Query<BillableMaterialReceiveListItem>(
                SupplierBillStoredProcedures.GetBillableMaterialReceives,
                new
                {
                    CompanyId = companyId,
                    SupplierId = supplierId,
                    SupplierBillId = supplierBillId > 0 ? supplierBillId : null,
                    ReceiveDateFrom = receiveDateFrom?.Date,
                    ReceiveDateTo = receiveDateTo?.Date
                },
                commandType: CommandType.StoredProcedure);
        }

        public SupplierBillSaveResult SaveSupplierBill(
            long? supplierBillId,
            long companyId,
            long userId,
            int supplierId,
            DateTime billDate,
            string remarks,
            IEnumerable<long> materialReceiveIds)
        {
            var table = new DataTable();
            table.Columns.Add("MaterialReceiveId", typeof(long));
            foreach (var id in materialReceiveIds ?? Array.Empty<long>())
            {
                if (id > 0)
                {
                    table.Rows.Add(id);
                }
            }

            var parameters = new DynamicParameters();
            parameters.Add("@SupplierBillId", supplierBillId > 0 ? supplierBillId : null);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@UserId", userId);
            parameters.Add("@SupplierId", supplierId);
            parameters.Add("@BillDate", billDate.Date);
            parameters.Add("@Remarks", remarks);
            parameters.Add(
                "@MaterialReceiveIds",
                table.AsTableValuedParameter("accounting.SupplierBillMaterialReceiveIdList"));
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            parameters.Add("@SavedSupplierBillId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                SupplierBillStoredProcedures.SaveSupplierBill,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new SupplierBillSaveResult
            {
                Success = parameters.Get<bool>("@Success"),
                Message = parameters.Get<string>("@Message"),
                SavedSupplierBillId = parameters.Get<long>("@SavedSupplierBillId")
            };
        }

        public SupplierBillActionResult SubmitSupplierBill(long supplierBillId, long companyId, long userId)
        {
            return ExecuteAction(
                SupplierBillStoredProcedures.SubmitSupplierBill,
                supplierBillId,
                companyId,
                userId);
        }

        public SupplierBillActionResult VerifySupplierBill(
            long supplierBillId,
            long companyId,
            long userId,
            string action,
            string reason)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SupplierBillId", supplierBillId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@UserId", userId);
            parameters.Add("@Action", action);
            parameters.Add("@Reason", reason);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                SupplierBillStoredProcedures.VerifySupplierBill,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new SupplierBillActionResult
            {
                Success = parameters.Get<bool>("@Success"),
                Message = parameters.Get<string>("@Message")
            };
        }

        public IEnumerable<SupplierBillJournalPreviewLine> GetSupplierBillJournalPreview(
            long supplierBillId,
            long companyId)
        {
            return _dbContext.DbConnection.Query<SupplierBillJournalPreviewLine>(
                SupplierBillStoredProcedures.GetSupplierBillJournalPreview,
                new { SupplierBillId = supplierBillId, CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        private SupplierBillActionResult ExecuteAction(
            string procedure,
            long supplierBillId,
            long companyId,
            long userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SupplierBillId", supplierBillId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@UserId", userId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                procedure,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new SupplierBillActionResult
            {
                Success = parameters.Get<bool>("@Success"),
                Message = parameters.Get<string>("@Message")
            };
        }
    }
}