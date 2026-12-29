using System;
using System.Collections.Generic;
using System.Linq;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IMaterialReceiveService
    {
        string GetNextMRRNo(long companyId);

        IEnumerable<MaterialReceiveListItem> SearchMaterialReceives(
            long companyId,
            string searchMrrNo,
            string searchReceiveNo,
            DateTime? searchReceiveDate,
            string searchPoNo,
            int? supplierId,
            int pageNumber,
            int pageSize);

        MaterialReceive GetMaterialReceive(long materialReceiveId, long companyId);

        IEnumerable<MaterialReceiveDetailListItem> GetMaterialReceiveDetails(long materialReceiveId);

        IEnumerable<AccountListItem> GetInventoryAccounts(long companyId);

        IEnumerable<ItemListItem> GetItems();

        IEnumerable<MaterialReceiveTempDetailListItem> GetTempLines(long companyId, long userId);

        decimal GetTempLineTotal(long companyId, long userId);

        void ClearTempLines(long companyId, long userId);

        void BeginEditMaterialReceive(long materialReceiveId, long companyId, long userId);

        void SaveTempLine(MaterialReceiveTempDetail line);

        bool DeleteTempLine(long materialReceiveTempDetailId, long companyId, long userId);

        long SaveMaterialReceive(MaterialReceive materialReceive, long userId);

        void DeleteMaterialReceive(long materialReceiveId, long companyId);
    }

    public class MaterialReceiveService : IMaterialReceiveService
    {
        public const string InventoryMapCode = "0005";

        private readonly IMaterialReceiveRepository _materialReceiveRepository;
        private readonly IChartOfAccountRepository _chartOfAccountRepository;

        public MaterialReceiveService(
            IMaterialReceiveRepository materialReceiveRepository,
            IChartOfAccountRepository chartOfAccountRepository)
        {
            _materialReceiveRepository = materialReceiveRepository;
            _chartOfAccountRepository = chartOfAccountRepository;
        }

        public string GetNextMRRNo(long companyId)
        {
            ValidateCompanyId(companyId);
            return _materialReceiveRepository.GetNextMRRNo(companyId);
        }

        public IEnumerable<MaterialReceiveListItem> SearchMaterialReceives(
            long companyId,
            string searchMrrNo,
            string searchReceiveNo,
            DateTime? searchReceiveDate,
            string searchPoNo,
            int? supplierId,
            int pageNumber,
            int pageSize)
        {
            ValidateCompanyId(companyId);
            return _materialReceiveRepository.GetMaterialReceives(
                companyId,
                searchMrrNo,
                searchReceiveNo,
                searchReceiveDate,
                searchPoNo,
                supplierId,
                pageNumber,
                pageSize);
        }

        public MaterialReceive GetMaterialReceive(long materialReceiveId, long companyId)
        {
            if (materialReceiveId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(materialReceiveId));
            }

            ValidateCompanyId(companyId);
            return _materialReceiveRepository.GetMaterialReceiveById(materialReceiveId, companyId);
        }

        public IEnumerable<MaterialReceiveDetailListItem> GetMaterialReceiveDetails(long materialReceiveId)
        {
            if (materialReceiveId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(materialReceiveId));
            }

            return _materialReceiveRepository.GetMaterialReceiveDetails(materialReceiveId);
        }

        public IEnumerable<AccountListItem> GetInventoryAccounts(long companyId)
        {
            ValidateCompanyId(companyId);
            return _chartOfAccountRepository
                .GetAccounts(companyId)
                .Where(a => string.Equals(a.MapCode, InventoryMapCode, StringComparison.OrdinalIgnoreCase))
                .OrderBy(a => a.AccountCode);
        }

        public IEnumerable<ItemListItem> GetItems()
        {
            return _materialReceiveRepository.GetItems();
        }

        public IEnumerable<MaterialReceiveTempDetailListItem> GetTempLines(long companyId, long userId)
        {
            ValidateCompanyId(companyId);
            ValidateUserId(userId);
            return _materialReceiveRepository.GetMaterialReceiveTempDetails(companyId, userId);
        }

        public decimal GetTempLineTotal(long companyId, long userId)
        {
            return GetTempLines(companyId, userId).Sum(x => x.Amount);
        }

        public void ClearTempLines(long companyId, long userId)
        {
            ValidateCompanyId(companyId);
            ValidateUserId(userId);
            _materialReceiveRepository.ClearMaterialReceiveTempDetails(companyId, userId);
        }

        public void BeginEditMaterialReceive(long materialReceiveId, long companyId, long userId)
        {
            if (materialReceiveId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(materialReceiveId));
            }

            ValidateCompanyId(companyId);
            ValidateUserId(userId);

            var header = _materialReceiveRepository.GetMaterialReceiveById(materialReceiveId, companyId);
            if (header == null)
            {
                throw new ArgumentException("Material receive not found.");
            }

            _materialReceiveRepository.LoadMaterialReceiveTempFromMaterialReceive(materialReceiveId, companyId, userId);
        }

        public void SaveTempLine(MaterialReceiveTempDetail line)
        {
            if (line == null)
            {
                throw new ArgumentNullException(nameof(line));
            }

            ValidateCompanyId(line.CompanyId);
            ValidateUserId(line.UserId);

            if (line.ItemId <= 0)
            {
                throw new ArgumentException("Select an item.");
            }

            if (line.Quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }

            if (line.Rate < 0)
            {
                throw new ArgumentException("Rate cannot be negative.");
            }

            var result = _materialReceiveRepository.SaveMaterialReceiveTempDetail(line);
            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Line could not be saved.");
            }
        }

        public bool DeleteTempLine(long materialReceiveTempDetailId, long companyId, long userId)
        {
            if (materialReceiveTempDetailId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(materialReceiveTempDetailId));
            }

            ValidateCompanyId(companyId);
            ValidateUserId(userId);
            return _materialReceiveRepository.DeleteMaterialReceiveTempDetail(materialReceiveTempDetailId, companyId, userId);
        }

        public long SaveMaterialReceive(MaterialReceive materialReceive, long userId)
        {
            if (materialReceive == null)
            {
                throw new ArgumentNullException(nameof(materialReceive));
            }

            ValidateCompanyId(materialReceive.CompanyId);
            ValidateUserId(userId);

            if (materialReceive.SupplierId <= 0)
            {
                throw new ArgumentException("Supplier is required.");
            }

            if (materialReceive.AccountId <= 0)
            {
                throw new ArgumentException("Inventory account is required.");
            }

            if (string.IsNullOrWhiteSpace(materialReceive.ReceiveNo))
            {
                throw new ArgumentException("Receive number is required.");
            }

            if (string.IsNullOrWhiteSpace(materialReceive.PoNo))
            {
                throw new ArgumentException("PO number is required.");
            }

            var inventoryAccounts = GetInventoryAccounts(materialReceive.CompanyId).ToList();
            if (!inventoryAccounts.Any(a => a.AccountId == materialReceive.AccountId))
            {
                throw new ArgumentException("Account must be under map code 0005.");
            }

            var result = _materialReceiveRepository.SaveMaterialReceive(materialReceive, userId);
            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Material receive could not be saved.");
            }

            return result.SavedMaterialReceiveId;
        }

        public void DeleteMaterialReceive(long materialReceiveId, long companyId)
        {
            if (materialReceiveId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(materialReceiveId));
            }

            ValidateCompanyId(companyId);
            var result = _materialReceiveRepository.DeleteMaterialReceive(materialReceiveId, companyId);
            if (!result.Success)
            {
                throw new ArgumentException(result.Message ?? "Material receive could not be deleted.");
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