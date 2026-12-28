<%@ Page Title="Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.Users" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/users.css") %>" rel="stylesheet" />

<div class="user-page">
    <asp:UpdatePanel ID="upUsers" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="user-page-header">
                <p class="user-eyebrow">Administration</p>
                <h1 class="user-title">Users</h1>
                <p class="user-lead">Manage application accounts and roles.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="user-toolbar d-flex flex-wrap align-items-center gap-3">
                <asp:Button ID="btnAdd" runat="server" Text="Add user" CssClass="btn btn-primary ms-auto"
                    OnClick="btnAdd_Click" CausesValidation="false" />
            </div>

            <div class="card user-card">
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvUsers" runat="server"
                            CssClass="table table-striped table-hover align-middle"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="UserId"
                            OnRowCommand="gvUsers_RowCommand" EmptyDataText="No users found."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="UserName" HeaderText="User name" />
                                <asp:BoundField DataField="DisplayName" HeaderText="Display name" />
                                <asp:BoundField DataField="CompanyName" HeaderText="Company" />
                                <asp:BoundField DataField="RoleName" HeaderText="Role" />
                                <asp:BoundField DataField="Email" HeaderText="Email" />
                                <asp:TemplateField HeaderText="Active">
                                    <ItemTemplate>
                                        <%# (bool)Eval("IsActive") ? "Yes" : "No" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-outline-secondary"
                                            CommandName="EditUser" CommandArgument='<%# Eval("UserId") %>' Text="Edit"
                                            CausesValidation="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="userModal" tabindex="-1" aria-labelledby="userModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header user-modal-header">
                            <div>
                                <h5 class="modal-title mb-0" id="userModalLabel">
                                    <asp:Label ID="lblModalTitle" runat="server" Text="Add user" />
                                </h5>
                                <asp:Label ID="lblModalSubtitle" runat="server" CssClass="user-modal-subtitle d-block"
                                    Text="Enter account details and assign a role." />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfUserId" runat="server" Value="0" />
                            <asp:HiddenField ID="hfCreatedBy" runat="server" Value="0" />

                            <asp:ValidationSummary ID="valSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="UserModal"
                                HeaderText="Please fix the following:" />

                            <div class="row g-3">
                                <div class="col-md-6">
                                    <asp:Label runat="server" AssociatedControlID="txtUserName" CssClass="form-label">
                                        User name <span class="text-danger">*</span>
                                    </asp:Label>
                                    <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" MaxLength="100" />
                                    <asp:RequiredFieldValidator ID="valUserName" runat="server" ControlToValidate="txtUserName"
                                        ValidationGroup="UserModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                        ErrorMessage="User name is required." />
                                </div>
                                <div class="col-md-6">
                                    <asp:Label runat="server" AssociatedControlID="txtDisplayName" CssClass="form-label">
                                        Display name <span class="text-danger">*</span>
                                    </asp:Label>
                                    <asp:TextBox ID="txtDisplayName" runat="server" CssClass="form-control" MaxLength="200" />
                                    <asp:RequiredFieldValidator ID="valDisplayName" runat="server" ControlToValidate="txtDisplayName"
                                        ValidationGroup="UserModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                        ErrorMessage="Display name is required." />
                                </div>
                                <div class="col-md-6">
                                    <asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email</asp:Label>
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="256" TextMode="Email" />
                                </div>
                                <div class="col-md-6">
                                    <asp:Label runat="server" AssociatedControlID="ddlCompany" CssClass="form-label">
                                        Company <span class="text-danger">*</span>
                                    </asp:Label>
                                    <asp:DropDownList ID="ddlCompany" runat="server" CssClass="form-select" />
                                    <asp:RequiredFieldValidator ID="valCompany" runat="server" ControlToValidate="ddlCompany"
                                        InitialValue="" ValidationGroup="UserModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                        ErrorMessage="Company is required." />
                                </div>
                                <div class="col-md-6">
                                    <asp:Label runat="server" AssociatedControlID="ddlRole" CssClass="form-label">
                                        Role <span class="text-danger">*</span>
                                    </asp:Label>
                                    <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select" />
                                    <asp:RequiredFieldValidator ID="valRole" runat="server" ControlToValidate="ddlRole"
                                        InitialValue="" ValidationGroup="UserModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                        ErrorMessage="Role is required." />
                                </div>
                                <div class="col-12" id="passwordPanel" runat="server">
                                    <asp:Label runat="server" AssociatedControlID="txtPassword" CssClass="form-label">
                                        Password <span class="text-danger">*</span>
                                    </asp:Label>
                                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                                </div>
                                <div class="col-12" id="resetPasswordPanel" runat="server" Visible="false">
                                    <asp:CheckBox ID="chkResetPassword" runat="server" CssClass="form-check-input"
                                        AutoPostBack="true" OnCheckedChanged="chkResetPassword_CheckedChanged" />
                                    <asp:Label runat="server" AssociatedControlID="chkResetPassword" CssClass="form-check-label ms-1">
                                        Set new password
                                    </asp:Label>
                                </div>
                                <div class="col-12">
                                    <asp:CheckBox ID="chkIsActive" runat="server" CssClass="form-check-input" Checked="true" />
                                    <asp:Label runat="server" AssociatedControlID="chkIsActive" CssClass="form-check-label ms-1">Active</asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer border-top">
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnSave" runat="server" Text="Save user" CssClass="btn btn-primary"
                                ValidationGroup="UserModal" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/users-modal.js") %>"></script>

</asp:Content>