using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class Currencies : SecurePage
    {
        [Inject]
        public ICurrencyService CurrencyService { get; set; }

        [Inject]
        public ICompanyService CompanyService { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            NinjectWebCommon.Kernel.Inject(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindFilterCompanies();
                BindGrid();
            }
        }

        protected void ddlFilterCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            hfCurrencyId.Value = "0";
            lblModalTitle.Text = "Add currency";
            lblModalSubtitle.Text = "Select company and enter currency details.";
            ClearModalFields();
            txtExchangeRate.Text = "1.000000";
            BindModalCompanies(ddlFilterCompany.SelectedValue);
            ShowModal();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowModal();
                return;
            }

            if (!long.TryParse(ddlModalCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                ShowMessage("Please select a company.", isError: true);
                ShowModal();
                return;
            }

            if (!TryParseExchangeRate(txtExchangeRate.Text, out var exchangeRate))
            {
                ShowMessage("Enter a valid exchange rate greater than zero.", isError: true);
                ShowModal();
                return;
            }

            try
            {
                var currency = ReadModalFields(companyId, exchangeRate);
                if (currency.CurrencyId == 0)
                {
                    var id = CurrencyService.CreateCurrency(currency);
                    if (id <= 0)
                    {
                        ShowMessage("Currency could not be added. The currency code may already exist for this company.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Currency added.", isError: false);
                }
                else
                {
                    if (!CurrencyService.UpdateCurrency(currency))
                    {
                        ShowMessage("Currency could not be updated.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Currency updated.", isError: false);
                }

                BindGrid();
                ResetModalValidation();
                HideModal();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                ShowModal();
            }
        }

        protected void gvCurrencies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!long.TryParse(e.CommandArgument?.ToString(), out var id))
            {
                return;
            }

            if (e.CommandName == "EditCurrency")
            {
                var currency = CurrencyService.GetCurrencyById(id);
                if (currency == null)
                {
                    ShowMessage("Currency not found.", isError: true);
                    return;
                }

                hfCurrencyId.Value = currency.CurrencyId.ToString();
                lblModalTitle.Text = "Edit currency";
                lblModalSubtitle.Text = "Update currency details.";
                BindModalCompanies(currency.CompanyId.ToString());
                LoadModalFields(currency);
                ShowModal();
                return;
            }

            if (e.CommandName == "DeleteCurrency")
            {
                if (CurrencyService.DeleteCurrency(id))
                {
                    ShowMessage("Currency deleted.", isError: false);
                }
                else
                {
                    ShowMessage("Currency could not be deleted. It may be used on voucher lines.", isError: true);
                }

                BindGrid();
            }
        }

        private void BindGrid()
        {
            if (!long.TryParse(ddlFilterCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                gvCurrencies.DataSource = null;
                gvCurrencies.DataBind();
                return;
            }

            gvCurrencies.DataSource = CurrencyService.GetCurrencies(companyId);
            gvCurrencies.DataBind();
        }

        private void BindFilterCompanies()
        {
            ddlFilterCompany.Items.Clear();
            foreach (var company in CompanyService.GetCompanies())
            {
                ddlFilterCompany.Items.Add(new ListItem(
                    UiDisplayText.FormatCodeAndName(company.CompanyCode, company.CompanyName),
                    company.CompanyId.ToString()));
            }

            if (ddlFilterCompany.Items.Count == 0)
            {
                ddlFilterCompany.Items.Add(new ListItem("-- No companies --", string.Empty));
            }
        }

        private void BindModalCompanies(string selectedCompanyId)
        {
            ddlModalCompany.Items.Clear();
            ddlModalCompany.Items.Add(new ListItem("-- Select company --", string.Empty));
            foreach (var company in CompanyService.GetCompanies())
            {
                ddlModalCompany.Items.Add(new ListItem(
                    UiDisplayText.FormatCodeAndName(company.CompanyCode, company.CompanyName),
                    company.CompanyId.ToString()));
            }

            if (!string.IsNullOrEmpty(selectedCompanyId))
            {
                var item = ddlModalCompany.Items.FindByValue(selectedCompanyId);
                if (item != null)
                {
                    ddlModalCompany.SelectedValue = selectedCompanyId;
                }
            }
        }

        private Currency ReadModalFields(long companyId, decimal exchangeRate)
        {
            long.TryParse(hfCurrencyId.Value, out var id);

            return new Currency
            {
                CurrencyId = id,
                CompanyId = companyId,
                CurrencyCode = txtCurrencyCode.Text.Trim(),
                CurrencyName = txtCurrencyName.Text.Trim(),
                ExchangeRate = exchangeRate,
                Remarks = NullIfEmpty(txtRemarks.Text)
            };
        }

        private void LoadModalFields(Currency currency)
        {
            txtCurrencyCode.Text = currency.CurrencyCode ?? string.Empty;
            txtCurrencyName.Text = currency.CurrencyName ?? string.Empty;
            txtExchangeRate.Text = currency.ExchangeRate.ToString("N6", CultureInfo.InvariantCulture);
            txtRemarks.Text = currency.Remarks ?? string.Empty;
        }

        private void ClearModalFields()
        {
            txtCurrencyCode.Text = string.Empty;
            txtCurrencyName.Text = string.Empty;
            txtExchangeRate.Text = string.Empty;
            txtRemarks.Text = string.Empty;
        }

        private static bool TryParseExchangeRate(string text, out decimal exchangeRate)
        {
            exchangeRate = 0m;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            if (decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out exchangeRate))
            {
                return exchangeRate > 0;
            }

            return decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out exchangeRate)
                   && exchangeRate > 0;
        }

        private static string NullIfEmpty(string value)
        {
            var trimmed = value?.Trim();
            return string.IsNullOrEmpty(trimmed) ? null : trimmed;
        }

        private void ShowMessage(string text, bool isError)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = isError ? "alert alert-danger d-block" : "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        private void ResetModalValidation()
        {
            foreach (BaseValidator validator in Page.Validators)
            {
                if (validator.ValidationGroup == "CurrencyModal")
                {
                    validator.IsValid = true;
                }
            }
        }

        private void ShowModal()
        {
            ResetModalValidation();
            var script =
                "currencyModalShow();" +
                "currencyModalResetValidation('" + valSummary.ClientID + "');";
            ScriptManager.RegisterStartupScript(upCurrencies, upCurrencies.GetType(), "showCurrencyModal", script, true);
        }

        private void HideModal()
        {
            ScriptManager.RegisterStartupScript(upCurrencies, upCurrencies.GetType(), "hideCurrencyModal",
                "currencyModalHide();", true);
        }
    }
}