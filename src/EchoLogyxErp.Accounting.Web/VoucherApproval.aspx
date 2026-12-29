<%@ Page Title="Voucher approval" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VoucherApproval.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.VoucherApproval" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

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
                        <div class="modal-header vp-modal-header">
                            <div>
                                <h5 class="modal-title mb-0" id="rejectReasonModalLabel">Reject voucher</h5>
                                <asp:Label ID="lblRejectSubtitle" runat="server" CssClass="erp-modal-subtitle d-block"
                                    Text="Provide a reason for the voucher clerk." />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfRejectVoucherId" runat="server" Value="0" />
                            <asp:ValidationSummary ID="valRejectSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="RejectReason"
                                HeaderText="Please fix the following:" />
                            <div class="mb-3">
                                <asp:Label runat="server" AssociatedControlID="txtRejectionReason" CssClass="form-label">
                                    Rejection reason <span class="text-danger">*</span>
                                </asp:Label>
                                <asp:TextBox ID="txtRejectionReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"
                                    MaxLength="500" placeholder="Describe what must be corrected." />
                                <asp:RequiredFieldValidator ID="valRejectionReason" runat="server" ControlToValidate="txtRejectionReason"
                                    ValidationGroup="RejectReason" CssClass="text-danger small d-block" Display="Dynamic"
                                    ErrorMessage="Rejection reason is required." />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnConfirmReject" runat="server" Text="Reject voucher" CssClass="btn btn-danger"
                                ValidationGroup="RejectReason" OnClick="btnConfirmReject_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="voucherReviewModal" tabindex="-1" aria-labelledby="voucherReviewModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-xl modal-fullscreen-lg-down modal-dialog-scrollable vp-entry-dialog">
                    <div class="modal-content">
                        <div class="modal-header vp-modal-header">
                            <h5 class="modal-title mb-0" id="voucherReviewModalLabel">
                                <asp:Label ID="lblReviewTitle" runat="server" Text="Voucher review" />
                            </h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <div class="vp-entry-card mb-3">
                                <div class="vp-card-caption">Header</div>
                                <div class="vp-entry-card-body">
                                    <div class="row g-2 small">
                                        <div class="col-md-3"><strong>Ref:</strong> <asp:Label ID="lblReviewPostNo" runat="server" /></div>
                                        <div class="col-md-3"><strong>Voucher:</strong> <asp:Label ID="lblReviewVoucherNo" runat="server" /></div>
                                        <div class="col-md-3"><strong>Date:</strong> <asp:Label ID="lblReviewPostDate" runat="server" /></div>
                                        <div class="col-md-3"><strong>Status:</strong> <asp:Label ID="lblReviewStatus" runat="server" CssClass="vp-chip" /></div>
                                        <div class="col-12"><strong>Description:</strong> <asp:Label ID="lblReviewDescription" runat="server" /></div>
                                    </div>
                                </div>
                            </div>
                            <div class="table-responsive">
                                <asp:GridView ID="gvReviewLines" runat="server"
                                    CssClass="table table-sm table-striped align-middle mb-0"
                                    GridLines="None" AutoGenerateColumns="false" EmptyDataText="No lines."
                                    HeaderStyle-CssClass="table-light">
                                    <Columns>
                                        <asp:BoundField DataField="AccountCode" HeaderText="Account" />
                                        <asp:BoundField DataField="AccountName" HeaderText="Name" />
                                        <asp:BoundField DataField="CostCenterName" HeaderText="Cost center" />
                                        <asp:BoundField DataField="DebitAmount" HeaderText="Debit" DataFormatString="{0:N2}" />
                                        <asp:BoundField DataField="CreditAmount" HeaderText="Credit" DataFormatString="{0:N2}" />
                                        <asp:BoundField DataField="Description" HeaderText="Line description" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <asp:HiddenField ID="hfReviewVoucherId" runat="server" Value="0" />
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Close</button>
                            <asp:Button ID="btnReviewApprove" runat="server" Text="Approve" CssClass="btn btn-success"
                                OnClick="btnReviewApprove_Click" CausesValidation="false"
                                OnClientClick="return confirm('Approve this voucher?');" />
                            <asp:Button ID="btnReviewReject" runat="server" Text="Reject…" CssClass="btn btn-outline-danger"
                                OnClick="btnReviewReject_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/voucher-approval-modal.js") %>"></script>

</asp:Content>