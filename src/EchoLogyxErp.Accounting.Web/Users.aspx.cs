using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class Users : AdminPage
    {
        [Inject]
        public IUserService UserService { get; set; }

        [Inject]
        public IRoleService RoleService { get; set; }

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
                BindGrid();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            hfUserId.Value = "0";
            hfCreatedBy.Value = "0";
            lblModalTitle.Text = "Add user";
            lblModalSubtitle.Text = "Enter account details and assign a role.";
            ConfigurePasswordPanels(isNew: true);
            BindRoles();
            BindModalCompanies(null);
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

            long.TryParse(hfUserId.Value, out var userId);
            var isNew = userId == 0;

            if (!long.TryParse(ddlCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                ShowMessage("Please select a company.", isError: true);
                ShowModal();
                return;
            }

            if (isNew && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowMessage("Password is required for new users.", isError: true);
                ShowModal();
                return;
            }

            if (!isNew && chkResetPassword.Checked && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowMessage("Enter a new password or clear the reset option.", isError: true);
                ShowModal();
                return;
            }

            try
            {
                var actorId = PortalContext.CurrentUser.UserId;
                if (isNew)
                {
                    var user = ReadModalFields(actorId, companyId, isNew: true);
                    UserService.CreateUser(user, txtPassword.Text);
                    ShowMessage("User added.", isError: false);
                }
                else
                {
                    var user = ReadModalFields(actorId, companyId, isNew: false);
                    if (!UserService.UpdateUser(user, txtPassword.Text, chkResetPassword.Checked))
                    {
                        ShowMessage("User could not be updated.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("User updated.", isError: false);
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

        protected void chkResetPassword_CheckedChanged(object sender, EventArgs e)
        {
            passwordPanel.Visible = chkResetPassword.Checked;
            ShowModal();
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!long.TryParse(e.CommandArgument?.ToString(), out var id))
            {
                return;
            }

            if (e.CommandName != "EditUser")
            {
                return;
            }

            var user = UserService.GetUserById(id);
            if (user == null)
            {
                ShowMessage("User not found.", isError: true);
                return;
            }

            hfUserId.Value = user.UserId.ToString();
            hfCreatedBy.Value = user.CreatedBy.ToString();
            lblModalTitle.Text = "Edit user";
            lblModalSubtitle.Text = "Update details or reset password.";
            ConfigurePasswordPanels(isNew: false);
            BindRoles();
            BindModalCompanies(user.CompanyId.ToString());
            LoadModalFields(user);
            ShowModal();
        }

        private void BindGrid()
        {
            gvUsers.DataSource = UserService.GetUsers(includeInactive: true);
            gvUsers.DataBind();
        }

        private void BindRoles()
        {
            ddlRole.Items.Clear();
            ddlRole.Items.Add(new ListItem("-- Select role --", string.Empty));
            foreach (var role in RoleService.GetRoles())
            {
                ddlRole.Items.Add(new ListItem(role.RoleName, role.RoleId.ToString()));
            }
        }

        private void BindModalCompanies(string selectedCompanyId)
        {
            ddlCompany.Items.Clear();
            ddlCompany.Items.Add(new ListItem("-- Select company --", string.Empty));
            foreach (var company in CompanyService.GetCompanies())
            {
                ddlCompany.Items.Add(new ListItem(
                    UiDisplayText.FormatCodeAndName(company.CompanyCode, company.CompanyName),
                    company.CompanyId.ToString()));
            }

            if (!string.IsNullOrEmpty(selectedCompanyId))
            {
                var item = ddlCompany.Items.FindByValue(selectedCompanyId);
                if (item != null)
                {
                    ddlCompany.SelectedValue = selectedCompanyId;
                }
            }
        }

        private AppUser ReadModalFields(long actorId, long companyId, bool isNew)
        {
            long.TryParse(hfUserId.Value, out var id);
            long.TryParse(hfCreatedBy.Value, out var createdBy);
            long.TryParse(ddlRole.SelectedValue, out var roleId);

            return new AppUser
            {
                UserId = id,
                UserName = txtUserName.Text.Trim(),
                DisplayName = txtDisplayName.Text.Trim(),
                Email = NullIfEmpty(txtEmail.Text),
                RoleId = roleId,
                CompanyId = companyId,
                IsActive = chkIsActive.Checked,
                CreatedBy = isNew ? actorId : createdBy,
                UpdatedBy = actorId
            };
        }

        private void LoadModalFields(AppUser user)
        {
            txtUserName.Text = user.UserName ?? string.Empty;
            txtDisplayName.Text = user.DisplayName ?? string.Empty;
            txtEmail.Text = user.Email ?? string.Empty;
            chkIsActive.Checked = user.IsActive;
            chkResetPassword.Checked = false;
            txtPassword.Text = string.Empty;
            if (ddlRole.Items.FindByValue(user.RoleId.ToString()) != null)
            {
                ddlRole.SelectedValue = user.RoleId.ToString();
            }
        }

        private void ClearModalFields()
        {
            txtUserName.Text = string.Empty;
            txtDisplayName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPassword.Text = string.Empty;
            chkIsActive.Checked = true;
            chkResetPassword.Checked = false;
            ddlRole.SelectedIndex = 0;
            if (ddlCompany.Items.Count > 0)
            {
                ddlCompany.SelectedIndex = 0;
            }
        }

        private void ConfigurePasswordPanels(bool isNew)
        {
            resetPasswordPanel.Visible = !isNew;
            passwordPanel.Visible = isNew || chkResetPassword.Checked;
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
                if (validator.ValidationGroup == "UserModal")
                {
                    validator.IsValid = true;
                }
            }
        }

        private void ShowModal()
        {
            ResetModalValidation();
            var script =
                "userModalShow();" +
                "userModalResetValidation('" + valSummary.ClientID + "');";
            ScriptManager.RegisterStartupScript(upUsers, upUsers.GetType(), "showUserModal", script, true);
        }

        private void HideModal()
        {
            ScriptManager.RegisterStartupScript(upUsers, upUsers.GetType(), "hideUserModal",
                "userModalHide();", true);
        }
    }
}