using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface ICurrencyService
    {
        IEnumerable<Currency> GetCurrencies(long companyId);

        Currency GetCurrencyById(long currencyId);

        long CreateCurrency(Currency currency);

        bool UpdateCurrency(Currency currency);

        bool DeleteCurrency(long currencyId);
    }

    public class CurrencyService : ICurrencyService
    {
        private readonly ICurrencyRepository _currencyRepository;

        public CurrencyService(ICurrencyRepository currencyRepository)
        {
            _currencyRepository = currencyRepository;
        }

        public IEnumerable<Currency> GetCurrencies(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            return _currencyRepository.GetCurrencies(companyId);
        }

        public Currency GetCurrencyById(long currencyId)
        {
            if (currencyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currencyId));
            }

            return _currencyRepository.GetCurrencyById(currencyId);
        }

        public long CreateCurrency(Currency currency)
        {
            ValidateCurrencyForSave(currency, requireCurrencyId: false);
            return _currencyRepository.CreateCurrency(currency);
        }

        public bool UpdateCurrency(Currency currency)
        {
            ValidateCurrencyForSave(currency, requireCurrencyId: true);
            return _currencyRepository.UpdateCurrency(currency);
        }

        public bool DeleteCurrency(long currencyId)
        {
            if (currencyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currencyId));
            }

            return _currencyRepository.DeleteCurrency(currencyId);
        }

        private static void ValidateCurrencyForSave(Currency currency, bool requireCurrencyId)
        {
            if (currency == null)
            {
                throw new ArgumentNullException(nameof(currency));
            }

            if (requireCurrencyId && currency.CurrencyId <= 0)
            {
                throw new ArgumentException("CurrencyId is required for update.", nameof(currency));
            }

            if (currency.CompanyId <= 0)
            {
                throw new ArgumentException("CompanyId is required.", nameof(currency));
            }

            if (string.IsNullOrWhiteSpace(currency.CurrencyCode))
            {
                throw new ArgumentException("CurrencyCode is required.", nameof(currency));
            }

            if (string.IsNullOrWhiteSpace(currency.CurrencyName))
            {
                throw new ArgumentException("CurrencyName is required.", nameof(currency));
            }

            if (currency.ExchangeRate <= 0)
            {
                throw new ArgumentException("ExchangeRate must be greater than zero.", nameof(currency));
            }
        }
    }
}