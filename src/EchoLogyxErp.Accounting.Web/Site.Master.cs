using System;
using System.Web.UI;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var user = PortalContext.CurrentUser;
            if (user != null)
            {
                litUserGreeting.Text = $"<span class=\"nav-link text-light-emphasis small\">{Server.HtmlEncode(user.DisplayName)}</span>";
                lnkLogout.Visible = true;
                lnkLogin.Visible = false;
                phAdminNav.Visible = PortalContext.IsInRole(RoleCodes.SystemAdmin);
            }
            else
            {
                litUserGreeting.Text = string.Empty;
                lnkLogout.Visible = false;
                lnkLogin.Visible = true;
                phAdminNav.Visible = false;
            }
        }
    }
}