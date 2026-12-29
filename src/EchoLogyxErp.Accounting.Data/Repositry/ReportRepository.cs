using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Shared.Models;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface IReportRepository
    {
        IEnumerable<VoucherReportRow> GetVoucherReport(long companyId, long voucherId);

        IEnumerable<LedgerReportRow> GetGeneralLedgerReport(long companyId, long userId, long accountId, DateTime fromDate, DateTime toDate);

        IEnumerable<SupplierLedgerReportRow> GetSupplierLedgerReport(long companyId, long userId, long accountId, DateTime fromDate, DateTime toDate);

        IEnumerable<PaymentRegisterReportRow> GetPaymentRegisterReport(
            long companyId,
            long userId,
            DateTime? fromDate,
            DateTime? toDate,
            string voucherStatus,
            string voucherTypeCodes);

        IEnumerable<ApAgingMovementRow> GetApAgingGlMovements(
            long companyId,
            long userId,
            DateTime asOfDate,
            int? supplierId);
    }

    public sealed class ReportRepository : IReportRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public ReportRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<VoucherReportRow> GetVoucherReport(long companyId, long voucherId)
        {
            return _dbContext.DbConnection.Query<VoucherReportRow>(
                ReportStoredProcedures.GetVoucherReport,
                new { CompanyId = companyId, VoucherId = voucherId },
                commandType: CommandType.StoredProcedure,
                commandTimeout: _dbContext.ReportCommandTimeout);
        }

        public IEnumerable<LedgerReportRow> GetGeneralLedgerReport(long companyId, long userId, long accountId, DateTime fromDate, DateTime toDate)
        {
            return _dbContext.DbConnection.Query<LedgerReportRow>(
                ReportStoredProcedures.GetGeneralLedgerReport,
                new
                {
                    CompanyId = companyId,
                    UserId = userId,
                    AccountId = accountId,
                    FromDate = fromDate.Date,
                    ToDate = toDate.Date
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: _dbContext.ReportCommandTimeout);
        }

        public IEnumerable<SupplierLedgerReportRow> GetSupplierLedgerReport(long companyId, long userId, long accountId, DateTime fromDate, DateTime toDate)
        {
            return _dbContext.DbConnection.Query<SupplierLedgerReportRow>(
                ReportStoredProcedures.GetSupplierLedgerReport,
                new
                {
                    CompanyId = companyId,
                    UserId = userId,
                    AccountId = accountId,
                    FromDate = fromDate.Date,
                    ToDate = toDate.Date
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: _dbContext.ReportCommandTimeout);
        }

        public IEnumerable<PaymentRegisterReportRow> GetPaymentRegisterReport(
            long companyId,
            long userId,
            DateTime? fromDate,
            DateTime? toDate,
            string voucherStatus,
            string voucherTypeCodes)
        {
            return _dbContext.DbConnection.Query<PaymentRegisterReportRow>(
                ReportStoredProcedures.GetPaymentRegisterReport,
                new
                {
                    CompanyId = companyId,
                    UserId = userId,
                    FromDate = fromDate?.Date,
                    ToDate = toDate?.Date,
                    VoucherStatus = voucherStatus,
                    VoucherTypeCodes = voucherTypeCodes
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: _dbContext.ReportCommandTimeout);
        }

        public IEnumerable<ApAgingMovementRow> GetApAgingGlMovements(
            long companyId,
            long userId,
            DateTime asOfDate,
            int? supplierId)
        {
            return _dbContext.DbConnection.Query<ApAgingMovementRow>(
                ReportStoredProcedures.GetApAgingGlMovements,
                new
                {
                    CompanyId = companyId,
                    UserId = userId,
                    AsOfDate = asOfDate.Date,
                    SupplierId = supplierId
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: _dbContext.ReportCommandTimeout);
        }
    }
}