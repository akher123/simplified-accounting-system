using System;
using System.Collections.Generic;
using System.Linq;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;
using EchoLogyxErp.Accounting.Shared.Helper;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface ISupplierBillService
    {
        string GetNextSupplierBillNo(long companyId);

        IEnumerable<SupplierBillListItem> SearchSupplierBills(
            long companyId,
            string searchBillNo,
            int? supplierId,
            string status,
            DateTime? searchBillDate,
            int pageNumber,
            int pageSize);

        SupplierBill GetSupplierBill(long supplierBillId, long companyId);

        IEnumerable<SupplierBillDetailListItem> GetSupplierBillDetails(long supplierBillId);

        IEnumerable<BillableMaterialReceiveListItem> GetBillableMaterialReceives(
            long companyId,
            int supplierId,
            long? supplierBillId,
            DateTime? receiveDateFrom = null,
            DateTime? receiveDateTo = null);

        long SaveDraft(
            long? supplierBillId,
            long companyId,
            long userId,
            int supplierId,
            DateTime billDate,
            string remarks,
            IEnumerable<long> materialReceiveIds);

        void Submit(long supplierBillId, long companyId, long userId);

        string Accept(long supplierBillId, long companyId, long userId);

        void Reject(long supplierBillId, long companyId, long userId, string reason);

        void ReturnForCorrection(long supplierBillId, long companyId, long userId, string reason);

        IEnumerable<SupplierBillJournalPreviewLine> GetJournalPreview(long supplierBillId, long companyId);
    }

    public class SupplierBillService : ISupplierBillService
    {
        private readonly ISupplierBillRepository _supplierBillRepository;

        public SupplierBillService(ISupplierBillRepository supplierBillRepository)
        {
            _supplierBillRepository = supplierBillRepository;
        }

        public string GetNextSupplierBillNo(long companyId)
        {
            ValidateCompanyId(companyId);
            return _supplierBillRepository.GetNextSupplierBillNo(companyId);
        }

        public IEnumerable<SupplierBillListItem> SearchSupplierBills(
            long companyId,
            string searchBillNo,
            int? supplierId,
            string status,
            DateTime? searchBillDate,
            int pageNumber,
            int pageSize)
        {
            ValidateCompanyId(companyId);
            return _supplierBillRepository.GetSupplierBills(
                companyId,
                searchBillNo,
                supplierId,
                status,
                searchBillDate,
                pageNumber,
                pageSize);
        }

        public SupplierBill GetSupplierBill(long supplierBillId, long companyId)
        {
            if (supplierBillId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(supplierBillId));
            }

            ValidateCompanyId(companyId);
            return _supplierBillRepository.GetSupplierBillById(supplierBillId, companyId);
        }

        public IEnumerable<SupplierBillDetailListItem> GetSupplierBillDetails(long supplierBillId)
        {
            if (supplierBillId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(supplierBillId));
            }

            return _supplierBillRepository.GetSupplierBillDetails(supplierBillId);
        }

        public IEnumerable<BillableMaterialReceiveListItem> GetBillableMaterialReceives(
            long companyId,
            int supplierId,
            long? supplierBillId,
            DateTime? receiveDateFrom = null,
            DateTime? receiveDateTo = null)
        {
            ValidateCompanyId(companyId);
            if (supplierId <= 0)
            {
                return Enumerable.Empty<BillableMaterialReceiveListItem>();
            }

            return _supplierBillRepository.GetBillableMaterialReceives(
                companyId,
                supplierId,
                supplierBillId,
                receiveDateFrom,
                receiveDateTo);
        }

        public long SaveDraft(
            long? supplierBillId,
            long companyId,
            long userId,
            int supplierId,
            DateTime billDate,
            string remarks,
            IEnumerable<long> materialReceiveIds)
        {
            ValidateCompanyId(companyId);
            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(userId));
            }

            if (supplierId <= 0)
            {
                throw new ArgumentException("Supplier is required.");
            }

            var ids = materialReceiveIds?.Where(id => id > 0).Distinct().ToList() ?? new List<long>();
            if (ids.Count == 0)
            {
                throw new ArgumentException("Select at least one MRR.");
            }

            if (supplierBillId > 0)
            {
                var existing = _supplierBillRepository.GetSupplierBillById(supplierBillId.Value, companyId);
                if (existing == null)
                {
                    throw new ArgumentException("Supplier bill not found.");
                }

                if (!IsEditableStatus(existing.Status))
                {
                    throw new ArgumentException("Only draft or returned bills can be edited.");
                }
            }

            var result = _supplierBillRepository.SaveSupplierBill(
                supplierBillId,
                companyId,
                userId,
                supplierId,
                billDate,
                remarks,
                ids);

            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Could not save supplier bill.");
            }

            return result.SavedSupplierBillId;
        }

        public void Submit(long supplierBillId, long companyId, long userId)
        {
            var result = _supplierBillRepository.SubmitSupplierBill(supplierBillId, companyId, userId);
            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Could not submit supplier bill.");
            }
        }

        public string Accept(long supplierBillId, long companyId, long userId)
        {
            return Verify(supplierBillId, companyId, userId, "Accept", null);
        }

        public void Reject(long supplierBillId, long companyId, long userId, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException("Rejection reason is required.");
            }

            Verify(supplierBillId, companyId, userId, "Reject", reason.Trim());
        }

        public void ReturnForCorrection(long supplierBillId, long companyId, long userId, string reason)
        {
            Verify(supplierBillId, companyId, userId, "Return", reason?.Trim());
        }

        public IEnumerable<SupplierBillJournalPreviewLine> GetJournalPreview(long supplierBillId, long companyId)
        {
            if (supplierBillId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(supplierBillId));
            }

            ValidateCompanyId(companyId);
            return _supplierBillRepository.GetSupplierBillJournalPreview(supplierBillId, companyId);
        }

        private string Verify(long supplierBillId, long companyId, long userId, string action, string reason)
        {
            if (supplierBillId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(supplierBillId));
            }

            ValidateCompanyId(companyId);
            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(userId));
            }

            var result = _supplierBillRepository.VerifySupplierBill(
                supplierBillId,
                companyId,
                userId,
                action,
                reason);

            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Verification action failed.");
            }

            return result.Message;
        }

        private static bool IsEditableStatus(string status)
        {
            return string.Equals(status, SupplierBillStatusCodes.Draft, StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, SupplierBillStatusCodes.Returned, StringComparison.OrdinalIgnoreCase);
        }

        private static void ValidateCompanyId(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }
        }
    }
}