using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public class BillPreparerPage : SecurePage
    {
        protected override void OnInit(System.EventArgs e)
        {
            base.OnInit(e);

            if (PortalContext.IsInRole(RoleCodes.BillPreparer)
                || PortalContext.IsInRole(RoleCodes.SystemAdmin))
            {
                return;
            }

            Response.Redirect("~/Default.aspx");
        }
    }
}