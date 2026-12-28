<%@ Page Title="Companies" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Companies.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.Companies" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/companies.css") %>" rel="stylesheet" />

<div class="company-page">
    <asp:UpdatePanel ID="upCompanies" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="company-page-header">
                <p class="company-eyebrow">Organization</p>
                <h1 class="company-title">Companies</h1>
                <p class="company-lead">Manage legal entities and prefixes used across accounting.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="company-toolbar d-flex flex-wrap align-items-center gap-3">
                <asp:Button ID="btnAdd" runat="server" Text="Add company" CssClass="btn btn-primary ms-auto"
                    OnClick="btnAdd_Click" CausesValidation="false" />
            </div>

            <div class="card company-card">
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvCompanies" runat="server"
                            CssClass="table table-striped table-hover align-middle"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="CompanyId"
                            OnRowCommand="gvCompanies_RowCommand" EmptyDataText="No companies found."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="CompanyCode" HeaderText="Code" />
                                <asp:BoundField DataField="CompanyName" HeaderText="Name" />
                                <asp:BoundField DataField="Prefix" HeaderText="Prefix" />
                                <asp:BoundField DataField="Address" HeaderText="Address" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-outline-secondary me-1"
                                            CommandName="EditCompany" CommandArgument='<%# Eval("CompanyId") %>' Text="Edit"
                                            CausesValidation="false" />
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                            CommandName="DeleteCompany" CommandArgument='<%# Eval("CompanyId") %>' Text="Delete"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Delete this company?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="companyModal" tabindex="-1" aria-labelledby="companyModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header company-modal-header">
                            <div>
                                <h5 class="modal-title mb-0" id="companyModalLabel">
                                    <asp:Label ID="lblModalTitle" runat="server" Text="Add company" />
                                </h5>
                                <asp:Label ID="lblModalSubtitle" runat="server" CssClass="company-modal-subtitle d-block"
                                    Text="Enter company identity and location." />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfCompanyId" runat="server" Value="0" />
                            <asp:HiddenField ID="hfCreatedBy" runat="server" Value="0" />

                            <asp:ValidationSummary ID="valSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="CompanyModal"
                                HeaderText="Please fix the following:" />

                            <div class="company-form-section">
                                <h6 class="company-section-title">Identity</h6>
                                <div class="row g-3">
                                    <div class="col-md-4">
                                        <asp:Label runat="server" AssociatedControlID="txtCompanyCode" CssClass="form-label">
                                            Company code <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtCompanyCode" runat="server" CssClass="form-control" MaxLength="50"
                                            placeholder="e.g. ACME" />
                                        <asp:RequiredFieldValidator ID="valCode" runat="server" ControlToValidate="txtCompanyCode"
                                            ValidationGroup="CompanyModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Company code is required." />
                                    </div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" AssociatedControlID="txtCompanyName" CssClass="form-label">
                                            Company name <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" MaxLength="200"
                                            placeholder="e.g. Acme Corporation Ltd." />
                                        <asp:RequiredFieldValidator ID="valName" runat="server" ControlToValidate="txtCompanyName"
                                            ValidationGroup="CompanyModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Company name is required." />
                                    </div>
                                    <div class="col-md-4">
                                        <asp:Label runat="server" AssociatedControlID="txtPrefix" CssClass="form-label">Prefix</asp:Label>
                                        <asp:TextBox ID="txtPrefix" runat="server" CssClass="form-control" MaxLength="20"
                                            placeholder="e.g. ACM" />
                                    </div>
                                </div>
                            </div>

                            <div class="company-form-section">
                                <h6 class="company-section-title">Details</h6>
                                <div class="row g-3">
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtDescription" CssClass="form-label">Description</asp:Label>
                                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" MaxLength="500"
                                            TextMode="MultiLine" Rows="3" placeholder="Optional notes about this company" />
                                    </div>
                                </div>
                            </div>

                            <div class="company-form-section">
                                <h6 class="company-section-title">Location</h6>
                                <div class="row g-3">
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtAddress" CssClass="form-label">Address</asp:Label>
                                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="500"
                                            placeholder="Street, city, country" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer border-top">
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnSave" runat="server" Text="Save company" CssClass="btn btn-primary"
                                ValidationGroup="CompanyModal" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/companies-modal.js") %>"></script>

</asp:Content>