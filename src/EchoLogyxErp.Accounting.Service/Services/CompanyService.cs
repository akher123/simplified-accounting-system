using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface ICompanyService
    {
        IEnumerable<Company> GetCompanies();

        Company GetCompanyById(long companyId);

        long CreateCompany(Company company);

        bool UpdateCompany(Company company);

        bool DeleteCompany(long companyId);
    }

    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        public IEnumerable<Company> GetCompanies()
        {
            return _companyRepository.GetCompanies();
        }

        public Company GetCompanyById(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            return _companyRepository.GetCompanyById(companyId);
        }

        public long CreateCompany(Company company)
        {
            ValidateCompanyForSave(company, requireCompanyId: false, isUpdate: false);
            return _companyRepository.CreateCompany(company);
        }

        public bool UpdateCompany(Company company)
        {
            ValidateCompanyForSave(company, requireCompanyId: true, isUpdate: true);
            return _companyRepository.UpdateCompany(company);
        }

        public bool DeleteCompany(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            return _companyRepository.DeleteCompany(companyId);
        }

        private static void ValidateCompanyForSave(Company company, bool requireCompanyId, bool isUpdate)
        {
            if (company == null)
            {
                throw new ArgumentNullException(nameof(company));
            }

            if (requireCompanyId && company.CompanyId <= 0)
            {
                throw new ArgumentException("CompanyId is required for update.", nameof(company));
            }

            if (string.IsNullOrWhiteSpace(company.CompanyCode))
            {
                throw new ArgumentException("CompanyCode is required.", nameof(company));
            }

            if (string.IsNullOrWhiteSpace(company.CompanyName))
            {
                throw new ArgumentException("CompanyName is required.", nameof(company));
            }

            if (isUpdate)
            {
                if (company.UpdatedBy <= 0)
                {
                    throw new ArgumentException("UpdatedBy is required for update.", nameof(company));
                }
            }
            else if (company.CreatedBy <= 0)
            {
                throw new ArgumentException("CreatedBy is required for create.", nameof(company));
            }
        }
    }
}