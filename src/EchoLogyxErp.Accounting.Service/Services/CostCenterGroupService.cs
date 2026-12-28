using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface ICostCenterGroupService
    {
        IEnumerable<CostCenterGroup> GetCostCenterGroups(long companyId);

        CostCenterGroup GetCostCenterGroupById(long costCenterGroupId);

        long CreateCostCenterGroup(CostCenterGroup group);

        bool UpdateCostCenterGroup(CostCenterGroup group);

        bool DeleteCostCenterGroup(long costCenterGroupId);
    }

    public class CostCenterGroupService : ICostCenterGroupService
    {
        private readonly ICostCenterGroupRepository _costCenterGroupRepository;

        public CostCenterGroupService(ICostCenterGroupRepository costCenterGroupRepository)
        {
            _costCenterGroupRepository = costCenterGroupRepository;
        }

        public IEnumerable<CostCenterGroup> GetCostCenterGroups(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            return _costCenterGroupRepository.GetCostCenterGroups(companyId);
        }

        public CostCenterGroup GetCostCenterGroupById(long costCenterGroupId)
        {
            if (costCenterGroupId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(costCenterGroupId));
            }

            return _costCenterGroupRepository.GetCostCenterGroupById(costCenterGroupId);
        }

        public long CreateCostCenterGroup(CostCenterGroup group)
        {
            ValidateGroupForSave(group, requireId: false);
            return _costCenterGroupRepository.CreateCostCenterGroup(group);
        }

        public bool UpdateCostCenterGroup(CostCenterGroup group)
        {
            ValidateGroupForSave(group, requireId: true);
            return _costCenterGroupRepository.UpdateCostCenterGroup(group);
        }

        public bool DeleteCostCenterGroup(long costCenterGroupId)
        {
            if (costCenterGroupId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(costCenterGroupId));
            }

            return _costCenterGroupRepository.DeleteCostCenterGroup(costCenterGroupId);
        }

        private static void ValidateGroupForSave(CostCenterGroup group, bool requireId)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group));
            }

            if (requireId && group.CostCenterGroupId <= 0)
            {
                throw new ArgumentException("CostCenterGroupId is required for update.", nameof(group));
            }

            if (group.CompanyId <= 0)
            {
                throw new ArgumentException("CompanyId is required.", nameof(group));
            }

            if (string.IsNullOrWhiteSpace(group.GroupName))
            {
                throw new ArgumentException("GroupName is required.", nameof(group));
            }
        }
    }
}