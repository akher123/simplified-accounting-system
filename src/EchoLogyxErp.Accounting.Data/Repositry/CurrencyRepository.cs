using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface ICurrencyRepository
    {
        IEnumerable<Currency> GetCurrencies(long companyId);

        Currency GetCurrencyById(long currencyId);

        long CreateCurrency(Currency currency);

        bool UpdateCurrency(Currency currency);

        bool DeleteCurrency(long currencyId);
    }

    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public CurrencyRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Currency> GetCurrencies(long companyId)
        {
            return _dbContext.DbConnection.Query<Currency>(
                CurrencyStoredProcedures.GetCurrencies,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public Currency GetCurrencyById(long currencyId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<Currency>(
                CurrencyStoredProcedures.GetCurrencyById,
                new { CurrencyId = currencyId },
                commandType: CommandType.StoredProcedure);
        }

        public long CreateCurrency(Currency currency)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", currency.CompanyId);
            parameters.Add("@CurrencyCode", currency.CurrencyCode);
            parameters.Add("@CurrencyName", currency.CurrencyName);
            parameters.Add("@ExchangeRate", currency.ExchangeRate);
            parameters.Add("@Remarks", currency.Remarks);
            parameters.Add("@CurrencyId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CurrencyStoredProcedures.CreateCurrency,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@CurrencyId");
        }

        public bool UpdateCurrency(Currency currency)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CurrencyId", currency.CurrencyId);
            parameters.Add("@CompanyId", currency.CompanyId);
            parameters.Add("@CurrencyCode", currency.CurrencyCode);
            parameters.Add("@CurrencyName", currency.CurrencyName);
            parameters.Add("@ExchangeRate", currency.ExchangeRate);
            parameters.Add("@Remarks", currency.Remarks);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CurrencyStoredProcedures.UpdateCurrency,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool DeleteCurrency(long currencyId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CurrencyId", currencyId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                CurrencyStoredProcedures.DeleteCurrency,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }
    }
}