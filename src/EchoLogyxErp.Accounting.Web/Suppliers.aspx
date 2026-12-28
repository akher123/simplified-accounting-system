<%@ Page Title="Suppliers" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Suppliers.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.Suppliers" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/suppliers.css") %>" rel="stylesheet" />

<div class="supplier-page">
    <asp:UpdatePanel ID="upSuppliers" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="supplier-page-header">
                <p class="supplier-eyebrow">Purchasing</p>
                <h1 class="supplier-title">Suppliers</h1>
                <p class="supplier-lead">Manage vendor contacts and locations used in purchasing.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="supplier-toolbar d-flex flex-wrap align-items-center gap-3">
                <div class="form-check mb-0">
                    <asp:CheckBox ID="chkIncludeInactive" runat="server" CssClass="form-check-input"
                        AutoPostBack="true" OnCheckedChanged="chkIncludeInactive_CheckedChanged" />
                    <label class="form-check-label" for="<%= chkIncludeInactive.ClientID %>">Include inactive</label>
                </div>
                <asp:Button ID="btnAdd" runat="server" Text="Add supplier" CssClass="btn btn-primary ms-auto"
                    OnClick="btnAdd_Click" CausesValidation="false" />
            </div>

            <div class="card supplier-card">
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvSuppliers" runat="server"
                            CssClass="table table-striped table-hover align-middle"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="SupplierID"
                            OnRowCommand="gvSuppliers_RowCommand" EmptyDataText="No suppliers found."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="SupplierName" HeaderText="Name" />
                                <asp:BoundField DataField="ContactPerson" HeaderText="Contact" />
                                <asp:BoundField DataField="Phone" HeaderText="Phone" />
                                <asp:BoundField DataField="Email" HeaderText="Email" />
                                <asp:BoundField DataField="City" HeaderText="City" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-outline-secondary me-1"
                                            CommandName="EditSupplier" CommandArgument='<%# Eval("SupplierID") %>' Text="Edit"
                                            CausesValidation="false" />
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                            CommandName="DeleteSupplier" CommandArgument='<%# Eval("SupplierID") %>' Text="Delete"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Delete this supplier?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="supplierModal" tabindex="-1" aria-labelledby="supplierModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header supplier-modal-header">
                            <div>
                                <h5 class="modal-title mb-0" id="supplierModalLabel">
                                    <asp:Label ID="lblModalTitle" runat="server" Text="Add supplier" />
                                </h5>
                                <asp:Label ID="lblModalSubtitle" runat="server" CssClass="supplier-modal-subtitle d-block"
                                    Text="Enter company and contact details." />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfSupplierId" runat="server" Value="0" />

                            <asp:ValidationSummary ID="valSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="SupplierModal"
                                HeaderText="Please fix the following:" />

                            <div class="supplier-form-section">
                                <h6 class="supplier-section-title">Company</h6>
                                <div class="row g-3">
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtSupplierName" CssClass="form-label">
                                            Supplier name <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtSupplierName" runat="server" CssClass="form-control" MaxLength="200"
                                            placeholder="e.g. Acme Supplies Ltd." />
                                        <asp:RequiredFieldValidator ID="valName" runat="server" ControlToValidate="txtSupplierName"
                                            ValidationGroup="SupplierModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Supplier name is required." />
                                    </div>
                                </div>
                            </div>

                            <div class="supplier-form-section">
                                <h6 class="supplier-section-title">Contact</h6>
                                <div class="row g-3">
                                    <div class="col-md-6">
                                        <asp:Label runat="server" AssociatedControlID="txtContactPerson" CssClass="form-label">Contact person</asp:Label>
                                        <asp:TextBox ID="txtContactPerson" runat="server" CssClass="form-control" MaxLength="100"
                                            placeholder="Full name" />
                                    </div>
                                    <div class="col-md-6">
                                        <asp:Label runat="server" AssociatedControlID="txtPhone" CssClass="form-label">Phone</asp:Label>
                                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="30"
                                            placeholder="+1 555 0100" />
                                    </div>
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email</asp:Label>
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="100" TextMode="Email"
                                            placeholder="buyer@company.com" />
                                        <asp:RegularExpressionValidator ID="valEmail" runat="server" ControlToValidate="txtEmail"
                                            ValidationGroup="SupplierModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ValidationExpression="^\s*([a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+)?\s*$"
                                            ErrorMessage="Enter a valid email address." />
                                    </div>
                                </div>
                            </div>

                            <div class="supplier-form-section">
                                <h6 class="supplier-section-title">Location</h6>
                                <div class="row g-3">
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtAddress" CssClass="form-label">Street address</asp:Label>
                                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="250"
                                            placeholder="Building, street, suite" />
                                    </div>
                                    <div class="col-md-6">
                                        <asp:Label runat="server" AssociatedControlID="txtCity" CssClass="form-label">City</asp:Label>
                                        <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" MaxLength="100" placeholder="City" />
                                    </div>
                                    <div class="col-md-6">
                                        <asp:Label runat="server" AssociatedControlID="txtCountry" CssClass="form-label">Country</asp:Label>
                                        <asp:TextBox ID="txtCountry" runat="server" CssClass="form-control" MaxLength="100" placeholder="Country" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer border-top">
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnSave" runat="server" Text="Save supplier" CssClass="btn btn-primary"
                                ValidationGroup="SupplierModal" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/suppliers-modal.js") %>"></script>

</asp:Content>