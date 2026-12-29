using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class Suppliers : SecurePage
    {
        [Inject]
        public ISupplierService SupplierService { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            NinjectWebCommon.Kernel.Inject(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            hfSupplierId.Value = "0";
            lblModalTitle.Text = "Add supplier";
            lblModalSubtitle.Text = "Enter company and contact details.";
            ClearModalFields();
            ShowModal();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowModal();
                return;
            }

            try
            {
                var user = PortalContext.CurrentUser;
                if (user == null || user.CompanyId <= 0)
                {
                    ShowMessage("Your session has no company assigned. Contact an administrator.", isError: true);
                    ShowModal();
                    return;
                }

                var supplier = ReadModalFields();
                if (supplier.SupplierID == 0)
                {
                    SupplierService.CreateSupplier(supplier, user.CompanyId);
                    ShowMessage("Supplier added.", isError: false);
                }
                else
                {
                    if (!SupplierService.UpdateSupplier(supplier))
                    {
                        ShowMessage("Supplier could not be updated.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Supplier updated.", isError: false);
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
            catch (Exception ex)
            {
                ShowMessage(ex.Message, isError: true);
                ShowModal();
            }
        }

        protected void chkIncludeInactive_CheckedChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void gvSuppliers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument?.ToString(), out var id))
            {
                return;
            }

            if (e.CommandName == "EditSupplier")
            {
                var supplier = SupplierService.GetSupplierById(id);
                if (supplier == null)
                {
                    ShowMessage("Supplier not found.", isError: true);
                    return;
                }

                hfSupplierId.Value = supplier.SupplierID.ToString();
                lblModalTitle.Text = "Edit supplier";
                lblModalSubtitle.Text = "Update vendor details, then click Save supplier.";
                LoadModalFields(supplier);
                ShowModal();
                return;
            }

            if (e.CommandName == "DeleteSupplier")
            {
                if (SupplierService.DeleteSupplier(id))
                {
                    ShowMessage("Supplier deleted.", isError: false);
                }
                else
                {
                    ShowMessage("Supplier could not be deleted.", isError: true);
                }

                BindGrid();
            }
        }

        private void BindGrid()
        {
            gvSuppliers.DataSource = SupplierService.GetSuppliers(chkIncludeInactive.Checked);
            gvSuppliers.DataBind();
        }

        private Supplier ReadModalFields()
        {
            int.TryParse(hfSupplierId.Value, out var id);
            return new Supplier
            {
                SupplierID = id,
                SupplierName = txtSupplierName.Text.Trim(),
                ContactPerson = NullIfEmpty(txtContactPerson.Text),
                Phone = NullIfEmpty(txtPhone.Text),
                Email = NullIfEmpty(txtEmail.Text),
                Address = NullIfEmpty(txtAddress.Text),
                City = NullIfEmpty(txtCity.Text),
                Country = NullIfEmpty(txtCountry.Text)
            };
        }

        private void LoadModalFields(Supplier supplier)
        {
            txtSupplierName.Text = supplier.SupplierName ?? string.Empty;
            txtContactPerson.Text = supplier.ContactPerson ?? string.Empty;
            txtPhone.Text = supplier.Phone ?? string.Empty;
            txtEmail.Text = supplier.Email ?? string.Empty;
            txtAddress.Text = supplier.Address ?? string.Empty;
            txtCity.Text = supplier.City ?? string.Empty;
            txtCountry.Text = supplier.Country ?? string.Empty;
        }

        private void ClearModalFields()
        {
            txtSupplierName.Text = string.Empty;
            txtContactPerson.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtCountry.Text = string.Empty;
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
                if (validator.ValidationGroup == "SupplierModal")
                {
                    validator.IsValid = true;
                }
            }
        }

        private void ShowModal()
        {
            ResetModalValidation();

            var script =
                "supplierModalShow();" +
                "supplierModalResetValidation('" + valSummary.ClientID + "');";

            ScriptManager.RegisterStartupScript(upSuppliers, upSuppliers.GetType(), "showSupplierModal", script, true);
        }

        private void HideModal()
        {
            ScriptManager.RegisterStartupScript(upSuppliers, upSuppliers.GetType(), "hideSupplierModal",
                "supplierModalHide();", true);
        }
    }
}