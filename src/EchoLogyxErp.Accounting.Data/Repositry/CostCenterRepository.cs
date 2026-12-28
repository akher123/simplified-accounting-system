using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface ICostCenterRepository
    {
        IEnumerable<CostCenterListItem> GetCostCenters(long companyId);

        CostCenter GetCostCenterById(long costCenterId);

        long CreateCostCenter(CostCenter costCenter);

        bool UpdateCostCenter(CostCenter costCenter);

        bool DeleteCostCenter(long costCenterId);
    }

    public class CostCenterRepository : ICostCenterRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public CostCenterRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<CostCenterListItem> GetCostCenters(long companyId)
        {
            return _dbContext.DbConnection.Query<CostCenterListItem>(
                CostCenterStoredProcedures.GetCostCenters,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public CostCenter GetCostCenterById(long costCenterId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<CostCenter>(
                CostCenterStoredProcedures.GetCostCenterById,
                new { CostCenterId = costCenterId },
                commandType: CommandType.StoredProcedure);
        }

        public long CreateCostCenter(CostCenter costCenter)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", costCenter.CompanyId);
            parameters.Add("@CostCenterGroupId", costCenter.CostCenterGroupId);
            parameters.Add("@CostCenterName", costCenter.CostCenterName);
            parameters.Add("@Remarks", costCenter.Remarks);
            parameters.Add("@CostCenterId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CostCenterStoredProcedures.CreateCostCenter,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@CostCenterId");
        }

        public bool UpdateCostCenter(CostCenter costCenter)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CostCenterId", costCenter.CostCenterId);
            parameters.Add("@CompanyId", costCenter.CompanyId);
            parameters.Add("@CostCenterGroupId", costCenter.CostCenterGroupId);
            parameters.Add("@CostCenterName", costCenter.CostCenterName);
            parameters.Add("@Remarks", costCenter.Remarks);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CostCenterStoredProcedures.UpdateCostCenter,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool DeleteCostCenter(long costCenterId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CostCenterId", costCenterId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CostCenterStoredProcedures.DeleteCostCenter,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }
    }
}