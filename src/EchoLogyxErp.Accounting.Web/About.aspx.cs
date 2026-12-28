using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;
using System;
using System.Web.UI;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class About : Page
    {
        [Inject]
        public ISupplierService SupplierService { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            NinjectWebCommon.Kernel.Inject(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}