using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface IMaterialReceiveRepository
    {
        string GetNextMRRNo(long companyId);

        IEnumerable<MaterialReceiveListItem> GetMaterialReceives(
            long companyId,
            string searchMrrNo,
            string searchReceiveNo,
            DateTime? searchReceiveDate,
            string searchPoNo,
            int? supplierId,
            int pageNumber,
            int pageSize);

        MaterialReceive GetMaterialReceiveById(long materialReceiveId, long companyId);

        IEnumerable<MaterialReceiveDetailListItem> GetMaterialReceiveDetails(long materialReceiveId);

        IEnumerable<MaterialReceiveTempDetailListItem> GetMaterialReceiveTempDetails(long companyId, long userId);

        void ClearMaterialReceiveTempDetails(long companyId, long userId);

        void LoadMaterialReceiveTempFromMaterialReceive(long materialReceiveId, long companyId, long userId);

        MaterialReceiveTempSaveResult SaveMaterialReceiveTempDetail(MaterialReceiveTempDetail line);

        bool DeleteMaterialReceiveTempDetail(long materialReceiveTempDetailId, long companyId, long userId);

        MaterialReceiveSaveResult SaveMaterialReceive(MaterialReceive materialReceive, long userId);

        MaterialReceiveDeleteResult DeleteMaterialReceive(long materialReceiveId, long companyId);

        IEnumerable<ItemListItem> GetItems();
    }

    public class MaterialReceiveRepository : IMaterialReceiveRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public MaterialReceiveRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public string GetNextMRRNo(long companyId)
        {
            return _dbContext.DbConnection.QuerySingle<string>(
                MaterialReceiveStoredProcedures.GetNextMRRNo,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<MaterialReceiveListItem> GetMaterialReceives(
            long companyId,
            string searchMrrNo,
            string searchReceiveNo,
            DateTime? searchReceiveDate,
            string searchPoNo,
            int? supplierId,
            int pageNumber,
            int pageSize)
        {
            return _dbContext.DbConnection.Query<MaterialReceiveListItem>(
                MaterialReceiveStoredProcedures.GetMaterialReceives,
                new
                {
                    CompanyId = companyId,
                    SearchMRRNo = string.IsNullOrWhiteSpace(searchMrrNo) ? null : searchMrrNo.Trim(),
                    SearchReceiveNo = string.IsNullOrWhiteSpace(searchReceiveNo) ? null : searchReceiveNo.Trim(),
                    SearchReceiveDate = searchReceiveDate,
                    SearchPoNo = string.IsNullOrWhiteSpace(searchPoNo) ? null : searchPoNo.Trim(),
                    SupplierId = supplierId,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                },
                commandType: CommandType.StoredProcedure);
        }

        public MaterialReceive GetMaterialReceiveById(long materialReceiveId, long companyId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<MaterialReceive>(
                MaterialReceiveStoredProcedures.GetMaterialReceiveById,
                new { MaterialReceiveId = materialReceiveId, CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<MaterialReceiveDetailListItem> GetMaterialReceiveDetails(long materialReceiveId)
        {
            return _dbContext.DbConnection.Query<MaterialReceiveDetailListItem>(
                MaterialReceiveStoredProcedures.GetMaterialReceiveDetails,
                new { MaterialReceiveId = materialReceiveId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<MaterialReceiveTempDetailListItem> GetMaterialReceiveTempDetails(long companyId, long userId)
        {
            return _dbContext.DbConnection.Query<MaterialReceiveTempDetailListItem>(
                MaterialReceiveStoredProcedures.GetMaterialReceiveTempDetails,
                new { CompanyId = companyId, UserId = userId },
                commandType: CommandType.StoredProcedure);
        }

        public void ClearMaterialReceiveTempDetails(long companyId, long userId)
        {
            _dbContext.DbConnection.Execute(
                MaterialReceiveStoredProcedures.ClearMaterialReceiveTempDetails,
                new { CompanyId = companyId, UserId = userId },
                commandType: CommandType.StoredProcedure);
        }

        public void LoadMaterialReceiveTempFromMaterialReceive(long materialReceiveId, long companyId, long userId)
        {
            _dbContext.DbConnection.Execute(
                MaterialReceiveStoredProcedures.LoadMaterialReceiveTempFromMaterialReceive,
                new { MaterialReceiveId = materialReceiveId, CompanyId = companyId, UserId = userId },
                commandType: CommandType.StoredProcedure);
        }

        public MaterialReceiveTempSaveResult SaveMaterialReceiveTempDetail(MaterialReceiveTempDetail line)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MaterialReceiveTempDetailId", line.MaterialReceiveTempDetailId > 0 ? (long?)line.MaterialReceiveTempDetailId : null);
            parameters.Add("@CompanyId", line.CompanyId);
            parameters.Add("@UserId", line.UserId);
            parameters.Add("@ItemId", line.ItemId);
            parameters.Add("@Quantity", line.Quantity);
            parameters.Add("@Rate", line.Rate);
            parameters.Add("@NewTempDetailId", dbType: DbType.Int64, direction: ParameterDirection.Output);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                MaterialReceiveStoredProcedures.SaveMaterialReceiveTempDetail,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new MaterialReceiveTempSaveResult
            {
                Success = parameters.Get<bool>("@Success"),
                Message = parameters.Get<string>("@Message"),
                NewTempDetailId = parameters.Get<long>("@NewTempDetailId")
            };
        }

        public bool DeleteMaterialReceiveTempDetail(long materialReceiveTempDetailId, long companyId, long userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MaterialReceiveTempDetailId", materialReceiveTempDetailId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@UserId", userId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                MaterialReceiveStoredProcedures.DeleteMaterialReceiveTempDetail,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public MaterialReceiveSaveResult SaveMaterialReceive(MaterialReceive materialReceive, long userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MaterialReceiveId", materialReceive.MaterialReceiveId > 0 ? (long?)materialReceive.MaterialReceiveId : null);
            parameters.Add("@CompanyId", materialReceive.CompanyId);
            parameters.Add("@UserId", userId);
            parameters.Add("@PoNo", materialReceive.PoNo);
            parameters.Add("@SupplierId", materialReceive.SupplierId);
            parameters.Add("@ReceiveNo", materialReceive.ReceiveNo);
            parameters.Add("@ReceiveDate", materialReceive.ReceiveDate.Date);
            parameters.Add("@BillNo", materialReceive.BillNo);
            parameters.Add("@BillDate", materialReceive.BillDate);
            parameters.Add("@AccountId", materialReceive.AccountId);
            parameters.Add("@Remarks", materialReceive.Remarks);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            parameters.Add("@SavedMaterialReceiveId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                MaterialReceiveStoredProcedures.SaveMaterialReceive,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new MaterialReceiveSaveResult
            {
                Success = parameters.Get<bool>("@Success"),
                Message = parameters.Get<string>("@Message"),
                SavedMaterialReceiveId = parameters.Get<long>("@SavedMaterialReceiveId")
            };
        }

        public MaterialReceiveDeleteResult DeleteMaterialReceive(long materialReceiveId, long companyId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MaterialReceiveId", materialReceiveId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                MaterialReceiveStoredProcedures.DeleteMaterialReceive,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new MaterialReceiveDeleteResult
            {
                Success = parameters.Get<bool>("@Success"),
                Message = parameters.Get<string>("@Message")
            };
        }

        public IEnumerable<ItemListItem> GetItems()
        {
            return _dbContext.DbConnection.Query<ItemListItem>(
                ItemStoredProcedures.GetItems,
                commandType: CommandType.StoredProcedure);
        }
    }
}