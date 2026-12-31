<%@ Page Title="Voucher approval" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VoucherApproval.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.VoucherApproval" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/material-receive.css") %>" rel="stylesheet" />
<link href="<%= ResolveUrl("~/Content/supplier-bill.css") %>" rel="stylesheet" />
<link href="<%= ResolveUrl("~/Content/voucher-posting.css") %>" rel="stylesheet" />

<div class="erp-page">
    <asp:UpdatePanel ID="upVoucherApproval" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="erp-page-header">
                <h1 class="erp-page-title">Voucher approval</h1>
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
                                <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-outline-secondary btn-sm"
                                    OnClick="btnRefresh_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvPending" runat="server"
                            CssClass="table table-striped table-hover align-middle table-sm"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="VoucherId"
                            OnRowCommand="gvPending_RowCommand" EmptyDataText="No vouchers pending approval."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="PostNo" HeaderText="Ref" />
                                <asp:BoundField DataField="VoucherNo" HeaderText="Voucher" />
                                <asp:BoundField DataField="TypeCode" HeaderText="Type" />
                                <asp:BoundField DataField="PostDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="TotalAmount" HeaderText="Amount" DataFormatString="{0:N2}" />
                                <asp:BoundField DataField="Description" HeaderText="Description" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="ReviewVoucher" CommandArgument='<%# Container.DataItemIndex %>'
                                            Text="Review" CssClass="btn btn-sm btn-outline-secondary" CausesValidation="false" />
                                        <asp:LinkButton runat="server" CommandName="ApproveVoucher" CommandArgument='<%# Eval("VoucherId") %>'
                                            Text="Approve" CssClass="btn btn-sm btn-success ms-1"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Approve this voucher?');" />
                                        <asp:LinkButton runat="server" CommandName="RejectVoucher" CommandArgument='<%# Eval("VoucherId") %>'
                                            Text="Reject" CssClass="btn btn-sm btn-outline-danger ms-1" CausesValidation="false" />
                                        <asp:HyperLink runat="server"
                                            NavigateUrl='<%# "~/VoucherReportPdf.aspx?voucherId=" + Eval("VoucherId") %>'
                                            Target="_blank"
                                            CssClass="btn btn-sm btn-outline-primary ms-1"
                                            Text="PDF" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="rejectReasonModal" tabindex="-1" aria-labelledby="rejectReasonModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header vp-modal-header py-2">
                            <h5 class="modal-title mb-0" id="rejectReasonModalLabel">Reject voucher</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfRejectVoucherId" runat="server" Value="0" />
                            <asp:ValidationSummary ID="valRejectSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="RejectReason"
                                HeaderText="Please fix the following:" />
                            <asp:Label ID="lblRejectSubtitle" runat="server" AssociatedControlID="txtRejectionReason" CssClass="form-label"
                                Text="Rejection reason (for the voucher clerk) *" />
                            <asp:TextBox ID="txtRejectionReason" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine" Rows="4"
                                MaxLength="500" placeholder="Describe what must be corrected." />
                            <asp:RequiredFieldValidator ID="valRejectionReason" runat="server" ControlToValidate="txtRejectionReason"
                                ValidationGroup="RejectReason" CssClass="text-danger small d-block" Display="Dynamic"
                                ErrorMessage="Rejection reason is required." />
                        </div>
                        <div class="modal-footer py-2">
                            <button type="button" class="btn btn-outline-secondary btn-sm" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnConfirmReject" runat="server" Text="Reject voucher" CssClass="btn btn-danger btn-sm"
                                ValidationGroup="RejectReason" OnClick="btnConfirmReject_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="voucherReviewModal" tabindex="-1" aria-labelledby="voucherReviewModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-xl modal-fullscreen-lg-down modal-dialog-scrollable vp-entry-dialog">
                    <div class="modal-content">
                        <div class="modal-header vp-modal-header py-2">
                            <div>
                                <h5 class="modal-title mb-0" id="voucherReviewModalLabel">
                                    <asp:Label ID="lblReviewTitle" runat="server" Text="Voucher review" />
                                </h5>
                                <asp:Label ID="lblReviewSubtitle" runat="server" CssClass="erp-modal-subtitle d-block" />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body py-2">
                            <div class="vp-entry-card">
                                <div class="vp-card-caption">Voucher header</div>
                                <div class="vp-entry-card-body">
                                    <div class="mb-2">
                                        <span class="form-label d-inline me-1">Status</span>
                                        <asp:Label ID="lblReviewStatus" runat="server" CssClass="vp-chip" />
                                    </div>
                                    <div class="row g-3">
                                        <div class="col-md-3 col-lg-2">
                                            <asp:Label runat="server" CssClass="form-label">Voucher ref</asp:Label>
                                            <div class="form-control vp-readonly py-2"><asp:Label ID="lblReviewPostNo" runat="server" /></div>
                                        </div>
                                        <div class="col-md-3 col-lg-2">
                                            <asp:Label runat="server" CssClass="form-label">Voucher no</asp:Label>
                                            <div class="form-control vp-readonly py-2"><asp:Label ID="lblReviewVoucherNo" runat="server" /></div>
                                        </div>
                                        <div class="col-md-3 col-lg-2">
                                            <asp:Label runat="server" CssClass="form-label">Date</asp:Label>
                                            <div class="form-control vp-readonly py-2"><asp:Label ID="lblReviewPostDate" runat="server" /></div>
                                        </div>
                                        <div class="col-md-3 col-lg-3">
                                            <asp:Label runat="server" CssClass="form-label">Voucher type</asp:Label>
                                            <div class="form-control vp-readonly py-2"><asp:Label ID="lblReviewType" runat="server" /></div>
                                        </div>
                                    </div>
                                    <div class="row g-3 mt-1">
                                        <asp:Panel ID="pnlReviewPayment" runat="server" Visible="false" CssClass="col-md-4">
                                            <asp:Label runat="server" CssClass="form-label">Payment</asp:Label>
                                            <div class="form-control vp-readonly py-2"><asp:Label ID="lblReviewPayInfo" runat="server" /></div>
                                        </asp:Panel>
                                        <asp:Panel ID="pnlReviewCheque" runat="server" Visible="false" CssClass="col-md-4">
                                            <asp:Label runat="server" CssClass="form-label">Cheque</asp:Label>
                                            <div class="form-control vp-readonly py-2"><asp:Label ID="lblReviewCheque" runat="server" /></div>
                                        </asp:Panel>
                                        <div class="col-md-4">
                                            <asp:Label runat="server" CssClass="form-label">Reference</asp:Label>
                                            <div class="form-control vp-readonly py-2"><asp:Label ID="lblReviewReferenceNo" runat="server" /></div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="vp-entry-card">
                                <div class="vp-card-caption">Journal lines</div>
                                <div class="vp-entry-card-body">
                                    <div class="table-responsive vp-lines-wrap">
                                        <asp:GridView ID="gvReviewLines" runat="server"
                                            CssClass="table table-sm table-striped table-hover align-middle mb-0 vp-grid"
                                            GridLines="None" AutoGenerateColumns="false" EmptyDataText="No lines."
                                            HeaderStyle-CssClass="table-light">
                                            <Columns>
                                                <asp:BoundField DataField="CostCenterName" HeaderText="Cost center" />
                                                <asp:TemplateField HeaderText="Account head">
                                                    <ItemTemplate>
                                                        <%# FormatAccountLine(Eval("AccountCode"), Eval("AccountName")) %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="BillNo" HeaderText="Bill no" />
                                                <asp:BoundField DataField="Description" HeaderText="Note" />
                                                <asp:BoundField DataField="DebitAmount" HeaderText="DR" DataFormatString="{0:N3}"
                                                    ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                                                <asp:BoundField DataField="CreditAmount" HeaderText="CR" DataFormatString="{0:N3}"
                                                    ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                            <div class="vp-entry-footer">
                                <div class="vp-narration">
                                    <span class="form-label d-block">Narration</span>
                                    <div class="form-control vp-readonly vp-narration-text">
                                        <asp:Label ID="lblReviewDescription" runat="server" />
                                    </div>
                                </div>
                                <div class="vp-balance-chips">
                                    <span class="vp-chip">Debit <asp:Label ID="lblReviewDebitTotal" runat="server" Text="0.000" /></span>
                                    <span class="vp-chip">Credit <asp:Label ID="lblReviewCreditTotal" runat="server" Text="0.000" /></span>
                                    <asp:Label ID="lblReviewBalanceStatus" runat="server" CssClass="vp-chip vp-balance-bad" Text="Out of balance" Visible="false" />
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer sb-review-footer py-2">
                            <asp:HiddenField ID="hfReviewVoucherId" runat="server" Value="0" />
                            <button type="button" class="btn btn-outline-secondary btn-sm" data-bs-dismiss="modal">Close</button>
                            <div class="sb-review-actions">
                                <asp:HyperLink ID="hlReviewPdf" runat="server" Target="_blank" CssClass="btn btn-outline-primary btn-sm"
                                    Text="PDF" />
                                <asp:Button ID="btnReviewReject" runat="server" Text="Reject" CssClass="btn btn-outline-danger btn-sm"
                                    OnClick="btnReviewReject_Click" CausesValidation="false" />
                                <asp:Button ID="btnReviewApprove" runat="server" Text="Approve" CssClass="btn btn-success btn-sm"
                                    OnClick="btnReviewApprove_Click" CausesValidation="false"
                                    OnClientClick="return confirm('Approve this voucher?');" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/voucher-approval-modal.js") %>"></script>

</asp:Content>