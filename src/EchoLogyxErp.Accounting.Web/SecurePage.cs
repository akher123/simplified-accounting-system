using System;
using System.Web;
using System.Web.UI;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public class SecurePage : Page
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (PortalContext.IsAuthenticated)
            {
                return;
            }

            var returnUrl = HttpUtility.UrlEncode(Request.RawUrl);
            var loginUrl = ResolveUrl("~/Login.aspx") + "?returnUrl=" + returnUrl;
            Response.Redirect(loginUrl);
        }
    }
}