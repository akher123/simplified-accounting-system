using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface ISupplierRepository
    {
        IEnumerable<Supplier> GetSuppliers(bool includeInactive = false);

        IEnumerable<Supplier> GetSuppliersForCompany(long companyId, bool includeInactive = false);

        Supplier GetSupplierById(int supplierId);

        int CreateSupplier(Supplier supplier, long companyId);

        bool UpdateSupplier(Supplier supplier);

        bool DeleteSupplier(int supplierId);
    }

    public class SupplierRepository : ISupplierRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public SupplierRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Supplier> GetSuppliers(bool includeInactive = false)
        {
            return _dbContext.DbConnection.Query<Supplier>(
                SupplierStoredProcedures.GetSuppliers,
                new { IncludeInactive = includeInactive },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Supplier> GetSuppliersForCompany(long companyId, bool includeInactive = false)
        {
            return _dbContext.DbConnection.Query<Supplier>(
                SupplierStoredProcedures.GetSuppliersForCompany,
                new { CompanyId = companyId, IncludeInactive = includeInactive },
                commandType: CommandType.StoredProcedure);
        }

        public Supplier GetSupplierById(int supplierId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<Supplier>(
                SupplierStoredProcedures.GetSupplierById,
                new { SupplierID = supplierId },
                commandType: CommandType.StoredProcedure);
        }

        public int CreateSupplier(Supplier supplier, long companyId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@SupplierName", supplier.SupplierName);
            parameters.Add("@ContactPerson", supplier.ContactPerson);
            parameters.Add("@Phone", supplier.Phone);
            parameters.Add("@Email", supplier.Email);
            parameters.Add("@Address", supplier.Address);
            parameters.Add("@City", supplier.City);
            parameters.Add("@Country", supplier.Country);
            parameters.Add("@SupplierID", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@PayableAccountId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                SupplierStoredProcedures.CreateSupplier,
                parameters,
                commandType: CommandType.StoredProcedure);

            var payableAccountId = parameters.Get<long>("@PayableAccountId");
            if (payableAccountId > 0)
            {
                supplier.PayableAccountId = payableAccountId;
            }

            return parameters.Get<int>("@SupplierID");
        }

        public bool UpdateSupplier(Supplier supplier)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SupplierID", supplier.SupplierID);
            parameters.Add("@SupplierName", supplier.SupplierName);
            parameters.Add("@ContactPerson", supplier.ContactPerson);
            parameters.Add("@Phone", supplier.Phone);
            parameters.Add("@Email", supplier.Email);
            parameters.Add("@Address", supplier.Address);
            parameters.Add("@City", supplier.City);
            parameters.Add("@Country", supplier.Country);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                SupplierStoredProcedures.UpdateSupplier,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool DeleteSupplier(int supplierId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SupplierID", supplierId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                SupplierStoredProcedures.DeleteSupplier,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }
    }
}