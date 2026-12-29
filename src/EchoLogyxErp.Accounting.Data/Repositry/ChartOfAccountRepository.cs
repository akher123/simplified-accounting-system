using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface IChartOfAccountRepository
    {
        IEnumerable<AccountCategoryListItem> GetCategories(long companyId);

        IEnumerable<AccountClassListItem> GetClasses(long companyId);

        IEnumerable<AccountMainListItem> GetMains(long companyId);

        IEnumerable<AccountMapListItem> GetMaps(long companyId);

        IEnumerable<AccountListItem> GetAccounts(long companyId);

        ChartOfAccountDataBundle LoadChartOfAccountData(long companyId);

        IEnumerable<AccountListItem> GetGlAccountsByAccountMain(long companyId, long accountMainId, string searchText);

        AccountMain GetAccountMainById(long accountMainId);

        AccountMap GetAccountMapById(long accountMapId);

        AccountMap GetAccountMapByMapCode(long companyId, string mapCode);

        Account GetAccountById(long accountId);

        bool AccountMainNameExists(long companyId, string mainName, long? excludeMainId);

        bool AccountMapNameExists(long companyId, string mapName, long? excludeMapId);

        bool AccountNameExists(long companyId, string accountName, long? excludeAccountId);

        long CreateAccountMain(long companyId, long accountClassId, string mainName);

        long CreateAccountMap(long companyId, long accountMainId, long? parentAccountMapId, string mapName);

        CreateAccountResult CreateAccount(long companyId, long accountMapId, string accountName);

        bool UpdateAccountMain(long accountMainId, long companyId, string mainName);

        bool UpdateAccountMap(long accountMapId, long companyId, string mapName);

        bool UpdateAccount(long accountId, long companyId, string accountName);

        bool AccountHasVoucherLines(long accountId);

        bool DeleteAccount(long accountId, long companyId);
    }

    public class ChartOfAccountRepository : IChartOfAccountRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public ChartOfAccountRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<AccountCategoryListItem> GetCategories(long companyId)
        {
            return _dbContext.DbConnection.Query<AccountCategoryListItem>(
                ChartOfAccountStoredProcedures.GetAccountCategories,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<AccountClassListItem> GetClasses(long companyId)
        {
            return _dbContext.DbConnection.Query<AccountClassListItem>(
                ChartOfAccountStoredProcedures.GetAccountClasses,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<AccountMainListItem> GetMains(long companyId)
        {
            return _dbContext.DbConnection.Query<AccountMainListItem>(
                ChartOfAccountStoredProcedures.GetAccountMains,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<AccountMapListItem> GetMaps(long companyId)
        {
            return _dbContext.DbConnection.Query<AccountMapListItem>(
                ChartOfAccountStoredProcedures.GetAccountMaps,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<AccountListItem> GetAccounts(long companyId)
        {
            return _dbContext.DbConnection.Query<AccountListItem>(
                ChartOfAccountStoredProcedures.GetAccounts,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public ChartOfAccountDataBundle LoadChartOfAccountData(long companyId)
        {
            const string batch = @"
EXEC " + ChartOfAccountStoredProcedures.GetAccountCategories + @" @CompanyId;
EXEC " + ChartOfAccountStoredProcedures.GetAccountClasses + @" @CompanyId;
EXEC " + ChartOfAccountStoredProcedures.GetAccountMains + @" @CompanyId;
EXEC " + ChartOfAccountStoredProcedures.GetAccountMaps + @" @CompanyId;
EXEC " + ChartOfAccountStoredProcedures.GetAccounts + @" @CompanyId;";

            using (var multi = _dbContext.DbConnection.QueryMultiple(
                batch,
                new { CompanyId = companyId },
                commandTimeout: _dbContext.DefaultCommandTimeout))
            {
                return new ChartOfAccountDataBundle
                {
                    Categories = multi.Read<AccountCategoryListItem>().AsList(),
                    Classes = multi.Read<AccountClassListItem>().AsList(),
                    Mains = multi.Read<AccountMainListItem>().AsList(),
                    Maps = multi.Read<AccountMapListItem>().AsList(),
                    Accounts = multi.Read<AccountListItem>().AsList()
                };
            }
        }

        public IEnumerable<AccountListItem> GetGlAccountsByAccountMain(long companyId, long accountMainId, string searchText)
        {
            return _dbContext.DbConnection.Query<AccountListItem>(
                ChartOfAccountStoredProcedures.GetGlAccountsByAccountMain,
                new
                {
                    CompanyId = companyId,
                    AccountMainId = accountMainId,
                    SearchText = string.IsNullOrWhiteSpace(searchText) ? null : searchText.Trim()
                },
                commandType: CommandType.StoredProcedure);
        }

        public AccountMain GetAccountMainById(long accountMainId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<AccountMain>(
                ChartOfAccountStoredProcedures.GetAccountMainById,
                new { AccountMainId = accountMainId },
                commandType: CommandType.StoredProcedure);
        }

        public AccountMap GetAccountMapById(long accountMapId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<AccountMap>(
                ChartOfAccountStoredProcedures.GetAccountMapById,
                new { AccountMapId = accountMapId },
                commandType: CommandType.StoredProcedure);
        }

        public AccountMap GetAccountMapByMapCode(long companyId, string mapCode)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<AccountMap>(
                ChartOfAccountStoredProcedures.GetAccountMapByMapCode,
                new { CompanyId = companyId, MapCode = mapCode },
                commandType: CommandType.StoredProcedure);
        }

        public Account GetAccountById(long accountId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<Account>(
                ChartOfAccountStoredProcedures.GetAccountById,
                new { AccountId = accountId },
                commandType: CommandType.StoredProcedure);
        }

        public bool AccountMainNameExists(long companyId, string mainName, long? excludeMainId)
        {
            return _dbContext.DbConnection.ExecuteScalar<bool>(
                ChartOfAccountStoredProcedures.AccountMainNameExists,
                new { CompanyId = companyId, MainName = mainName, ExcludeMainId = excludeMainId },
                commandType: CommandType.StoredProcedure);
        }

        public bool AccountMapNameExists(long companyId, string mapName, long? excludeMapId)
        {
            return _dbContext.DbConnection.ExecuteScalar<bool>(
                ChartOfAccountStoredProcedures.AccountMapNameExists,
                new { CompanyId = companyId, MapName = mapName, ExcludeMapId = excludeMapId },
                commandType: CommandType.StoredProcedure);
        }

        public bool AccountNameExists(long companyId, string accountName, long? excludeAccountId)
        {
            return _dbContext.DbConnection.ExecuteScalar<bool>(
                ChartOfAccountStoredProcedures.AccountNameExists,
                new { CompanyId = companyId, AccountName = accountName, ExcludeAccountId = excludeAccountId },
                commandType: CommandType.StoredProcedure);
        }

        public long CreateAccountMain(long companyId, long accountClassId, string mainName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@AccountClassId", accountClassId);
            parameters.Add("@MainName", mainName);
            parameters.Add("@AccountMainId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                ChartOfAccountStoredProcedures.CreateAccountMain,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@AccountMainId");
        }

        public long CreateAccountMap(long companyId, long accountMainId, long? parentAccountMapId, string mapName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@AccountMainId", accountMainId);
            parameters.Add(
                "@ParentAccountMapId",
                parentAccountMapId.HasValue ? (object)parentAccountMapId.Value : DBNull.Value,
                DbType.Int64);
            parameters.Add("@MapName", mapName);
            parameters.Add("@AccountMapId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                ChartOfAccountStoredProcedures.CreateAccountMap,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@AccountMapId");
        }

        public CreateAccountResult CreateAccount(long companyId, long accountMapId, string accountName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@AccountMapId", accountMapId);
            parameters.Add("@AccountName", accountName);
            parameters.Add("@AccountId", dbType: DbType.Int64, direction: ParameterDirection.Output);
            parameters.Add("@ErrorMessage", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                ChartOfAccountStoredProcedures.CreateAccount,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new CreateAccountResult
            {
                AccountId = parameters.Get<long>("@AccountId"),
                ErrorMessage = parameters.Get<string>("@ErrorMessage")
            };
        }

        public bool UpdateAccountMain(long accountMainId, long companyId, string mainName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AccountMainId", accountMainId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@MainName", mainName);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                ChartOfAccountStoredProcedures.UpdateAccountMain,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool UpdateAccountMap(long accountMapId, long companyId, string mapName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AccountMapId", accountMapId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@MapName", mapName);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                ChartOfAccountStoredProcedures.UpdateAccountMap,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool UpdateAccount(long accountId, long companyId, string accountName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AccountId", accountId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@AccountName", accountName);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                ChartOfAccountStoredProcedures.UpdateAccount,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool AccountHasVoucherLines(long accountId)
        {
            return _dbContext.DbConnection.ExecuteScalar<bool>(
                ChartOfAccountStoredProcedures.AccountHasVoucherLines,
                new { AccountId = accountId },
                commandType: CommandType.StoredProcedure);
        }

        public bool DeleteAccount(long accountId, long companyId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AccountId", accountId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                ChartOfAccountStoredProcedures.DeleteAccount,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }
    }
}