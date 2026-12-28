using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface IVoucherTypeRepository
    {
        IEnumerable<VoucherType> GetVoucherTypes();

        VoucherType GetVoucherTypeById(long voucherTypeId);

        long CreateVoucherType(VoucherType voucherType);

        bool UpdateVoucherType(VoucherType voucherType);

        bool DeleteVoucherType(long voucherTypeId);
    }

    public class VoucherTypeRepository : IVoucherTypeRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public VoucherTypeRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<VoucherType> GetVoucherTypes()
        {
            return _dbContext.DbConnection.Query<VoucherType>(
                VoucherTypeStoredProcedures.GetVoucherTypes,
                commandType: CommandType.StoredProcedure);
        }

        public VoucherType GetVoucherTypeById(long voucherTypeId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<VoucherType>(
                VoucherTypeStoredProcedures.GetVoucherTypeById,
                new { VoucherTypeId = voucherTypeId },
                commandType: CommandType.StoredProcedure);
        }

        public long CreateVoucherType(VoucherType voucherType)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TypeCode", voucherType.TypeCode);
            parameters.Add("@TypeName", voucherType.TypeName);
            parameters.Add("@Remarks", voucherType.Remarks);
            parameters.Add("@VoucherTypeId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherTypeStoredProcedures.CreateVoucherType,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@VoucherTypeId");
        }

        public bool UpdateVoucherType(VoucherType voucherType)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@VoucherTypeId", voucherType.VoucherTypeId);
            parameters.Add("@TypeCode", voucherType.TypeCode);
            parameters.Add("@TypeName", voucherType.TypeName);
            parameters.Add("@Remarks", voucherType.Remarks);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherTypeStoredProcedures.UpdateVoucherType,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool DeleteVoucherType(long voucherTypeId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@VoucherTypeId", voucherTypeId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherTypeStoredProcedures.DeleteVoucherType,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }
    }
}