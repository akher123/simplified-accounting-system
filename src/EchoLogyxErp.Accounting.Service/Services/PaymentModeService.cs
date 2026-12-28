using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IPaymentModeService
    {
        IEnumerable<PaymentMode> GetPaymentModes(long companyId);

        PaymentMode GetPaymentModeById(long paymentModeId);

        long CreatePaymentMode(PaymentMode paymentMode);

        bool UpdatePaymentMode(PaymentMode paymentMode);

        bool DeletePaymentMode(long paymentModeId);
    }

    public class PaymentModeService : IPaymentModeService
    {
        private readonly IPaymentModeRepository _paymentModeRepository;

        public PaymentModeService(IPaymentModeRepository paymentModeRepository)
        {
            _paymentModeRepository = paymentModeRepository;
        }

        public IEnumerable<PaymentMode> GetPaymentModes(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            return _paymentModeRepository.GetPaymentModes(companyId);
        }

        public PaymentMode GetPaymentModeById(long paymentModeId)
        {
            if (paymentModeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(paymentModeId));
            }

            return _paymentModeRepository.GetPaymentModeById(paymentModeId);
        }

        public long CreatePaymentMode(PaymentMode paymentMode)
        {
            ValidatePaymentModeForSave(paymentMode, requirePaymentModeId: false);
            return _paymentModeRepository.CreatePaymentMode(paymentMode);
        }

        public bool UpdatePaymentMode(PaymentMode paymentMode)
        {
            ValidatePaymentModeForSave(paymentMode, requirePaymentModeId: true);
            return _paymentModeRepository.UpdatePaymentMode(paymentMode);
        }

        public bool DeletePaymentMode(long paymentModeId)
        {
            if (paymentModeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(paymentModeId));
            }

            return _paymentModeRepository.DeletePaymentMode(paymentModeId);
        }

        private static void ValidatePaymentModeForSave(PaymentMode paymentMode, bool requirePaymentModeId)
        {
            if (paymentMode == null)
            {
                throw new ArgumentNullException(nameof(paymentMode));
            }

            if (requirePaymentModeId && paymentMode.PaymentModeId <= 0)
            {
                throw new ArgumentException("PaymentModeId is required for update.", nameof(paymentMode));
            }

            if (paymentMode.CompanyId <= 0)
            {
                throw new ArgumentException("CompanyId is required.", nameof(paymentMode));
            }

            if (string.IsNullOrWhiteSpace(paymentMode.ModeCode))
            {
                throw new ArgumentException("ModeCode is required.", nameof(paymentMode));
            }

            if (string.IsNullOrWhiteSpace(paymentMode.ModeName))
            {
                throw new ArgumentException("ModeName is required.", nameof(paymentMode));
            }
        }
    }
}