using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IVoucherTypePaymentModeService
    {
        IEnumerable<VoucherTypePaymentModeListItem> GetVoucherTypePaymentModes(long companyId, long? voucherTypeId);

        IEnumerable<long> GetMappedPaymentModeIds(long companyId, long voucherTypeId);

        bool SetMappedPaymentModes(long companyId, long voucherTypeId, IEnumerable<long> paymentModeIds);

        bool DeleteVoucherTypePaymentMode(long voucherTypePaymentModeId);
    }

    public class VoucherTypePaymentModeService : IVoucherTypePaymentModeService
    {
        private readonly IVoucherTypePaymentModeRepository _mappingRepository;
        private readonly IPaymentModeRepository _paymentModeRepository;

        public VoucherTypePaymentModeService(
            IVoucherTypePaymentModeRepository mappingRepository,
            IPaymentModeRepository paymentModeRepository)
        {
            _mappingRepository = mappingRepository;
            _paymentModeRepository = paymentModeRepository;
        }

        public IEnumerable<VoucherTypePaymentModeListItem> GetVoucherTypePaymentModes(long companyId, long? voucherTypeId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            if (voucherTypeId.HasValue && voucherTypeId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherTypeId));
            }

            return _mappingRepository.GetVoucherTypePaymentModes(companyId, voucherTypeId);
        }

        public IEnumerable<long> GetMappedPaymentModeIds(long companyId, long voucherTypeId)
        {
            ValidateCompanyAndVoucherType(companyId, voucherTypeId);
            return _mappingRepository.GetMappedPaymentModeIds(companyId, voucherTypeId);
        }

        public bool SetMappedPaymentModes(long companyId, long voucherTypeId, IEnumerable<long> paymentModeIds)
        {
            ValidateCompanyAndVoucherType(companyId, voucherTypeId);

            if (paymentModeIds != null)
            {
                foreach (var paymentModeId in paymentModeIds)
                {
                    if (paymentModeId <= 0)
                    {
                        continue;
                    }

                    var mode = _paymentModeRepository.GetPaymentModeById(paymentModeId);
                    if (mode == null || mode.CompanyId != companyId)
                    {
                        throw new ArgumentException("One or more payment modes are invalid for the selected company.");
                    }
                }
            }

            return _mappingRepository.SetMappedPaymentModes(companyId, voucherTypeId, paymentModeIds);
        }

        public bool DeleteVoucherTypePaymentMode(long voucherTypePaymentModeId)
        {
            if (voucherTypePaymentModeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherTypePaymentModeId));
            }

            return _mappingRepository.DeleteVoucherTypePaymentMode(voucherTypePaymentModeId);
        }

        private static void ValidateCompanyAndVoucherType(long companyId, long voucherTypeId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            if (voucherTypeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(voucherTypeId));
            }
        }
    }
}