<%@ Page Title="Currencies" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Currencies.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.Currencies" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/currencies.css") %>" rel="stylesheet" />

<div class="currency-page">
    <asp:UpdatePanel ID="upCurrencies" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="currency-page-header">
                <p class="currency-eyebrow">Master setup</p>
                <h1 class="currency-title">Currencies</h1>
                <p class="currency-lead">Maintain currency codes and exchange rates per company.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="currency-toolbar d-flex flex-wrap align-items-end gap-3">
                <div class="flex-grow-1">
                    <asp:Label runat="server" AssociatedControlID="ddlFilterCompany" CssClass="form-label">Company</asp:Label>
                    <asp:DropDownList ID="ddlFilterCompany" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlFilterCompany_SelectedIndexChanged"
                        CausesValidation="false" />
                </div>
                <asp:Button ID="btnAdd" runat="server" Text="Add currency" CssClass="btn btn-primary"
                    OnClick="btnAdd_Click" CausesValidation="false" />
            </div>

            <div class="card currency-card">
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvCurrencies" runat="server"
                            CssClass="table table-striped table-hover align-middle"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="CurrencyId"
                            OnRowCommand="gvCurrencies_RowCommand" EmptyDataText="No currencies found."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="CurrencyCode" HeaderText="Code" />
                                <asp:BoundField DataField="CurrencyName" HeaderText="Name" />
                                <asp:BoundField DataField="ExchangeRate" HeaderText="Exchange rate" DataFormatString="{0:N6}" />
                                <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-outline-secondary me-1"
                                            CommandName="EditCurrency" CommandArgument='<%# Eval("CurrencyId") %>' Text="Edit"
                                            CausesValidation="false" />
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                            CommandName="DeleteCurrency" CommandArgument='<%# Eval("CurrencyId") %>' Text="Delete"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Delete this currency?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="currencyModal" tabindex="-1" aria-labelledby="currencyModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header currency-modal-header">
                            <div>
                                <h5 class="modal-title mb-0" id="currencyModalLabel">
                                    <asp:Label ID="lblModalTitle" runat="server" Text="Add currency" />
                                </h5>
                                <asp:Label ID="lblModalSubtitle" runat="server" CssClass="currency-modal-subtitle d-block"
                                    Text="Select company and enter currency details." />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfCurrencyId" runat="server" Value="0" />

                            <asp:ValidationSummary ID="valSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="CurrencyModal"
                                HeaderText="Please fix the following:" />

                            <div class="currency-form-section">
                                <h6 class="currency-section-title">Company</h6>
                                <div class="row g-3">
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="ddlModalCompany" CssClass="form-label">
                                            Company <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:DropDownList ID="ddlModalCompany" runat="server" CssClass="form-select" />
                                        <asp:RequiredFieldValidator ID="valModalCompany" runat="server" ControlToValidate="ddlModalCompany"
                                            ValidationGroup="CurrencyModal" InitialValue=""
                                            CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Company is required." />
                                    </div>
                                </div>
                            </div>

                            <div class="currency-form-section">
                                <h6 class="currency-section-title">Details</h6>
                                <div class="row g-3">
                                    <div class="col-md-4">
                                        <asp:Label runat="server" AssociatedControlID="txtCurrencyCode" CssClass="form-label">
                                            Currency code <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtCurrencyCode" runat="server" CssClass="form-control" MaxLength="40" placeholder="e.g. USD" />
                                        <asp:RequiredFieldValidator ID="valCurrencyCode" runat="server" ControlToValidate="txtCurrencyCode"
                                            ValidationGroup="CurrencyModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Currency code is required." />
                                    </div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" AssociatedControlID="txtCurrencyName" CssClass="form-label">
                                            Currency name <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtCurrencyName" runat="server" CssClass="form-control" MaxLength="200" />
                                        <asp:RequiredFieldValidator ID="valCurrencyName" runat="server" ControlToValidate="txtCurrencyName"
                                            ValidationGroup="CurrencyModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Currency name is required." />
                                    </div>
                                    <div class="col-md-4">
                                        <asp:Label runat="server" AssociatedControlID="txtExchangeRate" CssClass="form-label">
                                            Exchange rate <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtExchangeRate" runat="server" CssClass="form-control" placeholder="e.g. 1.000000" />
                                        <asp:RequiredFieldValidator ID="valExchangeRateRequired" runat="server" ControlToValidate="txtExchangeRate"
                                            ValidationGroup="CurrencyModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Exchange rate is required." />
                                        <asp:CompareValidator ID="valExchangeRatePositive" runat="server" ControlToValidate="txtExchangeRate"
                                            ValidationGroup="CurrencyModal" Operator="GreaterThan" Type="Double" ValueToCompare="0"
                                            CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Exchange rate must be greater than zero." />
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
                            <asp:Button ID="btnSave" runat="server" Text="Save currency" CssClass="btn btn-primary"
                                ValidationGroup="CurrencyModal" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/currencies-modal.js") %>"></script>

</asp:Content>