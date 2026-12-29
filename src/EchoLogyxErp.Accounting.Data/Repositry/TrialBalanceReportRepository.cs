using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Shared.Models;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface ITrialBalanceReportRepository
    {
        IEnumerable<TrialBalanceReportRow> GetTrialBalanceReport(long companyId, long userId, DateTime fromDate, DateTime toDate);
    }

    public sealed class TrialBalanceReportRepository : ITrialBalanceReportRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public TrialBalanceReportRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<TrialBalanceReportRow> GetTrialBalanceReport(long companyId, long userId, DateTime fromDate, DateTime toDate)
        {
            return _dbContext.DbConnection.Query<TrialBalanceReportRow>(
                ReportStoredProcedures.GetTrialBalanceReport,
                new
                {
                    CompanyId = companyId,
                    UserId = userId,
                    FromDate = fromDate.Date,
                    ToDate = toDate.Date
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: _dbContext.ReportCommandTimeout);
        }
    }
}