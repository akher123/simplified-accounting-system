using System;
using System.Web;
using System.Web.UI;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public class SecurePage : Page
    {
        public const string NoCompanyAssignedMessage = "Your account has no company assigned. Contact an administrator.";

        protected bool TryGetSessionCompanyIdSilent(out long companyId)
        {
            companyId = PortalContext.CurrentUser?.CompanyId ?? 0;
            return companyId > 0;
        }

        protected bool TryGetSessionCompanyId(out long companyId)
        {
            return TryGetSessionCompanyIdSilent(out companyId);
        }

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