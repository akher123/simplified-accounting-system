using System;
using System.Web;
using System.Web.UI;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class Login : Page
    {
        [Inject]
        public IAuthService AuthService { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            NinjectWebCommon.Kernel.Inject(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (PortalContext.IsAuthenticated)
            {
                Response.Redirect(ResolveUrl("~/Default.aspx"));
            }

            if (!IsPostBack)
            {
                txtUserName.Attributes["autofocus"] = "autofocus";
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            var result = AuthService.TryLogin(txtUserName.Text, txtPassword.Text);
            if (!result.Success)
            {
                lblError.Text = result.ErrorMessage;
                lblError.Visible = true;
                return;
            }

            SessionManager.SetCurrentUser(result.User);

            var returnUrl = Request.QueryString["returnUrl"];
            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith("/"))
            {
                Response.Redirect(returnUrl);
            }

            Response.Redirect(ResolveUrl("~/Default.aspx"));
        }
    }
}