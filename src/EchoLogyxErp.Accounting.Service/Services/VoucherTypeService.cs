using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IVoucherTypeService
    {
        IEnumerable<VoucherType> GetVoucherTypes();

        VoucherType GetVoucherTypeById(long voucherTypeId);

        long CreateVoucherType(VoucherType voucherType);

        bool UpdateVoucherType(VoucherType voucherType);

        bool DeleteVoucherType(long voucherTypeId);
    }

    public class VoucherTypeService : IVoucherTypeService
    {
        private readonly IVoucherTypeRepository _voucherTypeRepository;

        public VoucherTypeService(IVoucherTypeRepository voucherTypeRepository)
        {
            _voucherTypeRepository = voucherTypeRepository;
        }

        public IEnumerable<VoucherType> GetVoucherTypes()
        {
            return _voucherTypeRepository.GetVoucherTypes();
        }

        public VoucherType GetVoucherTypeById(long voucherTypeId)
        {
            if (voucherTypeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherTypeId));
            }

            return _voucherTypeRepository.GetVoucherTypeById(voucherTypeId);
        }

        public long CreateVoucherType(VoucherType voucherType)
        {
            ValidateVoucherTypeForSave(voucherType, requireVoucherTypeId: false);
            return _voucherTypeRepository.CreateVoucherType(voucherType);
        }

        public bool UpdateVoucherType(VoucherType voucherType)
        {
            ValidateVoucherTypeForSave(voucherType, requireVoucherTypeId: true);
            return _voucherTypeRepository.UpdateVoucherType(voucherType);
        }

        public bool DeleteVoucherType(long voucherTypeId)
        {
            if (voucherTypeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherTypeId));
            }

            return _voucherTypeRepository.DeleteVoucherType(voucherTypeId);
        }

        private static void ValidateVoucherTypeForSave(VoucherType voucherType, bool requireVoucherTypeId)
        {
            if (voucherType == null)
            {
                throw new ArgumentNullException(nameof(voucherType));
            }

            if (requireVoucherTypeId && voucherType.VoucherTypeId <= 0)
            {
                throw new ArgumentException("VoucherTypeId is required for update.", nameof(voucherType));
            }

            if (string.IsNullOrWhiteSpace(voucherType.TypeCode))
            {
                throw new ArgumentException("TypeCode is required.", nameof(voucherType));
            }

            if (string.IsNullOrWhiteSpace(voucherType.TypeName))
            {
                throw new ArgumentException("TypeName is required.", nameof(voucherType));
            }
        }
    }
}