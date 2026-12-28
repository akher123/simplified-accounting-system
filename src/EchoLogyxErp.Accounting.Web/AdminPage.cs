using System.Web.UI;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public class AdminPage : SecurePage
    {
        protected override void OnInit(System.EventArgs e)
        {
            base.OnInit(e);

            if (!PortalContext.IsInRole(RoleCodes.SystemAdmin))
            {
                Response.Redirect("~/Default.aspx");
            }
        }
    }
}