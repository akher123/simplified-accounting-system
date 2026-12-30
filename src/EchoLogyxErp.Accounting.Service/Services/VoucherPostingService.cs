using System;
using System.Collections.Generic;
using System.Linq;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;
using EchoLogyxErp.Accounting.Shared.Models;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IVoucherPostingService
    {
        string GetNextPostNo(long companyId);

        IEnumerable<VoucherListItem> SearchVouchers(long companyId, string searchPostNo, string searchVoucherNo, DateTime? searchDate, string voucherStatus, int pageNumber, int pageSize);

        void ApproveVoucher(long voucherId, long companyId, long userId);

        void RejectVoucher(long voucherId, long companyId, long userId, string rejectionReason);

        Voucher GetVoucher(long voucherId);

        IEnumerable<VoucherLineListItem> GetVoucherLines(long voucherId);

        IEnumerable<VoucherTempLineListItem> GetTempLines(long companyId, long userId);

        VoucherTempBalance GetTempBalance(long companyId, long userId);

        VoucherTempBalance ComputeTempBalance(IReadOnlyList<VoucherTempLineListItem> lines);

        void ClearTempLines(long companyId, long userId);

        void BeginEditVoucher(long voucherId, long companyId, long userId);

        long SaveTempLine(VoucherTempLine line, string voucherTypeCode);

        bool DeleteTempLine(long voucherTempLineId, long companyId, long userId);

        long SaveVoucher(Voucher voucher, long userId);

        bool DeleteVoucher(long voucherId, long companyId);

        IEnumerable<PendingBillListItem> GetPendingBills(long companyId, long accountId, DateTime? fromDate, DateTime? toDate);

        bool IsChequeVoucherType(string typeCode);

        bool IsBillVoucherType(string typeCode);
    }

    public class VoucherPostingService : IVoucherPostingService
    {
        public const string BillVoucherTypeCode = "BV";
        private static readonly string[] ChequeTypeCodes = { "BP", "BR", "CV" };
        private static readonly string[] PayableAccountPrefixes = { "03", "05" };

        private readonly IVoucherRepository _voucherRepository;
        private readonly IChartOfAccountRepository _chartOfAccountRepository;
        private readonly ICurrencyRepository _currencyRepository;

        public VoucherPostingService(
            IVoucherRepository voucherRepository,
            IChartOfAccountRepository chartOfAccountRepository,
            ICurrencyRepository currencyRepository)
        {
            _voucherRepository = voucherRepository;
            _chartOfAccountRepository = chartOfAccountRepository;
            _currencyRepository = currencyRepository;
        }

        public string GetNextPostNo(long companyId)
        {
            ValidateCompanyId(companyId);
            return _voucherRepository.GetNextPostNo(companyId);
        }

        public IEnumerable<VoucherListItem> SearchVouchers(long companyId, string searchPostNo, string searchVoucherNo, DateTime? searchDate, string voucherStatus, int pageNumber, int pageSize)
        {
            ValidateCompanyId(companyId);
            return _voucherRepository.GetVouchers(companyId, searchPostNo, searchVoucherNo, searchDate, voucherStatus, pageNumber, pageSize);
        }

        public void ApproveVoucher(long voucherId, long companyId, long userId)
        {
            if (voucherId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherId));
            }

            ValidateCompanyId(companyId);
            ValidateUserId(userId);

            var result = _voucherRepository.SetVoucherApproval(voucherId, companyId, userId, approve: true, rejectionReason: null);
            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Voucher could not be approved.");
            }
        }

        public void RejectVoucher(long voucherId, long companyId, long userId, string rejectionReason)
        {
            if (voucherId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherId));
            }

            ValidateCompanyId(companyId);
            ValidateUserId(userId);

            if (string.IsNullOrWhiteSpace(rejectionReason))
            {
                throw new ArgumentException("Rejection reason is required.");
            }

            var result = _voucherRepository.SetVoucherApproval(voucherId, companyId, userId, approve: false, rejectionReason: rejectionReason.Trim());
            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Voucher could not be rejected.");
            }
        }

        public Voucher GetVoucher(long voucherId)
        {
            if (voucherId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherId));
            }

            return _voucherRepository.GetVoucherById(voucherId);
        }

        public IEnumerable<VoucherLineListItem> GetVoucherLines(long voucherId)
        {
            if (voucherId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherId));
            }

            return _voucherRepository.GetVoucherLines(voucherId);
        }

        public IEnumerable<VoucherTempLineListItem> GetTempLines(long companyId, long userId)
        {
            ValidateCompanyId(companyId);
            ValidateUserId(userId);
            return _voucherRepository.GetVoucherTempLines(companyId, userId);
        }

        public VoucherTempBalance GetTempBalance(long companyId, long userId)
        {
            return ComputeTempBalance(GetTempLines(companyId, userId).ToList());
        }

        public VoucherTempBalance ComputeTempBalance(IReadOnlyList<VoucherTempLineListItem> lines)
        {
            if (lines == null)
            {
                throw new ArgumentNullException(nameof(lines));
            }

            var debitTotal = Math.Round(lines.Sum(x => x.DebitAmount), 2);
            var creditTotal = Math.Round(lines.Sum(x => x.CreditAmount), 2);
            var diff = Math.Round(debitTotal - creditTotal, 2);

            var balance = new VoucherTempBalance
            {
                DebitTotal = debitTotal,
                CreditTotal = creditTotal,
                IsBalanced = diff == 0 && debitTotal > 0
            };

            if (diff > 0)
            {
                balance.SuggestedCredit = diff;
            }
            else if (diff < 0)
            {
                balance.SuggestedDebit = 0 - diff;
            }

            return balance;
        }

        public void ClearTempLines(long companyId, long userId)
        {
            ValidateCompanyId(companyId);
            ValidateUserId(userId);
            _voucherRepository.ClearVoucherTempLines(companyId, userId);
        }

        public void BeginEditVoucher(long voucherId, long companyId, long userId)
        {
            var voucher = GetVoucher(voucherId);
            if (voucher == null || voucher.CompanyId != companyId)
            {
                throw new ArgumentException("Voucher not found for this company.");
            }

            _voucherRepository.LoadVoucherTempFromVoucher(voucherId, companyId, userId, voucher.VoucherTypeId);
        }

        public long SaveTempLine(VoucherTempLine line, string voucherTypeCode)
        {
            ValidateTempLine(line);
            ValidateAmounts(line.DebitAmount, line.CreditAmount);
            ValidateBillRules(line, voucherTypeCode);

            return _voucherRepository.SaveVoucherTempLine(line);
        }

        public bool DeleteTempLine(long voucherTempLineId, long companyId, long userId)
        {
            return _voucherRepository.DeleteVoucherTempLine(voucherTempLineId, companyId, userId);
        }

        public long SaveVoucher(Voucher voucher, long userId)
        {
            ValidateUserId(userId);
            ValidateCompanyId(voucher.CompanyId);

            if (string.IsNullOrWhiteSpace(voucher.PostNo))
            {
                throw new ArgumentException("Post number is required.");
            }

            if (string.IsNullOrWhiteSpace(voucher.VoucherNo))
            {
                throw new ArgumentException("Voucher number is required.");
            }

            if (voucher.VoucherTypeId <= 0)
            {
                throw new ArgumentException("Voucher type is required.");
            }

            var balance = GetTempBalance(voucher.CompanyId, userId);
            if (!balance.IsBalanced)
            {
                throw new ArgumentException("Debit and credit must be equal before saving the voucher.");
            }

            if (_voucherRepository.VoucherNoExists(voucher.CompanyId, voucher.VoucherTypeId, voucher.VoucherNo, voucher.VoucherId > 0 ? voucher.VoucherId : (long?)null))
            {
                throw new ArgumentException("Voucher number already exists for this voucher type.");
            }

            var result = _voucherRepository.SaveVoucher(voucher, userId);
            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Voucher could not be saved.");
            }

            return result.VoucherId;
        }

        public bool DeleteVoucher(long voucherId, long companyId)
        {
            var result = _voucherRepository.DeleteVoucher(voucherId, companyId);
            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Voucher could not be deleted.");
            }

            return true;
        }

        public IEnumerable<PendingBillListItem> GetPendingBills(long companyId, long accountId, DateTime? fromDate, DateTime? toDate)
        {
            ValidateCompanyId(companyId);
            if (accountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(accountId));
            }

            return _voucherRepository.GetPendingBillVouchers(companyId, accountId, fromDate, toDate);
        }

        public bool IsChequeVoucherType(string typeCode)
        {
            return !string.IsNullOrWhiteSpace(typeCode)
                && ChequeTypeCodes.Contains(typeCode.Trim().ToUpperInvariant());
        }

        public bool IsBillVoucherType(string typeCode)
        {
            return string.Equals(typeCode?.Trim(), BillVoucherTypeCode, StringComparison.OrdinalIgnoreCase);
        }

        private void ValidateBillRules(VoucherTempLine line, string voucherTypeCode)
        {
            if (!IsBillVoucherType(voucherTypeCode) || line.CreditAmount <= 0)
            {
                return;
            }

            if (!IsPayableAccount(line.AccountId))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(line.BillNo))
            {
                throw new ArgumentException("Bill number is required for this payable account on a bill voucher.");
            }
        }

        private bool IsPayableAccount(long accountId)
        {
            var account = _chartOfAccountRepository.GetAccountById(accountId);
            if (account == null)
            {
                return false;
            }

            var legacy = account.LegacyCode?.Trim();
            if (!string.IsNullOrEmpty(legacy))
            {
                return PayableAccountPrefixes.Any(p => legacy.StartsWith(p, StringComparison.OrdinalIgnoreCase));
            }

            var code = account.AccountCode?.Trim();
            return !string.IsNullOrEmpty(code)
                && PayableAccountPrefixes.Any(p => code.StartsWith(p, StringComparison.OrdinalIgnoreCase));
        }

        private void ValidateTempLine(VoucherTempLine line)
        {
            if (line.CompanyId <= 0)
            {
                throw new ArgumentException("Company is required.");
            }

            if (line.UserId <= 0)
            {
                throw new ArgumentException("User is required.");
            }

            if (line.VoucherTypeId <= 0)
            {
                throw new ArgumentException("Voucher type is required.");
            }

            if (line.AccountId <= 0)
            {
                throw new ArgumentException("Account is required.");
            }

            if (line.CostCenterId <= 0)
            {
                throw new ArgumentException("Cost center is required.");
            }

            if (!line.CurrencyId.HasValue || line.CurrencyId.Value <= 0)
            {
                throw new ArgumentException("Currency is required. Add BDT in Currencies (Master setup).");
            }

            var currency = _currencyRepository.GetCurrencyById(line.CurrencyId.Value);
            if (currency == null || currency.CompanyId != line.CompanyId)
            {
                throw new ArgumentException("Invalid currency for this company.");
            }
        }

        private static void ValidateAmounts(decimal debit, decimal credit)
        {
            if (debit < 0 || credit < 0)
            {
                throw new ArgumentException("Amounts cannot be negative.");
            }

            if (debit > 0 && credit > 0)
            {
                throw new ArgumentException("Enter either a debit or a credit amount, not both.");
            }

            if (debit == 0 && credit == 0)
            {
                throw new ArgumentException("Enter a debit or credit amount.");
            }
        }

        private static void ValidateCompanyId(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }
        }

        private static void ValidateUserId(long userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(userId));
            }
        }
    }
}