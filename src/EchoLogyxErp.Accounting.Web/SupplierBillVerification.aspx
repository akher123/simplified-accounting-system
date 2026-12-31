<%@ Page Title="Bill verification" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SupplierBillVerification.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.SupplierBillVerification" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/material-receive.css") %>" rel="stylesheet" />
<link href="<%= ResolveUrl("~/Content/supplier-bill.css") %>" rel="stylesheet" />
<link href="<%= ResolveUrl("~/Content/voucher-posting.css") %>" rel="stylesheet" />

<div class="erp-page">
    <asp:UpdatePanel ID="upVerification" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="erp-page-header">
                <h1 class="erp-page-title">Bill verification</h1>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="card">
                <div class="card-body">
                    <div class="row g-2 mb-3 align-items-end">
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtSearchBillNo" CssClass="form-label">Bill no</asp:Label>
                            <asp:TextBox ID="txtSearchBillNo" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtSearchDate" CssClass="form-label">Bill date</asp:Label>
                            <asp:TextBox ID="txtSearchDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                        </div>
                        <div class="col-md-auto">
                            <asp:Label runat="server" CssClass="form-label d-block" Text="&#160;" />
                            <div class="erp-search-actions flex-nowrap">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm erp-btn-search"
                                    OnClick="btnSearch_Click" CausesValidation="false" />
                                <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-outline-secondary btn-sm"
                                    OnClick="btnRefresh_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvPending" runat="server"
                            CssClass="table table-striped table-hover align-middle table-sm"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="SupplierBillId"
                            OnRowCommand="gvPending_RowCommand" EmptyDataText="No bills awaiting verification."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="SupplierBillNo" HeaderText="Bill no" />
                                <asp:BoundField DataField="SupplierName" HeaderText="Supplier" />
                                <asp:BoundField DataField="BillDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="TotalAmount" HeaderText="Amount" DataFormatString="{0:N3}" ItemStyle-CssClass="text-end" />
                                <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="ReviewBill" CommandArgument='<%# Container.DataItemIndex %>'
                                            Text="Review" CssClass="btn btn-sm btn-outline-primary" CausesValidation="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="supplierBillReasonModal" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header vp-modal-header py-2">
                            <h5 class="modal-title mb-0">
                                <asp:Label ID="lblReasonModalTitle" runat="server" Text="Bill action" />
                            </h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfReasonBillId" runat="server" Value="0" />
                            <asp:HiddenField ID="hfReasonAction" runat="server" Value="" />
                            <asp:ValidationSummary ID="valReasonSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="BillReason"
                                HeaderText="Please fix the following:" />
                            <asp:Label ID="lblReasonPrompt" runat="server" AssociatedControlID="txtReason" CssClass="form-label" />
                            <asp:TextBox ID="txtReason" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine" Rows="4" MaxLength="500" />
                            <asp:RequiredFieldValidator ID="valReasonRequired" runat="server" ControlToValidate="txtReason"
                                ValidationGroup="BillReason" CssClass="text-danger small d-block" Display="Dynamic"
                                ErrorMessage="Reason is required for rejection." />
                        </div>
                        <div class="modal-footer py-2">
                            <button type="button" class="btn btn-outline-secondary btn-sm" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnConfirmReason" runat="server" Text="Confirm" CssClass="btn btn-primary btn-sm"
                                ValidationGroup="BillReason" OnClick="btnConfirmReason_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="supplierBillReviewModal" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog modal-xl modal-fullscreen-lg-down modal-dialog-scrollable sb-entry-dialog">
                    <div class="modal-content">
                        <div class="modal-header vp-modal-header py-2">
                            <div>
                                <h5 class="modal-title mb-0">
                                    <asp:Label ID="lblReviewTitle" runat="server" Text="Supplier bill review" />
                                </h5>
                                <asp:Label ID="lblReviewSubtitle" runat="server" CssClass="erp-modal-subtitle d-block" />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body py-2">
                            <div class="row g-2 mr-entry-split">
                                <div class="col-lg-4">
                                    <div class="mr-master-card">
                                        <div class="mr-card-caption">Bill summary</div>
                                        <div class="mr-card-body">
                                            <dl class="sb-review-dl mb-0">
                                                <dt>Bill no</dt>
                                                <dd><asp:Label ID="lblReviewBillNo" runat="server" /></dd>
                                                <dt>Status</dt>
                                                <dd><asp:Label ID="lblReviewStatus" runat="server" CssClass="vp-chip" /></dd>
                                                <dt>Bill date</dt>
                                                <dd><asp:Label ID="lblReviewBillDate" runat="server" /></dd>
                                                <dt>Total amount</dt>
                                                <dd class="sb-review-total"><asp:Label ID="lblReviewTotal" runat="server" /></dd>
                                                <dt>Store (GL)</dt>
                                                <dd><asp:Label ID="lblReviewStoreSummary" runat="server" CssClass="sb-review-store-summary" /></dd>
                                                <dt>Remarks</dt>
                                                <dd><asp:Label ID="lblReviewRemarks" runat="server" CssClass="sb-review-remarks" /></dd>
                                            </dl>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-8">
                                    <div class="mr-lines-card">
                                        <div class="mr-card-caption">Linked receipts (MRR)</div>
                                        <div class="mr-card-body sb-review-lines-wrap">
                                            <div class="table-responsive">
                                                <asp:GridView ID="gvReviewLines" runat="server"
                                                    CssClass="table table-sm table-striped table-hover align-middle mb-0 sb-review-lines"
                                                    GridLines="None" AutoGenerateColumns="false" EmptyDataText="No MRR lines."
                                                    HeaderStyle-CssClass="table-light">
                                                    <Columns>
                                                        <asp:BoundField DataField="MRRNo" HeaderText="MRR" />
                                                        <asp:TemplateField HeaderText="Receive">
                                                            <ItemTemplate>
                                                                <div class="sb-review-cell-stack">
                                                                    <span><%# Eval("ReceiveNo") %></span>
                                                                    <span class="sb-review-cell-muted"><%# Eval("ReceiveDate", "{0:yyyy-MM-dd}") %></span>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Invoice">
                                                            <ItemTemplate>
                                                                <div class="sb-review-cell-stack">
                                                                    <span><%# Eval("InvoiceNo") ?? "-" %></span>
                                                                    <span class="sb-review-cell-muted"><%# Eval("InvoiceDate", "{0:yyyy-MM-dd}") %></span>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Store (GL)">
                                                            <ItemTemplate>
                                                                <div class="sb-review-cell-stack">
                                                                    <span><%# FormatStoreLine(Eval("AccountCode"), Eval("AccountName")) %></span>
                                                                    <span class="sb-review-cell-muted">Account ID: <%# Eval("AccountId") %></span>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="PoNo" HeaderText="PO" />
                                                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N3}"
                                                            ItemStyle-CssClass="text-end fw-semibold" HeaderStyle-CssClass="text-end" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="mr-lines-card mt-2">
                                <div class="mr-card-caption">Proposed journal (BV)</div>
                                <div class="mr-card-body">
                                    <p class="small text-muted mb-2">Accept creates this voucher as <strong>Submitted</strong> for senior approval; GL posts after voucher approval.</p>
                                    <div class="table-responsive sb-review-lines-wrap">
                                        <asp:GridView ID="gvJournalPreview" runat="server"
                                            CssClass="table table-sm table-striped align-middle mb-0"
                                            GridLines="None" AutoGenerateColumns="false" EmptyDataText="Journal preview unavailable."
                                            HeaderStyle-CssClass="table-light">
                                            <Columns>
                                                <asp:BoundField DataField="LineType" HeaderText="Type" />
                                                <asp:TemplateField HeaderText="Account">
                                                    <ItemTemplate>
                                                        <%# FormatStoreLine(Eval("AccountCode"), Eval("AccountName")) %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="DebitAmount" HeaderText="Debit" DataFormatString="{0:N2}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                                                <asp:BoundField DataField="CreditAmount" HeaderText="Credit" DataFormatString="{0:N2}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                                                <asp:BoundField DataField="BillNo" HeaderText="Bill no" />
                                                <asp:BoundField DataField="BillDate" HeaderText="Bill date" DataFormatString="{0:yyyy-MM-dd}" />
                                                <asp:BoundField DataField="SupplierBillDetailId" HeaderText="Detail id" />
                                                <asp:BoundField DataField="LineDescription" HeaderText="Description" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="sb-journal-totals d-flex justify-content-end vp-balance-chips">
                                        <span class="vp-chip">Debit <asp:Label ID="lblJournalDebitTotal" runat="server" Text="0.00" /></span>
                                        <span class="vp-chip">Credit <asp:Label ID="lblJournalCreditTotal" runat="server" Text="0.00" /></span>
                                        <asp:Label ID="lblJournalBalanceStatus" runat="server" CssClass="vp-chip vp-balance-bad" Text="Out of balance" Visible="false" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer sb-review-footer py-2">
                            <asp:HiddenField ID="hfReviewBillId" runat="server" Value="0" />
                            <button type="button" class="btn btn-outline-secondary btn-sm" data-bs-dismiss="modal">Close</button>
                            <div class="sb-review-actions">
                                <asp:Button ID="btnReviewReturn" runat="server" Text="Return" CssClass="btn btn-outline-secondary btn-sm"
                                    OnClick="btnReviewReturn_Click" CausesValidation="false" ToolTip="Return for correction" />
                                <asp:Button ID="btnReviewReject" runat="server" Text="Reject" CssClass="btn btn-outline-danger btn-sm"
                                    OnClick="btnReviewReject_Click" CausesValidation="false" />
                                <asp:Button ID="btnReviewAccept" runat="server" Text="Accept" CssClass="btn btn-success btn-sm"
                                    OnClick="btnReviewAccept_Click" CausesValidation="false"
                                    OnClientClick="return confirm('Accept and create BV voucher for senior approval?');" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/supplier-bill-verification-modal.js") %>"></script>

</asp:Content>