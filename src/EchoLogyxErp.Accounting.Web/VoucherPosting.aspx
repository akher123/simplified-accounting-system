<%@ Page Title="Voucher posting" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VoucherPosting.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.VoucherPosting" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/voucher-posting.css") %>" rel="stylesheet" />

<div class="erp-page">
    <asp:UpdatePanel ID="upVoucherPosting" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="erp-page-header">
                <h1 class="erp-page-title">Voucher posting</h1>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="card">
                <div class="card-body">
                    <div class="row g-2 mb-3 align-items-end">
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtSearchPostNo" CssClass="form-label">Ref no</asp:Label>
                            <asp:TextBox ID="txtSearchPostNo" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtSearchVoucherNo" CssClass="form-label">Voucher no</asp:Label>
                            <asp:TextBox ID="txtSearchVoucherNo" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtSearchDate" CssClass="form-label">Date</asp:Label>
                            <asp:TextBox ID="txtSearchDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                        </div>
                        <div class="col-md-auto">
                            <asp:Label runat="server" CssClass="form-label d-block" Text="&#160;" />
                            <div class="erp-search-actions flex-nowrap">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm erp-btn-search"
                                    OnClick="btnSearch_Click" CausesValidation="false" />
                                <asp:Button ID="btnNewVoucher" runat="server" Text="New voucher" CssClass="btn btn-primary btn-sm"
                                    OnClick="btnNewVoucher_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                    <div class="vp-list-grid">
                    <div class="table-responsive">
                        <asp:GridView ID="gvVouchers" runat="server"
                            CssClass="table table-striped table-hover align-middle table-sm"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="VoucherId"
                            AllowPaging="true" PageSize="20"
                            OnPageIndexChanging="gvVouchers_PageIndexChanging"
                            OnRowCommand="gvVouchers_RowCommand" EmptyDataText="No vouchers found."
                            HeaderStyle-CssClass="table-light">
                            <PagerSettings Mode="NumericFirstLast" PageButtonCount="5"
                                FirstPageText="First" LastPageText="Last" PreviousPageText="Previous" NextPageText="Next" />
                            <PagerStyle CssClass="vp-grid-pager" HorizontalAlign="Right" />
                            <Columns>
                                <asp:BoundField DataField="PostNo" HeaderText="Ref" />
                                <asp:BoundField DataField="VoucherNo" HeaderText="Voucher" />
                                <asp:BoundField DataField="TypeCode" HeaderText="Type" />
                                <asp:BoundField DataField="PostDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="TotalAmount" HeaderText="Amount" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="VoucherStatus" HeaderText="Status" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="EditVoucher" CommandArgument='<%# Eval("VoucherId") %>' Text="Open" CssClass="btn btn-sm btn-outline-primary" CausesValidation="false" />
                                        <asp:HyperLink runat="server"
                                            NavigateUrl='<%# "~/VoucherReportPdf.aspx?voucherId=" + Eval("VoucherId") %>'
                                            Target="_blank"
                                            CssClass="btn btn-sm btn-outline-secondary ms-1"
                                            Text="PDF" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="voucherEntryModal" tabindex="-1" aria-labelledby="voucherEntryModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-xl modal-fullscreen-lg-down modal-dialog-scrollable vp-entry-dialog">
                    <div class="modal-content">
                        <div class="modal-header vp-modal-header">
                            <h5 class="modal-title mb-0" id="voucherEntryModalLabel">
                                <asp:Label ID="lblModalTitle" runat="server" Text="Voucher Entry" />
                            </h5>
                            <asp:Label ID="lblModalSubtitle" runat="server" CssClass="d-none" />
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfVoucherId" runat="server" Value="0" />
                            <asp:HiddenField ID="hfEditTempLineId" runat="server" Value="0" />
                            <asp:HiddenField ID="hfBillReferenceNo" runat="server" />
                            <asp:HiddenField ID="hfBillDetailNo" runat="server" />
                            <asp:HiddenField ID="hfBillKey" runat="server" />

                            <asp:ValidationSummary ID="valSummary" runat="server" DisplayMode="List"
                                CssClass="alert alert-danger" ValidationGroup="VoucherEntry" HeaderText="Please fix the following:" />

                            <div class="vp-entry-card">
                                <div class="vp-card-caption">Voucher Header</div>
                                <div class="vp-entry-card-body">
                                    <asp:Panel ID="pnlWorkflowStatus" runat="server" Visible="false" CssClass="alert alert-secondary py-2 mb-3">
                                        <span class="me-2"><strong>Status:</strong> <asp:Label ID="lblVoucherStatus" runat="server" CssClass="vp-chip" /></span>
                                        <asp:Label ID="lblRejectionReason" runat="server" Visible="false" CssClass="text-danger" />
                                    </asp:Panel>
                                    <div class="row g-3">
                                        <div class="col-md-3 col-lg-2">
                                            <asp:Label runat="server" AssociatedControlID="txtPostNo" CssClass="form-label">Voucher ref</asp:Label>
                                            <asp:TextBox ID="txtPostNo" runat="server" CssClass="form-control vp-readonly" ReadOnly="true" />
                                        </div>
                                        <div class="col-md-3 col-lg-2">
                                            <asp:Label runat="server" AssociatedControlID="txtVoucherNo" CssClass="form-label">Voucher no</asp:Label>
                                            <asp:TextBox ID="txtVoucherNo" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator ID="valVoucherNo" runat="server" ControlToValidate="txtVoucherNo"
                                                ValidationGroup="VoucherEntry" CssClass="text-danger small d-block" Display="Dynamic"
                                                ErrorMessage="Voucher number is required." />
                                        </div>
                                        <div class="col-md-3 col-lg-2">
                                            <asp:Label runat="server" AssociatedControlID="txtPostDate" CssClass="form-label">Date</asp:Label>
                                            <asp:TextBox ID="txtPostDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                        <div class="col-md-3 col-lg-3">
                                            <asp:Label runat="server" AssociatedControlID="ddlVoucherType" CssClass="form-label">Voucher type</asp:Label>
                                            <asp:DropDownList ID="ddlVoucherType" runat="server" CssClass="form-select"
                                                AutoPostBack="true" OnSelectedIndexChanged="ddlVoucherType_SelectedIndexChanged" CausesValidation="false" />
                                        </div>
                                        <asp:Panel ID="pnlPaymentMode" runat="server" Visible="false" CssClass="col-md-3 col-lg-3">
                                            <asp:Label runat="server" AssociatedControlID="ddlPaymentMode" CssClass="form-label">Pay mode</asp:Label>
                                            <asp:DropDownList ID="ddlPaymentMode" runat="server" CssClass="form-select" />
                                        </asp:Panel>
                                    </div>
                                    <asp:Panel ID="pnlCheque" runat="server" Visible="false" CssClass="row g-3 mt-1">
                                        <div class="col-md-3">
                                            <asp:Label runat="server" AssociatedControlID="txtChequeNo" CssClass="form-label">Cheque no</asp:Label>
                                            <asp:TextBox ID="txtChequeNo" runat="server" CssClass="form-control" />
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label runat="server" AssociatedControlID="txtChequeDate" CssClass="form-label">Cheque date</asp:Label>
                                            <asp:TextBox ID="txtChequeDate" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label runat="server" AssociatedControlID="ddlPayType" CssClass="form-label">Pay type</asp:Label>
                                            <asp:DropDownList ID="ddlPayType" runat="server" CssClass="form-select">
                                                <asp:ListItem Text="AC/PAY" Value="A" Selected="True" />
                                                <asp:ListItem Text="CASH" Value="C" />
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label runat="server" AssociatedControlID="txtAccountName" CssClass="form-label">A/C name</asp:Label>
                                            <asp:TextBox ID="txtAccountName" runat="server" CssClass="form-control" />
                                        </div>
                                    </asp:Panel>
                                    <details class="vp-more-header mt-2">
                                        <summary class="small text-muted">More header fields</summary>
                                        <div class="row g-3 mt-1">
                                            <div class="col-md-4">
                                                <asp:Label runat="server" AssociatedControlID="txtReferenceNo" CssClass="form-label">Reference</asp:Label>
                                                <asp:TextBox ID="txtReferenceNo" runat="server" CssClass="form-control" />
                                            </div>
                                            <div class="col-md-4">
                                                <asp:Label runat="server" AssociatedControlID="txtDinNo" CssClass="form-label">DIN</asp:Label>
                                                <asp:TextBox ID="txtDinNo" runat="server" CssClass="form-control" />
                                            </div>
                                        </div>
                                    </details>
                                </div>
                            </div>

                            <div class="vp-entry-card">
                                <div class="vp-card-caption">Line Entry</div>
                                <div class="vp-entry-card-body">
                                    <div class="row g-3 align-items-end">
                                        <div class="col-lg-4">
                                            <asp:Label runat="server" AssociatedControlID="ddlAccount" CssClass="form-label">Account head</asp:Label>
                                            <asp:DropDownList ID="ddlAccount" runat="server" CssClass="form-select" />
                                        </div>
                                        <asp:Panel ID="pnlSelectBill" runat="server" Visible="false" CssClass="col-lg-2">
                                            <asp:Label CssClass="form-label d-block">&nbsp;</asp:Label>
                                            <asp:Button ID="btnLoadPendingBills" runat="server" Text="Select Bill" CssClass="btn btn-primary w-100"
                                                OnClick="btnLoadPendingBills_Click" CausesValidation="false" />
                                        </asp:Panel>
                                        <asp:Panel ID="pnlBillPaymentFields" runat="server" Visible="false" CssClass="col-lg-2">
                                            <asp:Label runat="server" AssociatedControlID="txtBillNo" CssClass="form-label">Bill no</asp:Label>
                                            <asp:TextBox ID="txtBillNo" runat="server" CssClass="form-control vp-readonly" ReadOnly="true" placeholder="Bill no" />
                                        </asp:Panel>
                                        <asp:Panel ID="pnlBillNoManual" runat="server" Visible="false" CssClass="col-lg-2">
                                            <asp:Label runat="server" AssociatedControlID="txtBillNoManual" CssClass="form-label">Bill no</asp:Label>
                                            <asp:TextBox ID="txtBillNoManual" runat="server" CssClass="form-control" placeholder="Bill no" />
                                        </asp:Panel>
                                        <asp:Panel ID="pnlBillAmount" runat="server" Visible="false" CssClass="col-lg-2">
                                            <asp:Label runat="server" AssociatedControlID="txtBillAmount" CssClass="form-label">Bill amount</asp:Label>
                                            <asp:TextBox ID="txtBillAmount" runat="server" CssClass="form-control vp-readonly" ReadOnly="true" Text="0" />
                                        </asp:Panel>
                                    </div>
                                    <div class="row g-3 mt-1 align-items-end">
                                        <div class="col-lg-3">
                                            <asp:Label runat="server" AssociatedControlID="txtLineDescription" CssClass="form-label">Note</asp:Label>
                                            <asp:TextBox ID="txtLineDescription" runat="server" CssClass="form-control" placeholder="Note" />
                                        </div>
                                        <div class="col-lg-3">
                                            <asp:Label runat="server" AssociatedControlID="ddlCostCenter" CssClass="form-label vp-required">Cost center</asp:Label>
                                            <asp:DropDownList ID="ddlCostCenter" runat="server" CssClass="form-select" />
                                        </div>
                                        <div class="col-lg-2">
                                            <asp:Label runat="server" AssociatedControlID="ddlCurrency" CssClass="form-label vp-required">Currency</asp:Label>
                                            <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="form-select"
                                                AutoPostBack="true" OnSelectedIndexChanged="ddlCurrency_SelectedIndexChanged" CausesValidation="false" />
                                        </div>
                                        <div class="col-lg-1">
                                            <asp:Label runat="server" AssociatedControlID="txtExchangeRate" CssClass="form-label">Rate</asp:Label>
                                            <asp:TextBox ID="txtExchangeRate" runat="server" CssClass="form-control vp-line-rate" Text="1" />
                                        </div>
                                        <div class="col-lg-1">
                                            <asp:Label runat="server" AssociatedControlID="txtLineValue" CssClass="form-label">Value</asp:Label>
                                            <asp:TextBox ID="txtLineValue" runat="server" CssClass="form-control vp-readonly vp-line-value" ReadOnly="true" Text="0" />
                                        </div>
                                        <div class="col-lg-1">
                                            <asp:Label runat="server" AssociatedControlID="txtDebit" CssClass="form-label">Debit</asp:Label>
                                            <asp:TextBox ID="txtDebit" runat="server" CssClass="form-control vp-line-debit" />
                                        </div>
                                        <div class="col-lg-1">
                                            <asp:Label runat="server" AssociatedControlID="txtCredit" CssClass="form-label">Credit</asp:Label>
                                            <asp:TextBox ID="txtCredit" runat="server" CssClass="form-control vp-line-credit" />
                                        </div>
                                    </div>
                                    <asp:Panel ID="pnlBillFields" runat="server" Visible="false" CssClass="d-none" />
                                    <div class="mt-2">
                                        <asp:Button ID="btnAddLine" runat="server" Text="Add / update line" CssClass="btn btn-sm btn-outline-primary"
                                            OnClick="btnAddLine_Click" CausesValidation="false" />
                                        <asp:Button ID="btnCancelLineEdit" runat="server" Text="Cancel line edit" CssClass="btn btn-sm btn-link"
                                            OnClick="btnCancelLineEdit_Click" CausesValidation="false" Visible="false" />
                                    </div>

                                    <div class="table-responsive mt-3 vp-lines-wrap">
                                        <asp:GridView ID="gvTempLines" runat="server" CssClass="table table-sm table-striped table-hover align-middle mb-0 vp-grid"
                                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="VoucherTempLineId"
                                            OnRowCommand="gvTempLines_RowCommand" EmptyDataText="No lines yet.">
                                            <Columns>
                                                <asp:BoundField DataField="CostCenterName" HeaderText="Cost Center" />
                                                <asp:BoundField DataField="AccountName" HeaderText="Account Head" />
                                                <asp:BoundField DataField="BillNo" HeaderText="Bill No" />
                                                <asp:BoundField DataField="Description" HeaderText="Note" />
                                                <asp:BoundField DataField="DebitAmount" HeaderText="DR" DataFormatString="{0:N3}" />
                                                <asp:BoundField DataField="CreditAmount" HeaderText="CR" DataFormatString="{0:N3}" />
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" CommandName="EditLine" CommandArgument='<%# Container.DataItemIndex %>' Text="Edit" CausesValidation="false" />
                                                        <asp:LinkButton runat="server" CommandName="DeleteLine" CommandArgument='<%# Container.DataItemIndex %>' Text="Delete" CausesValidation="false" CssClass="ms-2 text-danger" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                            <div class="vp-entry-footer">
                                <div class="vp-narration">
                                    <asp:Label runat="server" AssociatedControlID="txtDescription" CssClass="form-label">Narration</asp:Label>
                                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                                </div>
                                <div class="vp-balance-chips">
                                    <span class="vp-chip">Debit <asp:Label ID="lblDebitTotal" runat="server" Text="0.000" /></span>
                                    <span class="vp-chip">Credit <asp:Label ID="lblCreditTotal" runat="server" Text="0.000" /></span>
                                    <asp:Label ID="lblBalanceStatus" runat="server" CssClass="vp-chip vp-balance-bad" Text="Out of balance" />
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer border-top flex-wrap justify-content-between">
                            <asp:Button ID="btnDeleteVoucher" runat="server" Text="Delete" CssClass="btn btn-sm btn-outline-danger"
                                OnClick="btnDeleteVoucher_Click" CausesValidation="false" OnClientClick="return confirm('Delete this voucher?');" />
                            <div class="d-flex flex-wrap gap-2">
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                <asp:Button ID="btnNew" runat="server" Text="New" CssClass="btn btn-warning"
                                    OnClick="btnNew_Click" CausesValidation="false" />
                                <asp:Button ID="btnSaveVoucher" runat="server" Text="Save" CssClass="btn btn-primary"
                                    ValidationGroup="VoucherEntry" OnClick="btnSaveVoucher_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="pendingBillsModal" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog modal-lg modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">Pending bill voucher summary</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body p-0">
                            <asp:GridView ID="gvPendingBills" runat="server" CssClass="table table-sm table-hover mb-0"
                                GridLines="None" AutoGenerateColumns="false" DataKeyNames="BillKey"
                                OnRowCommand="gvPendingBills_RowCommand" EmptyDataText="No pending bills for this account.">
                                <Columns>
                                    <asp:BoundField DataField="BillReferenceNo" HeaderText="Ref no" />
                                    <asp:BoundField DataField="BillNo" HeaderText="Bill no" />
                                    <asp:BoundField DataField="PostDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                                    <asp:BoundField DataField="FinalAmount" HeaderText="Balance" DataFormatString="{0:N3}" />
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" CommandName="SelectBill" CommandArgument='<%# Container.DataItemIndex %>' Text="Select" CausesValidation="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnClosePending" runat="server" Text="Close" CssClass="btn btn-secondary"
                                OnClick="btnClosePending_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/voucher-posting-modal.js") %>"></script>
<script src="<%= ResolveUrl("~/Scripts/js/voucher-posting.js") %>"></script>

</asp:Content>