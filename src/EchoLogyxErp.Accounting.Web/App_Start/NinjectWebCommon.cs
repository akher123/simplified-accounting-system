[assembly: WebActivatorEx.PreApplicationStartMethod(typeof(EchoLogyxErp.Accounting.Web.App_Start.NinjectWebCommon), "Start")]
[assembly: WebActivatorEx.ApplicationShutdownMethod(typeof(EchoLogyxErp.Accounting.Web.App_Start.NinjectWebCommon), "Stop")]

namespace EchoLogyxErp.Accounting.Web.App_Start
{
    using System;
    using System.Configuration;
    using System.Web;

    using Microsoft.Web.Infrastructure.DynamicModuleHelper;

    using Ninject;
    using Ninject.Web.Common;
    using Ninject.Web.Common.WebHost;

    using EchoLogyxErp.Accounting.Data.Context;
    using EchoLogyxErp.Accounting.Data.Repositry;
    using EchoLogyxErp.Accounting.Service.Services;

    public static class NinjectWebCommon
    {
        private static readonly Bootstrapper bootstrapper = new Bootstrapper();

        public static IKernel Kernel => bootstrapper.Kernel;

        /// <summary>
        /// Starts the application.
        /// </summary>
        public static void Start()
        {
            DynamicModuleUtility.RegisterModule(typeof(OnePerRequestHttpModule));
            DynamicModuleUtility.RegisterModule(typeof(NinjectHttpModule));
            bootstrapper.Initialize(CreateKernel);
        }

        /// <summary>
        /// Stops the application.
        /// </summary>
        public static void Stop()
        {
            bootstrapper.ShutDown();
        }

        /// <summary>
        /// Creates the kernel that will manage your application.
        /// </summary>
        /// <returns>The created kernel.</returns>
        private static IKernel CreateKernel()
        {
            var kernel = new StandardKernel();
            try
            {
                kernel.Bind<Func<IKernel>>().ToMethod(ctx => () => new Bootstrapper().Kernel);
                kernel.Bind<IHttpModule>().To<HttpApplicationInitializationHttpModule>();
                RegisterServices(kernel);
                return kernel;
            }
            catch
            {
                kernel.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Load your modules or register your services here!
        /// </summary>
        /// <param name="kernel">The kernel.</param>
        private static void RegisterServices(IKernel kernel)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["EchoLogyxErpAccounting"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'EchoLogyxErpAccounting' is missing from Web.config.");
            }

            kernel.Bind<IApplicationDbContext>()
                .To<ApplicationDbContext>()
                .InRequestScope()
                .WithConstructorArgument("connectionString", connectionString);

            kernel.Bind<ICompanyRepository>().To<CompanyRepository>().InRequestScope();
            kernel.Bind<ICompanyService>().To<CompanyService>().InRequestScope();
            kernel.Bind<IVoucherTypeRepository>().To<VoucherTypeRepository>().InRequestScope();
            kernel.Bind<IVoucherTypeService>().To<VoucherTypeService>().InRequestScope();
            kernel.Bind<ICostCenterGroupRepository>().To<CostCenterGroupRepository>().InRequestScope();
            kernel.Bind<ICostCenterGroupService>().To<CostCenterGroupService>().InRequestScope();
            kernel.Bind<ICostCenterRepository>().To<CostCenterRepository>().InRequestScope();
            kernel.Bind<ICostCenterService>().To<CostCenterService>().InRequestScope();
            kernel.Bind<IChartOfAccountRepository>().To<ChartOfAccountRepository>().InRequestScope();
            kernel.Bind<IChartOfAccountService>().To<ChartOfAccountService>().InRequestScope();
            kernel.Bind<ICurrencyRepository>().To<CurrencyRepository>().InRequestScope();
            kernel.Bind<ICurrencyService>().To<CurrencyService>().InRequestScope();
            kernel.Bind<IPaymentModeRepository>().To<PaymentModeRepository>().InRequestScope();
            kernel.Bind<IPaymentModeService>().To<PaymentModeService>().InRequestScope();
            kernel.Bind<IVoucherTypePaymentModeRepository>().To<VoucherTypePaymentModeRepository>().InRequestScope();
            kernel.Bind<IVoucherTypePaymentModeService>().To<VoucherTypePaymentModeService>().InRequestScope();
            kernel.Bind<ISupplierRepository>().To<SupplierRepository>().InRequestScope();
            kernel.Bind<ISupplierService>().To<SupplierService>().InRequestScope();
            kernel.Bind<IRoleRepository>().To<RoleRepository>().InRequestScope();
            kernel.Bind<IUserRepository>().To<UserRepository>().InRequestScope();
            kernel.Bind<IRoleService>().To<RoleService>().InRequestScope();
            kernel.Bind<IUserService>().To<UserService>().InRequestScope();
            kernel.Bind<IAuthService>().To<AuthService>().InRequestScope();
            kernel.Bind<IVoucherRepository>().To<VoucherRepository>().InRequestScope();
            kernel.Bind<IVoucherPostingService>().To<VoucherPostingService>().InRequestScope();
            kernel.Bind<IMaterialReceiveRepository>().To<MaterialReceiveRepository>().InRequestScope();
            kernel.Bind<IMaterialReceiveService>().To<MaterialReceiveService>().InRequestScope();
            kernel.Bind<ISupplierBillRepository>().To<SupplierBillRepository>().InRequestScope();
            kernel.Bind<ISupplierBillService>().To<SupplierBillService>().InRequestScope();
            kernel.Bind<ITrialBalanceReportRepository>().To<TrialBalanceReportRepository>().InRequestScope();
            kernel.Bind<ITrialBalanceReportService>().To<TrialBalanceReportService>().InRequestScope();
            kernel.Bind<IReportRepository>().To<ReportRepository>().InRequestScope();
            kernel.Bind<IReportService>().To<ReportService>().InRequestScope();
        }
    }
}