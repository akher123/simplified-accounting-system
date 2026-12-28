namespace EchoLogyxErp.Accounting.Web
{
    public partial class Currencies
    {
        protected global::System.Web.UI.UpdatePanel upCurrencies;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.DropDownList ddlFilterCompany;
        protected global::System.Web.UI.WebControls.Button btnAdd;
        protected global::System.Web.UI.WebControls.GridView gvCurrencies;
        protected global::System.Web.UI.WebControls.Label lblModalTitle;
        protected global::System.Web.UI.WebControls.Label lblModalSubtitle;
        protected global::System.Web.UI.WebControls.HiddenField hfCurrencyId;
        protected global::System.Web.UI.WebControls.ValidationSummary valSummary;
        protected global::System.Web.UI.WebControls.DropDownList ddlModalCompany;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valModalCompany;
        protected global::System.Web.UI.WebControls.TextBox txtCurrencyCode;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valCurrencyCode;
        protected global::System.Web.UI.WebControls.TextBox txtCurrencyName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valCurrencyName;
        protected global::System.Web.UI.WebControls.TextBox txtExchangeRate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valExchangeRateRequired;
        protected global::System.Web.UI.WebControls.CompareValidator valExchangeRatePositive;
        protected global::System.Web.UI.WebControls.TextBox txtRemarks;
        protected global::System.Web.UI.WebControls.Button btnSave;
    }
}