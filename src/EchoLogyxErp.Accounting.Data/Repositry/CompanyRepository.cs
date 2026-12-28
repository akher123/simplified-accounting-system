using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface ICompanyRepository
    {
        IEnumerable<Company> GetCompanies();

        Company GetCompanyById(long companyId);

        long CreateCompany(Company company);

        bool UpdateCompany(Company company);

        bool DeleteCompany(long companyId);
    }

    public class CompanyRepository : ICompanyRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public CompanyRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Company> GetCompanies()
        {
            return _dbContext.DbConnection.Query<Company>(
                CompanyStoredProcedures.GetCompanies,
                commandType: CommandType.StoredProcedure);
        }

        public Company GetCompanyById(long companyId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<Company>(
                CompanyStoredProcedures.GetCompanyById,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public long CreateCompany(Company company)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyCode", company.CompanyCode);
            parameters.Add("@CompanyName", company.CompanyName);
            parameters.Add("@Description", company.Description);
            parameters.Add("@Prefix", company.Prefix);
            parameters.Add("@Address", company.Address);
            parameters.Add("@CreatedBy", company.CreatedBy);
            parameters.Add("@CompanyId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CompanyStoredProcedures.CreateCompany,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@CompanyId");
        }

        public bool UpdateCompany(Company company)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", company.CompanyId);
            parameters.Add("@CompanyCode", company.CompanyCode);
            parameters.Add("@CompanyName", company.CompanyName);
            parameters.Add("@Description", company.Description);
            parameters.Add("@Prefix", company.Prefix);
            parameters.Add("@Address", company.Address);
            parameters.Add("@UpdatedBy", company.UpdatedBy);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CompanyStoredProcedures.UpdateCompany,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool DeleteCompany(long companyId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CompanyStoredProcedures.DeleteCompany,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }
    }
}