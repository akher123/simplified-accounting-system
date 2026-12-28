<%@ Page Title="Voucher types" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VoucherTypes.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.VoucherTypes" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/voucher-types.css") %>" rel="stylesheet" />

<div class="voucher-type-page">
    <asp:UpdatePanel ID="upVoucherTypes" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="voucher-type-page-header">
                <p class="voucher-type-eyebrow">Master setup</p>
                <h1 class="voucher-type-title">Voucher types</h1>
                <p class="voucher-type-lead">Define voucher categories used in accounting entries.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="voucher-type-toolbar d-flex flex-wrap align-items-center gap-3">
                <asp:Button ID="btnAdd" runat="server" Text="Add voucher type" CssClass="btn btn-primary ms-auto"
                    OnClick="btnAdd_Click" CausesValidation="false" />
            </div>

            <div class="card voucher-type-card">
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvVoucherTypes" runat="server"
                            CssClass="table table-striped table-hover align-middle"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="VoucherTypeId"
                            OnRowCommand="gvVoucherTypes_RowCommand" EmptyDataText="No voucher types found."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="TypeCode" HeaderText="Code" />
                                <asp:BoundField DataField="TypeName" HeaderText="Name" />
                                <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-outline-secondary me-1"
                                            CommandName="EditVoucherType" CommandArgument='<%# Eval("VoucherTypeId") %>' Text="Edit"
                                            CausesValidation="false" />
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                            CommandName="DeleteVoucherType" CommandArgument='<%# Eval("VoucherTypeId") %>' Text="Delete"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Delete this voucher type?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="voucherTypeModal" tabindex="-1" aria-labelledby="voucherTypeModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header voucher-type-modal-header">
                            <div>
                                <h5 class="modal-title mb-0" id="voucherTypeModalLabel">
                                    <asp:Label ID="lblModalTitle" runat="server" Text="Add voucher type" />
                                </h5>
                                <asp:Label ID="lblModalSubtitle" runat="server" CssClass="voucher-type-modal-subtitle d-block"
                                    Text="Enter type code, name, and optional remarks." />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfVoucherTypeId" runat="server" Value="0" />

                            <asp:ValidationSummary ID="valSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="VoucherTypeModal"
                                HeaderText="Please fix the following:" />

                            <div class="voucher-type-form-section">
                                <h6 class="voucher-type-section-title">Identity</h6>
                                <div class="row g-3">
                                    <div class="col-md-4">
                                        <asp:Label runat="server" AssociatedControlID="txtTypeCode" CssClass="form-label">
                                            Type code <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtTypeCode" runat="server" CssClass="form-control" MaxLength="10"
                                            placeholder="e.g. PV" />
                                        <asp:RequiredFieldValidator ID="valTypeCode" runat="server" ControlToValidate="txtTypeCode"
                                            ValidationGroup="VoucherTypeModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Type code is required." />
                                    </div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" AssociatedControlID="txtTypeName" CssClass="form-label">
                                            Type name <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtTypeName" runat="server" CssClass="form-control" MaxLength="200"
                                            placeholder="e.g. Payment voucher" />
                                        <asp:RequiredFieldValidator ID="valTypeName" runat="server" ControlToValidate="txtTypeName"
                                            ValidationGroup="VoucherTypeModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Type name is required." />
                                    </div>
                                </div>
                            </div>

                            <div class="voucher-type-form-section">
                                <h6 class="voucher-type-section-title">Details</h6>
                                <div class="row g-3">
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtRemarks" CssClass="form-label">Remarks</asp:Label>
                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="100"
                                            TextMode="MultiLine" Rows="3" placeholder="Optional notes" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer border-top">
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnSave" runat="server" Text="Save voucher type" CssClass="btn btn-primary"
                                ValidationGroup="VoucherTypeModal" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/voucher-types-modal.js") %>"></script>

</asp:Content>