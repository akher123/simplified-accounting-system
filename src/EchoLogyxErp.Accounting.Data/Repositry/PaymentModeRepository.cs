using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface IPaymentModeRepository
    {
        IEnumerable<PaymentMode> GetPaymentModes(long companyId);

        PaymentMode GetPaymentModeById(long paymentModeId);

        long CreatePaymentMode(PaymentMode paymentMode);

        bool UpdatePaymentMode(PaymentMode paymentMode);

        bool DeletePaymentMode(long paymentModeId);
    }

    public class PaymentModeRepository : IPaymentModeRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public PaymentModeRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<PaymentMode> GetPaymentModes(long companyId)
        {
            return _dbContext.DbConnection.Query<PaymentMode>(
                PaymentModeStoredProcedures.GetPaymentModes,
                new { CompanyId = companyId },
                commandType: CommandType.StoredProcedure);
        }

        public PaymentMode GetPaymentModeById(long paymentModeId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<PaymentMode>(
                PaymentModeStoredProcedures.GetPaymentModeById,
                new { PaymentModeId = paymentModeId },
                commandType: CommandType.StoredProcedure);
        }

        public long CreatePaymentMode(PaymentMode paymentMode)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", paymentMode.CompanyId);
            parameters.Add("@ModeName", paymentMode.ModeName);
            parameters.Add("@ModeCode", paymentMode.ModeCode);
            parameters.Add("@ShortName", paymentMode.ShortName);
            parameters.Add("@Remarks", paymentMode.Remarks);
            parameters.Add("@PaymentModeId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                PaymentModeStoredProcedures.CreatePaymentMode,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@PaymentModeId");
        }

        public bool UpdatePaymentMode(PaymentMode paymentMode)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@PaymentModeId", paymentMode.PaymentModeId);
            parameters.Add("@CompanyId", paymentMode.CompanyId);
            parameters.Add("@ModeName", paymentMode.ModeName);
            parameters.Add("@ModeCode", paymentMode.ModeCode);
            parameters.Add("@ShortName", paymentMode.ShortName);
            parameters.Add("@Remarks", paymentMode.Remarks);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                PaymentModeStoredProcedures.UpdatePaymentMode,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public bool DeletePaymentMode(long paymentModeId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@PaymentModeId", paymentModeId);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                PaymentModeStoredProcedures.DeletePaymentMode,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }
    }
}