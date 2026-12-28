using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Repositry;
using EchoLogyxErp.Accounting.Shared.Models;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface ITrialBalanceReportService
    {
        IReadOnlyList<TrialBalanceReportRow> GetTrialBalanceReport(long companyId, long userId, DateTime fromDate, DateTime toDate);
    }

    public sealed class TrialBalanceReportService : ITrialBalanceReportService
    {
        private readonly ITrialBalanceReportRepository _repository;

        public TrialBalanceReportService(ITrialBalanceReportRepository repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<TrialBalanceReportRow> GetTrialBalanceReport(long companyId, long userId, DateTime fromDate, DateTime toDate)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(userId));
            }

            if (fromDate.Date > toDate.Date)
            {
                throw new ArgumentException("From date cannot be after to date.");
            }

            return new List<TrialBalanceReportRow>(_repository.GetTrialBalanceReport(companyId, userId, fromDate, toDate));
        }
    }
}