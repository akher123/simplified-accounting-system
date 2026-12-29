using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public class AccountantExecutivePage : SecurePage
    {
        protected override void OnInit(System.EventArgs e)
        {
            base.OnInit(e);

            if (PortalContext.IsInRole(RoleCodes.AccountantExecutive)
                || PortalContext.IsInRole(RoleCodes.SystemAdmin))
            {
                return;
            }

            Response.Redirect("~/Default.aspx");
        }
    }
}