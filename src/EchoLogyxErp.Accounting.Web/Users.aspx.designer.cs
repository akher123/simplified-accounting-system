namespace EchoLogyxErp.Accounting.Web
{
    public partial class Users
    {
        protected global::System.Web.UI.UpdatePanel upUsers;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.Button btnAdd;
        protected global::System.Web.UI.WebControls.GridView gvUsers;
        protected global::System.Web.UI.WebControls.Label lblModalTitle;
        protected global::System.Web.UI.WebControls.Label lblModalSubtitle;
        protected global::System.Web.UI.WebControls.HiddenField hfUserId;
        protected global::System.Web.UI.WebControls.HiddenField hfCreatedBy;
        protected global::System.Web.UI.WebControls.ValidationSummary valSummary;
        protected global::System.Web.UI.WebControls.TextBox txtUserName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valUserName;
        protected global::System.Web.UI.WebControls.TextBox txtDisplayName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valDisplayName;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.DropDownList ddlCompany;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valCompany;
        protected global::System.Web.UI.WebControls.DropDownList ddlRole;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valRole;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl passwordPanel;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl resetPasswordPanel;
        protected global::System.Web.UI.WebControls.CheckBox chkResetPassword;
        protected global::System.Web.UI.WebControls.CheckBox chkIsActive;
        protected global::System.Web.UI.WebControls.Button btnSave;
    }
}