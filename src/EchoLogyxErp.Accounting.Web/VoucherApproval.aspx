<%@ Page Title="Voucher approval" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VoucherApproval.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.VoucherApproval" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/material-receive.css") %>" rel="stylesheet" />
<link href="<%= ResolveUrl("~/Content/supplier-bill.css") %>" rel="stylesheet" />
<link href="<%= ResolveUrl("~/Content/voucher-posting.css") %>" rel="stylesheet" />

<div class="erp-page">
    <asp:UpdatePanel ID="upVoucherApproval" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="erp-page-header">
                <p class="erp-page-kicker">Operations</p>
                <h1 class="erp-page-title">Voucher approval</h1>
                <p class="erp-page-lead">Review submitted vouchers. Approved entries post to reports and bill payment.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="erp-toolbar d-flex flex-wrap align-items-end gap-3">
                <div>
                    <asp:Label runat="server" AssociatedControlID="ddlCompany" CssClass="form-label">Company</asp:Label>
                    <asp:DropDownList ID="ddlCompany" runat="server" CssClass="form-select vp-toolbar-company"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged" CausesValidation="false" />
                </div>
                <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-outline-secondary ms-auto"
                    OnClick="btnRefresh_Click" CausesValidation="false" />
            </div>

            <div class="card">
                <div class="card-body">
                    <div class="row g-2 mb-3 align-items-end">
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtSearchPostNo" CssClass="form-label">Ref no</asp:Label>
                            <asp:TextBox ID="txtSearchPostNo" runat="server" CssClass="form-control" placeholder="Ref no" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtSearchVoucherNo" CssClass="form-label">Voucher no</asp:Label>
                            <asp:TextBox ID="txtSearchVoucherNo" runat="server" CssClass="form-control" placeholder="Voucher no" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label runat="server" AssociatedControlID="txtSearchDate" CssClass="form-label">Date</asp:Label>
                            <asp:TextBox ID="txtSearchDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-3">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary w-100"
                                OnClick="btnSearch_Click" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvPending" runat="server"
                            CssClass="table table-striped table-hover align-middle"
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
                <div class="modal-dialog modal-xl modal-fullscreen-lg-down modal-dialog-scrollable sb-entry-dialog">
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
                            <div class="row g-2 mr-entry-split">
                                <div class="col-lg-4">
                                    <div class="mr-master-card">
                                        <div class="mr-card-caption">Voucher summary</div>
                                        <div class="mr-card-body">
                                            <dl class="sb-review-dl mb-0">
                                                <dt>Ref no</dt>
                                                <dd><asp:Label ID="lblReviewPostNo" runat="server" /></dd>
                                                <dt>Voucher no</dt>
                                                <dd><asp:Label ID="lblReviewVoucherNo" runat="server" /></dd>
                                                <dt>Status</dt>
                                                <dd><asp:Label ID="lblReviewStatus" runat="server" CssClass="vp-chip" /></dd>
                                                <dt>Post date</dt>
                                                <dd><asp:Label ID="lblReviewPostDate" runat="server" /></dd>
                                                <dt>Type</dt>
                                                <dd><asp:Label ID="lblReviewType" runat="server" /></dd>
                                                <dt>Total amount</dt>
                                                <dd class="sb-review-total"><asp:Label ID="lblReviewTotal" runat="server" /></dd>
                                                <dt>Reference no</dt>
                                                <dd><asp:Label ID="lblReviewReferenceNo" runat="server" /></dd>
                                                <dt>Cheque</dt>
                                                <dd><asp:Label ID="lblReviewCheque" runat="server" /></dd>
                                                <dt>Payment</dt>
                                                <dd><asp:Label ID="lblReviewPayInfo" runat="server" /></dd>
                                                <dt>Description</dt>
                                                <dd><asp:Label ID="lblReviewDescription" runat="server" CssClass="sb-review-remarks" /></dd>
                                            </dl>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-8">
                                    <div class="mr-lines-card">
                                        <div class="mr-card-caption">Journal lines</div>
                                        <div class="mr-card-body sb-review-lines-wrap">
                                            <div class="table-responsive">
                                                <asp:GridView ID="gvReviewLines" runat="server"
                                                    CssClass="table table-sm table-striped table-hover align-middle mb-0 sb-review-lines"
                                                    GridLines="None" AutoGenerateColumns="false" EmptyDataText="No lines."
                                                    HeaderStyle-CssClass="table-light">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Account">
                                                            <ItemTemplate>
                                                                <div class="sb-review-cell-stack">
                                                                    <span><%# FormatAccountLine(Eval("AccountCode"), Eval("AccountName")) %></span>
                                                                    <span class="sb-review-cell-muted">Account ID: <%# Eval("AccountId") %></span>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="CostCenterName" HeaderText="Cost center" />
                                                        <asp:BoundField DataField="DebitAmount" HeaderText="Debit" DataFormatString="{0:N2}"
                                                            ItemStyle-CssClass="text-end fw-semibold" HeaderStyle-CssClass="text-end" />
                                                        <asp:BoundField DataField="CreditAmount" HeaderText="Credit" DataFormatString="{0:N2}"
                                                            ItemStyle-CssClass="text-end fw-semibold" HeaderStyle-CssClass="text-end" />
                                                        <asp:BoundField DataField="Description" HeaderText="Line description" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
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