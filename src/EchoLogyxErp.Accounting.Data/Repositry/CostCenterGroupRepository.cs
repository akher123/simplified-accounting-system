using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface ICostCenterGroupRepository
    {
        IEnumerable<CostCenterGroup> GetCostCenterGroups(long companyId);

        CostCenterGroup GetCostCenterGroupById(long costCenterGroupId);

        long CreateCostCenterGroup(CostCenterGroup group);

        bool UpdateCostCenterGroup(CostCenterGroup group);

        bool DeleteCostCenterGroup(long costCenterGroupId);
    }

    public class CostCenterGroupRepository : ICostCenterGroupRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public CostCenterGroupRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<CostCenterGroup> GetCostCenterGroups(long companyId)
        {
            return _dbContext.DbConnection.Query<CostCenterGroup>(
                CostCenterGroupStoredProcedures.GetCostCenterGroups,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public CostCenterGroup GetCostCenterGroupById(long costCenterGroupId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<CostCenterGroup>(
                CostCenterGroupStoredProcedures.GetCostCenterGroupById,
                new { CostCenterGroupId = costCenterGroupId },
                commandType: CommandType.StoredProcedure);
        }

        public long CreateCostCenterGroup(CostCenterGroup group)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", group.CompanyId);
            parameters.Add("@GroupName", group.GroupName);
            parameters.Add("@Remarks", group.Remarks);
            parameters.Add("@CostCenterGroupId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CostCenterGroupStoredProcedures.CreateCostCenterGroup,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@CostCenterGroupId");
        }

        public bool UpdateCostCenterGroup(CostCenterGroup group)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CostCenterGroupId", group.CostCenterGroupId);
            parameters.Add("@CompanyId", group.CompanyId);
            parameters.Add("@GroupName", group.GroupName);
            parameters.Add("@Remarks", group.Remarks);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CostCenterGroupStoredProcedures.UpdateCostCenterGroup,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool DeleteCostCenterGroup(long costCenterGroupId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CostCenterGroupId", costCenterGroupId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CostCenterGroupStoredProcedures.DeleteCostCenterGroup,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }
    }
}