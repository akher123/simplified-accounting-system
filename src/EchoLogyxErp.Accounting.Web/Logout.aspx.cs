using System;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SessionManager.Clear();
            var loginUrl = ResolveUrl("~/Login.aspx");
            Response.Redirect(loginUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}