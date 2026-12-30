using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface ISupplierService
    {
        IEnumerable<Supplier> GetSuppliers(bool includeInactive = false);

        IEnumerable<Supplier> GetSuppliersForCompany(long companyId, bool includeInactive = false);

        Supplier GetSupplierById(int supplierId);

        int CreateSupplier(Supplier supplier, long companyId);

        bool UpdateSupplier(Supplier supplier);

        bool DeleteSupplier(int supplierId);
    }

    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _supplierRepository;

        public SupplierService(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        public IEnumerable<Supplier> GetSuppliers(bool includeInactive = false)
        {
            return _supplierRepository.GetSuppliers(includeInactive);
        }

        public IEnumerable<Supplier> GetSuppliersForCompany(long companyId, bool includeInactive = false)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            return _supplierRepository.GetSuppliersForCompany(companyId, includeInactive);
        }

        public Supplier GetSupplierById(int supplierId)
        {
            if (supplierId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(supplierId));
            }

            return _supplierRepository.GetSupplierById(supplierId);
        }

        public int CreateSupplier(Supplier supplier, long companyId)
        {
            ValidateSupplierForSave(supplier, requireSupplierId: false);

            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            return _supplierRepository.CreateSupplier(supplier, companyId);
        }

        public bool UpdateSupplier(Supplier supplier)
        {
            ValidateSupplierForSave(supplier, requireSupplierId: true);
            return _supplierRepository.UpdateSupplier(supplier);
        }

        public bool DeleteSupplier(int supplierId)
        {
            if (supplierId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(supplierId));
            }

            return _supplierRepository.DeleteSupplier(supplierId);
        }

        private static void ValidateSupplierForSave(Supplier supplier, bool requireSupplierId)
        {
            if (supplier == null)
            {
                throw new ArgumentNullException(nameof(supplier));
            }

            if (requireSupplierId && supplier.SupplierID <= 0)
            {
                throw new ArgumentException("SupplierID is required for update.", nameof(supplier));
            }

            if (string.IsNullOrWhiteSpace(supplier.SupplierName))
            {
                throw new ArgumentException("SupplierName is required.", nameof(supplier));
            }
        }
    }
}