using System;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class _Default : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                phAdminDashboard.Visible = PortalContext.IsInRole(RoleCodes.SystemAdmin);
            }
        }
    }
}