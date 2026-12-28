using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface ICostCenterService
    {
        IEnumerable<CostCenterListItem> GetCostCenters(long companyId);

        CostCenter GetCostCenterById(long costCenterId);

        long CreateCostCenter(CostCenter costCenter);

        bool UpdateCostCenter(CostCenter costCenter);

        bool DeleteCostCenter(long costCenterId);
    }

    public class CostCenterService : ICostCenterService
    {
        private readonly ICostCenterRepository _costCenterRepository;
        private readonly ICostCenterGroupRepository _costCenterGroupRepository;

        public CostCenterService(
            ICostCenterRepository costCenterRepository,
            ICostCenterGroupRepository costCenterGroupRepository)
        {
            _costCenterRepository = costCenterRepository;
            _costCenterGroupRepository = costCenterGroupRepository;
        }

        public IEnumerable<CostCenterListItem> GetCostCenters(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            return _costCenterRepository.GetCostCenters(companyId);
        }

        public CostCenter GetCostCenterById(long costCenterId)
        {
            if (costCenterId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(costCenterId));
            }

            return _costCenterRepository.GetCostCenterById(costCenterId);
        }

        public long CreateCostCenter(CostCenter costCenter)
        {
            ValidateCostCenterForSave(costCenter, requireCostCenterId: false);
            EnsureGroupBelongsToCompany(costCenter.CompanyId, costCenter.CostCenterGroupId);
            return _costCenterRepository.CreateCostCenter(costCenter);
        }

        public bool UpdateCostCenter(CostCenter costCenter)
        {
            ValidateCostCenterForSave(costCenter, requireCostCenterId: true);
            EnsureGroupBelongsToCompany(costCenter.CompanyId, costCenter.CostCenterGroupId);
            return _costCenterRepository.UpdateCostCenter(costCenter);
        }

        public bool DeleteCostCenter(long costCenterId)
        {
            if (costCenterId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(costCenterId));
            }

            return _costCenterRepository.DeleteCostCenter(costCenterId);
        }

        private void EnsureGroupBelongsToCompany(long companyId, long costCenterGroupId)
        {
            var group = _costCenterGroupRepository.GetCostCenterGroupById(costCenterGroupId);
            if (group == null || group.CompanyId != companyId)
            {
                throw new ArgumentException("The selected cost center group does not belong to the selected company.");
            }
        }

        private static void ValidateCostCenterForSave(CostCenter costCenter, bool requireCostCenterId)
        {
            if (costCenter == null)
            {
                throw new ArgumentNullException(nameof(costCenter));
            }

            if (requireCostCenterId && costCenter.CostCenterId <= 0)
            {
                throw new ArgumentException("CostCenterId is required for update.", nameof(costCenter));
            }

            if (costCenter.CompanyId <= 0)
            {
                throw new ArgumentException("CompanyId is required.", nameof(costCenter));
            }

            if (costCenter.CostCenterGroupId <= 0)
            {
                throw new ArgumentException("CostCenterGroupId is required.", nameof(costCenter));
            }

            if (string.IsNullOrWhiteSpace(costCenter.CostCenterName))
            {
                throw new ArgumentException("CostCenterName is required.", nameof(costCenter));
            }
        }
    }
}