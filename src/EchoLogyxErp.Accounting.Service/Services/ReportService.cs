using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Repositry;
using EchoLogyxErp.Accounting.Shared.Models;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IReportService
    {
        IReadOnlyList<VoucherReportRow> GetVoucherReport(long companyId, long voucherId);

        IReadOnlyList<LedgerReportRow> GetGeneralLedgerReport(long companyId, long userId, long accountId, DateTime fromDate, DateTime toDate);

        IReadOnlyList<SupplierLedgerReportRow> GetSupplierLedgerReport(long companyId, long userId, long accountId, DateTime fromDate, DateTime toDate);

        IReadOnlyList<PaymentRegisterReportRow> GetPaymentRegisterReport(
            long companyId,
            long userId,
            DateTime? fromDate,
            DateTime? toDate,
            string voucherStatus = "Approved",
            string voucherTypeCodes = "CP,BP,LCP");

        IReadOnlyList<ApAgingReportRow> GetApAgingReport(
            long companyId,
            long userId,
            DateTime asOfDate,
            int? supplierId = null);
    }

    public sealed class ReportService : IReportService
    {
        private readonly IReportRepository _repository;

        public ReportService(IReportRepository repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<VoucherReportRow> GetVoucherReport(long companyId, long voucherId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            if (voucherId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherId));
            }

            return new List<VoucherReportRow>(_repository.GetVoucherReport(companyId, voucherId));
        }

        public IReadOnlyList<LedgerReportRow> GetGeneralLedgerReport(long companyId, long userId, long accountId, DateTime fromDate, DateTime toDate)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(userId));
            }

            if (accountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(accountId));
            }

            if (fromDate.Date > toDate.Date)
            {
                throw new ArgumentException("From date cannot be after to date.");
            }

            return new List<LedgerReportRow>(_repository.GetGeneralLedgerReport(companyId, userId, accountId, fromDate, toDate));
        }

        public IReadOnlyList<SupplierLedgerReportRow> GetSupplierLedgerReport(long companyId, long userId, long accountId, DateTime fromDate, DateTime toDate)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(userId));
            }

            if (accountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(accountId));
            }

            if (fromDate.Date > toDate.Date)
            {
                throw new ArgumentException("From date cannot be after to date.");
            }

            return new List<SupplierLedgerReportRow>(_repository.GetSupplierLedgerReport(companyId, userId, accountId, fromDate, toDate));
        }

        public IReadOnlyList<PaymentRegisterReportRow> GetPaymentRegisterReport(
            long companyId,
            long userId,
            DateTime? fromDate,
            DateTime? toDate,
            string voucherStatus = "Approved",
            string voucherTypeCodes = "CP,BP,LCP")
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(userId));
            }

            if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
            {
                throw new ArgumentException("From date cannot be after to date.");
            }

            return new List<PaymentRegisterReportRow>(_repository.GetPaymentRegisterReport(
                companyId,
                userId,
                fromDate,
                toDate,
                voucherStatus,
                voucherTypeCodes));
        }

        public IReadOnlyList<ApAgingReportRow> GetApAgingReport(
            long companyId,
            long userId,
            DateTime asOfDate,
            int? supplierId = null)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(userId));
            }

            var movements = _repository.GetApAgingGlMovements(companyId, userId, asOfDate, supplierId);
            return ApAgingOpenItemAllocator.BuildReportRows(movements);
        }
    }
}