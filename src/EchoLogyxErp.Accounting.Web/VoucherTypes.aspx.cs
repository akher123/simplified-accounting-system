using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class VoucherTypes : SecurePage
    {
        [Inject]
        public IVoucherTypeService VoucherTypeService { get; set; }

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
            hfVoucherTypeId.Value = "0";
            lblModalTitle.Text = "Add voucher type";
            lblModalSubtitle.Text = "Enter type code, name, and optional remarks.";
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
                var voucherType = ReadModalFields();
                if (voucherType.VoucherTypeId == 0)
                {
                    var id = VoucherTypeService.CreateVoucherType(voucherType);
                    if (id <= 0)
                    {
                        ShowMessage("Voucher type could not be added. The type code may already exist.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Voucher type added.", isError: false);
                }
                else
                {
                    if (!VoucherTypeService.UpdateVoucherType(voucherType))
                    {
                        ShowMessage("Voucher type could not be updated. It may not exist or the type code is already in use.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Voucher type updated.", isError: false);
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

        protected void gvVoucherTypes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!long.TryParse(e.CommandArgument?.ToString(), out var id))
            {
                return;
            }

            if (e.CommandName == "EditVoucherType")
            {
                var voucherType = VoucherTypeService.GetVoucherTypeById(id);
                if (voucherType == null)
                {
                    ShowMessage("Voucher type not found.", isError: true);
                    return;
                }

                hfVoucherTypeId.Value = voucherType.VoucherTypeId.ToString();
                lblModalTitle.Text = "Edit voucher type";
                lblModalSubtitle.Text = "Update voucher type details, then click Save voucher type.";
                LoadModalFields(voucherType);
                ShowModal();
                return;
            }

            if (e.CommandName == "DeleteVoucherType")
            {
                if (VoucherTypeService.DeleteVoucherType(id))
                {
                    ShowMessage("Voucher type deleted.", isError: false);
                }
                else
                {
                    ShowMessage("Voucher type could not be deleted. It may be in use.", isError: true);
                }

                BindGrid();
            }
        }

        private void BindGrid()
        {
            gvVoucherTypes.DataSource = VoucherTypeService.GetVoucherTypes();
            gvVoucherTypes.DataBind();
        }

        private VoucherType ReadModalFields()
        {
            long.TryParse(hfVoucherTypeId.Value, out var id);

            return new VoucherType
            {
                VoucherTypeId = id,
                TypeCode = txtTypeCode.Text.Trim(),
                TypeName = txtTypeName.Text.Trim(),
                Remarks = NullIfEmpty(txtRemarks.Text)
            };
        }

        private void LoadModalFields(VoucherType voucherType)
        {
            txtTypeCode.Text = voucherType.TypeCode ?? string.Empty;
            txtTypeName.Text = voucherType.TypeName ?? string.Empty;
            txtRemarks.Text = voucherType.Remarks ?? string.Empty;
        }

        private void ClearModalFields()
        {
            txtTypeCode.Text = string.Empty;
            txtTypeName.Text = string.Empty;
            txtRemarks.Text = string.Empty;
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
                if (validator.ValidationGroup == "VoucherTypeModal")
                {
                    validator.IsValid = true;
                }
            }
        }

        private void ShowModal()
        {
            ResetModalValidation();

            var script =
                "voucherTypeModalShow();" +
                "voucherTypeModalResetValidation('" + valSummary.ClientID + "');";

            ScriptManager.RegisterStartupScript(upVoucherTypes, upVoucherTypes.GetType(), "showVoucherTypeModal", script, true);
        }

        private void HideModal()
        {
            ScriptManager.RegisterStartupScript(upVoucherTypes, upVoucherTypes.GetType(), "hideVoucherTypeModal",
                "voucherTypeModalHide();", true);
        }
    }
}