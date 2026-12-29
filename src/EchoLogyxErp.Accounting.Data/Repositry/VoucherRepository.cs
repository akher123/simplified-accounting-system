using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Shared.Models;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface IVoucherRepository
    {
        string GetNextPostNo(long companyId);

        bool VoucherNoExists(long companyId, long voucherTypeId, string voucherNo, long? excludeVoucherId);

        IEnumerable<VoucherListItem> GetVouchers(long companyId, string searchPostNo, string searchVoucherNo, DateTime? searchDate, string voucherStatus, int pageNumber, int pageSize);

        Voucher GetVoucherById(long voucherId);

        IEnumerable<VoucherLineListItem> GetVoucherLines(long voucherId);

        IEnumerable<VoucherTempLineListItem> GetVoucherTempLines(long companyId, long userId);

        void ClearVoucherTempLines(long companyId, long userId);

        void LoadVoucherTempFromVoucher(long voucherId, long companyId, long userId, long voucherTypeId);

        long SaveVoucherTempLine(VoucherTempLine line);

        bool DeleteVoucherTempLine(long voucherTempLineId, long companyId, long userId);

        VoucherSaveResult SaveVoucher(Voucher voucher, long userId);

        VoucherDeleteResult DeleteVoucher(long voucherId, long companyId);

        VoucherApprovalResult SetVoucherApproval(long voucherId, long companyId, long userId, bool approve, string rejectionReason);

        IEnumerable<PendingBillListItem> GetPendingBillVouchers(long companyId, long accountId, DateTime? fromDate, DateTime? toDate);
    }

    public sealed class VoucherSaveResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public long VoucherId { get; set; }
    }

    public sealed class VoucherDeleteResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }
    }

    public sealed class VoucherApprovalResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }
    }

    public class VoucherRepository : IVoucherRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public VoucherRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public string GetNextPostNo(long companyId)
        {
            return _dbContext.DbConnection.QuerySingle<string>(
                VoucherStoredProcedures.GetNextVoucherPostNo,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public bool VoucherNoExists(long companyId, long voucherTypeId, string voucherNo, long? excludeVoucherId)
        {
            return _dbContext.DbConnection.QuerySingle<bool>(
                VoucherStoredProcedures.VoucherNoExists,
                new { CompanyId = companyId, VoucherTypeId = voucherTypeId, VoucherNo = voucherNo, ExcludeVoucherId = excludeVoucherId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<VoucherListItem> GetVouchers(long companyId, string searchPostNo, string searchVoucherNo, DateTime? searchDate, string voucherStatus, int pageNumber, int pageSize)
        {
            return _dbContext.DbConnection.Query<VoucherListItem>(
                VoucherStoredProcedures.GetVouchers,
                new { CompanyId = companyId, SearchPostNo = searchPostNo, SearchVoucherNo = searchVoucherNo, SearchDate = searchDate, VoucherStatus = voucherStatus, PageNumber = pageNumber, PageSize = pageSize },
                commandType: CommandType.StoredProcedure);
        }

        public Voucher GetVoucherById(long voucherId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<Voucher>(
                VoucherStoredProcedures.GetVoucherById,
                new { VoucherId = voucherId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<VoucherLineListItem> GetVoucherLines(long voucherId)
        {
            return _dbContext.DbConnection.Query<VoucherLineListItem>(
                VoucherStoredProcedures.GetVoucherLines,
                new { VoucherId = voucherId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<VoucherTempLineListItem> GetVoucherTempLines(long companyId, long userId)
        {
            return _dbContext.DbConnection.Query<VoucherTempLineListItem>(
                VoucherStoredProcedures.GetVoucherTempLines,
                new { CompanyId = companyId, UserId = userId },
                commandType: CommandType.StoredProcedure);
        }

        public void ClearVoucherTempLines(long companyId, long userId)
        {
            _dbContext.DbConnection.Execute(
                VoucherStoredProcedures.ClearVoucherTempLines,
                new { CompanyId = companyId, UserId = userId },
                commandType: CommandType.StoredProcedure);
        }

        public void LoadVoucherTempFromVoucher(long voucherId, long companyId, long userId, long voucherTypeId)
        {
            _dbContext.DbConnection.Execute(
                VoucherStoredProcedures.LoadVoucherTempFromVoucher,
                new { VoucherId = voucherId, CompanyId = companyId, UserId = userId, VoucherTypeId = voucherTypeId },
                commandType: CommandType.StoredProcedure);
        }

        public long SaveVoucherTempLine(VoucherTempLine line)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@VoucherTempLineId", line.VoucherTempLineId > 0 ? (long?)line.VoucherTempLineId : null);
            parameters.Add("@CompanyId", line.CompanyId);
            parameters.Add("@UserId", line.UserId);
            parameters.Add("@VoucherTypeId", line.VoucherTypeId);
            parameters.Add("@AccountId", line.AccountId);
            parameters.Add("@CostCenterId", line.CostCenterId);
            parameters.Add("@CurrencyId", line.CurrencyId);
            parameters.Add("@DebitAmount", line.DebitAmount);
            parameters.Add("@CreditAmount", line.CreditAmount);
            parameters.Add("@Description", line.Description);
            parameters.Add("@ExchangeRate", line.ExchangeRate);
            parameters.Add("@BillNo", line.BillNo);
            parameters.Add("@BillReferenceNo", line.BillReferenceNo);
            parameters.Add("@BillDetailNo", line.BillDetailNo);
            parameters.Add("@BillKey", line.BillKey);
            parameters.Add("@NewTempLineId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherStoredProcedures.SaveVoucherTempLine,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@NewTempLineId");
        }

        public bool DeleteVoucherTempLine(long voucherTempLineId, long companyId, long userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@VoucherTempLineId", voucherTempLineId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@UserId", userId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherStoredProcedures.DeleteVoucherTempLine,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public VoucherSaveResult SaveVoucher(Voucher voucher, long userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@VoucherId", voucher.VoucherId > 0 ? (long?)voucher.VoucherId : null);
            parameters.Add("@CompanyId", voucher.CompanyId);
            parameters.Add("@UserId", userId);
            parameters.Add("@VoucherTypeId", voucher.VoucherTypeId);
            parameters.Add("@PaymentModeId", voucher.PaymentModeId);
            parameters.Add("@PostNo", voucher.PostNo);
            parameters.Add("@PostDate", voucher.PostDate.Date);
            parameters.Add("@VoucherNo", voucher.VoucherNo);
            parameters.Add("@Description", voucher.Description);
            parameters.Add("@ReferenceNo", voucher.ReferenceNo);
            parameters.Add("@DinNo", voucher.DinNo);
            parameters.Add("@ChequeNo", voucher.ChequeNo);
            parameters.Add("@ChequeDate", voucher.ChequeDate);
            parameters.Add("@PayType", voucher.PayType);
            parameters.Add("@AccountName", voucher.AccountName);
            parameters.Add("@VoucherStatus", voucher.VoucherStatus ?? "Submitted");
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            parameters.Add("@SavedVoucherId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherStoredProcedures.SaveVoucher,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new VoucherSaveResult
            {
                Success = parameters.Get<bool>("@Success"),
                Message = parameters.Get<string>("@Message"),
                VoucherId = parameters.Get<long>("@SavedVoucherId")
            };
        }

        public VoucherDeleteResult DeleteVoucher(long voucherId, long companyId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@VoucherId", voucherId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherStoredProcedures.DeleteVoucher,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new VoucherDeleteResult
            {
                Success = parameters.Get<bool>("@Success"),
                Message = parameters.Get<string>("@Message")
            };
        }

        public VoucherApprovalResult SetVoucherApproval(long voucherId, long companyId, long userId, bool approve, string rejectionReason)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@VoucherId", voucherId);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@UserId", userId);
            parameters.Add("@Approve", approve);
            parameters.Add("@RejectionReason", rejectionReason);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherStoredProcedures.SetVoucherApproval,
                parameters,
                commandType: CommandType.StoredProcedure);

            return new VoucherApprovalResult
            {
                Success = parameters.Get<bool>("@Success"),
                Message = parameters.Get<string>("@Message")
            };
        }

        public IEnumerable<PendingBillListItem> GetPendingBillVouchers(long companyId, long accountId, DateTime? fromDate, DateTime? toDate)
        {
            return _dbContext.DbConnection.Query<PendingBillListItem>(
                VoucherStoredProcedures.GetPendingBillVouchers,
                new { CompanyId = companyId, AccountId = accountId, FromDate = fromDate, ToDate = toDate },
                commandType: CommandType.StoredProcedure);
        }
    }
}