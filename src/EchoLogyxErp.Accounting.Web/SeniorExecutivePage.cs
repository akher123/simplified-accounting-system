using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public class SeniorExecutivePage : SecurePage
    {
        protected override void OnInit(System.EventArgs e)
        {
            base.OnInit(e);

            if (!PortalContext.IsInRole(RoleCodes.AccountantSenior))
            {
                Response.Redirect("~/Default.aspx");
            }
        }
    }
}