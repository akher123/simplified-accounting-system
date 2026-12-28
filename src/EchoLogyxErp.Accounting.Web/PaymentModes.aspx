<%@ Page Title="Payment modes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentModes.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.PaymentModes" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/payment-modes.css") %>" rel="stylesheet" />

<div class="payment-mode-page">
    <asp:UpdatePanel ID="upPaymentModes" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="payment-mode-page-header">
                <p class="payment-mode-eyebrow">Master setup</p>
                <h1 class="payment-mode-title">Payment modes</h1>
                <p class="payment-mode-lead">Define how payments are made (cash, cheque, bank, etc.) per company.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="payment-mode-toolbar d-flex flex-wrap align-items-end gap-3">
                <div class="flex-grow-1">
                    <asp:Label runat="server" AssociatedControlID="ddlFilterCompany" CssClass="form-label">Company</asp:Label>
                    <asp:DropDownList ID="ddlFilterCompany" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlFilterCompany_SelectedIndexChanged"
                        CausesValidation="false" />
                </div>
                <asp:Button ID="btnAdd" runat="server" Text="Add payment mode" CssClass="btn btn-primary"
                    OnClick="btnAdd_Click" CausesValidation="false" />
            </div>

            <div class="card payment-mode-card">
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvPaymentModes" runat="server"
                            CssClass="table table-striped table-hover align-middle"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="PaymentModeId"
                            OnRowCommand="gvPaymentModes_RowCommand" EmptyDataText="No payment modes found."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="ModeCode" HeaderText="Code" />
                                <asp:BoundField DataField="ModeName" HeaderText="Name" />
                                <asp:BoundField DataField="ShortName" HeaderText="Short name" />
                                <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-outline-secondary me-1"
                                            CommandName="EditPaymentMode" CommandArgument='<%# Eval("PaymentModeId") %>' Text="Edit"
                                            CausesValidation="false" />
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                            CommandName="DeletePaymentMode" CommandArgument='<%# Eval("PaymentModeId") %>' Text="Delete"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Delete this payment mode?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="paymentModeModal" tabindex="-1" aria-labelledby="paymentModeModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header payment-mode-modal-header">
                            <div>
                                <h5 class="modal-title mb-0" id="paymentModeModalLabel">
                                    <asp:Label ID="lblModalTitle" runat="server" Text="Add payment mode" />
                                </h5>
                                <asp:Label ID="lblModalSubtitle" runat="server" CssClass="payment-mode-modal-subtitle d-block"
                                    Text="Select company and enter mode details." />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfPaymentModeId" runat="server" Value="0" />

                            <asp:ValidationSummary ID="valSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="PaymentModeModal"
                                HeaderText="Please fix the following:" />

                            <div class="payment-mode-form-section">
                                <h6 class="payment-mode-section-title">Company</h6>
                                <div class="row g-3">
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="ddlModalCompany" CssClass="form-label">
                                            Company <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:DropDownList ID="ddlModalCompany" runat="server" CssClass="form-select" />
                                        <asp:RequiredFieldValidator ID="valModalCompany" runat="server" ControlToValidate="ddlModalCompany"
                                            ValidationGroup="PaymentModeModal" InitialValue=""
                                            CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Company is required." />
                                    </div>
                                </div>
                            </div>

                            <div class="payment-mode-form-section">
                                <h6 class="payment-mode-section-title">Details</h6>
                                <div class="row g-3">
                                    <div class="col-md-4">
                                        <asp:Label runat="server" AssociatedControlID="txtModeCode" CssClass="form-label">
                                            Mode code <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtModeCode" runat="server" CssClass="form-control" MaxLength="10" placeholder="e.g. CASH" />
                                        <asp:RequiredFieldValidator ID="valModeCode" runat="server" ControlToValidate="txtModeCode"
                                            ValidationGroup="PaymentModeModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Mode code is required." />
                                    </div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" AssociatedControlID="txtModeName" CssClass="form-label">
                                            Mode name <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtModeName" runat="server" CssClass="form-control" MaxLength="200" />
                                        <asp:RequiredFieldValidator ID="valModeName" runat="server" ControlToValidate="txtModeName"
                                            ValidationGroup="PaymentModeModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Mode name is required." />
                                    </div>
                                    <div class="col-md-6">
                                        <asp:Label runat="server" AssociatedControlID="txtShortName" CssClass="form-label">Short name</asp:Label>
                                        <asp:TextBox ID="txtShortName" runat="server" CssClass="form-control" MaxLength="100" />
                                    </div>
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtRemarks" CssClass="form-label">Remarks</asp:Label>
                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="500"
                                            TextMode="MultiLine" Rows="3" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer border-top">
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnSave" runat="server" Text="Save payment mode" CssClass="btn btn-primary"
                                ValidationGroup="PaymentModeModal" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/payment-modes-modal.js") %>"></script>

</asp:Content>