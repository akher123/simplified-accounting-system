using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface IVoucherTypePaymentModeRepository
    {
        IEnumerable<VoucherTypePaymentModeListItem> GetVoucherTypePaymentModes(long companyId, long? voucherTypeId);

        IEnumerable<long> GetMappedPaymentModeIds(long companyId, long voucherTypeId);

        bool SetMappedPaymentModes(long companyId, long voucherTypeId, IEnumerable<long> paymentModeIds);

        bool DeleteVoucherTypePaymentMode(long voucherTypePaymentModeId);
    }

    public class VoucherTypePaymentModeRepository : IVoucherTypePaymentModeRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public VoucherTypePaymentModeRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<VoucherTypePaymentModeListItem> GetVoucherTypePaymentModes(long companyId, long? voucherTypeId)
        {
            return _dbContext.DbConnection.Query<VoucherTypePaymentModeListItem>(
                VoucherTypePaymentModeStoredProcedures.GetVoucherTypePaymentModes,
                new { CompanyId = companyId, VoucherTypeId = voucherTypeId },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<long> GetMappedPaymentModeIds(long companyId, long voucherTypeId)
        {
            return _dbContext.DbConnection.Query<long>(
                VoucherTypePaymentModeStoredProcedures.GetMappedPaymentModeIds,
                new { CompanyId = companyId, VoucherTypeId = voucherTypeId },
                commandType: CommandType.StoredProcedure);
        }

        public bool SetMappedPaymentModes(long companyId, long voucherTypeId, IEnumerable<long> paymentModeIds)
        {
            var idList = paymentModeIds == null
                ? string.Empty
                : string.Join(",", paymentModeIds.Where(id => id > 0).Distinct());

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@VoucherTypeId", voucherTypeId);
            parameters.Add("@PaymentModeIds", idList);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherTypePaymentModeStoredProcedures.SetVoucherTypePaymentModes,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool DeleteVoucherTypePaymentMode(long voucherTypePaymentModeId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@VoucherTypePaymentModeId", voucherTypePaymentModeId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                VoucherTypePaymentModeStoredProcedures.DeleteVoucherTypePaymentMode,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }
    }
}