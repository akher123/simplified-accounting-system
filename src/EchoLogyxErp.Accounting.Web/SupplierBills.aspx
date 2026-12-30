<%@ Page Title="Supplier bills" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SupplierBills.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.SupplierBills" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/material-receive.css") %>" rel="stylesheet" />
<link href="<%= ResolveUrl("~/Content/supplier-bill.css") %>" rel="stylesheet" />

<div class="erp-page sb-page mr-page">
    <asp:UpdatePanel ID="upSupplierBills" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="erp-page-header">
                <h1 class="erp-page-title">Supplier bills</h1>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="card">
                <div class="card-body">
                    <div class="row g-2 mb-3 align-items-end">
                        <div class="col-md-2">
                            <asp:Label runat="server" AssociatedControlID="txtSearchBillNo" CssClass="form-label">Bill no</asp:Label>
                            <asp:TextBox ID="txtSearchBillNo" runat="server" CssClass="form-control" placeholder="Bill no" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label runat="server" AssociatedControlID="ddlSearchSupplier" CssClass="form-label">Supplier</asp:Label>
                            <asp:DropDownList ID="ddlSearchSupplier" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label runat="server" AssociatedControlID="ddlSearchStatus" CssClass="form-label">Status</asp:Label>
                            <asp:DropDownList ID="ddlSearchStatus" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label runat="server" AssociatedControlID="txtSearchDate" CssClass="form-label">Bill date</asp:Label>
                            <asp:TextBox ID="txtSearchDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-auto">
                            <asp:Label runat="server" CssClass="form-label d-block" Text="&#160;" />
                            <div class="erp-search-actions flex-nowrap">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm erp-btn-search"
                                    OnClick="btnSearch_Click" CausesValidation="false" />
                                <asp:Button ID="btnNewBill" runat="server" Text="New bill" CssClass="btn btn-primary btn-sm"
                                    OnClick="btnNewBill_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvBills" runat="server"
                            CssClass="table table-striped table-hover align-middle table-sm"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="SupplierBillId"
                            OnRowCommand="gvBills_RowCommand" EmptyDataText="No supplier bills found."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="SupplierBillNo" HeaderText="Bill no" />
                                <asp:BoundField DataField="SupplierName" HeaderText="Supplier" />
                                <asp:BoundField DataField="BillDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="TotalAmount" HeaderText="Amount" DataFormatString="{0:N3}" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="VoucherPostNo" HeaderText="BV ref" />
                                <asp:BoundField DataField="VoucherStatus" HeaderText="Voucher" />
                                <asp:BoundField DataField="PostedDate" HeaderText="Posted" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="OpenBill" CommandArgument='<%# Container.DataItemIndex %>'
                                            Text="Open" CssClass="btn btn-sm btn-outline-primary" CausesValidation="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="supplierBillEntryModal" tabindex="-1" aria-labelledby="supplierBillEntryModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-xl modal-fullscreen-lg-down modal-dialog-scrollable sb-entry-dialog mr-entry-dialog">
                    <div class="modal-content">
                        <div class="modal-header py-2">
                            <h5 class="modal-title mb-0" id="supplierBillEntryModalLabel">
                                <asp:Label ID="lblModalTitle" runat="server" Text="Supplier bill" />
                            </h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body py-2">
                            <asp:HiddenField ID="hfSupplierBillId" runat="server" Value="0" />
                            <asp:Label ID="lblModalMessage" runat="server" Visible="false" CssClass="alert alert-danger py-2 small d-block mb-2" />

                            <div class="row g-2 mr-entry-split">
                                <div class="col-lg-4">
                                    <div class="mr-master-card">
                                        <div class="mr-card-caption">Bill header</div>
                                        <div class="mr-card-body">
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="txtSupplierBillNo" CssClass="form-label">Bill no</asp:Label>
                                                <asp:TextBox ID="txtSupplierBillNo" runat="server" CssClass="form-control mr-readonly" ReadOnly="true" />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="ddlEntrySupplier" CssClass="form-label">Supplier</asp:Label>
                                                <asp:DropDownList ID="ddlEntrySupplier" runat="server" CssClass="form-select"
                                                    AutoPostBack="true" OnSelectedIndexChanged="ddlEntrySupplier_SelectedIndexChanged" />
                                                <asp:RequiredFieldValidator ID="valEntrySupplier" runat="server" ControlToValidate="ddlEntrySupplier"
                                                    InitialValue="" ValidationGroup="SupplierBillEntry" CssClass="text-danger small field-validation-error"
                                                    Display="Dynamic" ErrorMessage="Supplier is required." />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="txtBillDate" CssClass="form-label">Bill date</asp:Label>
                                                <asp:TextBox ID="txtBillDate" runat="server" CssClass="form-control" TextMode="Date" />
                                                <asp:RequiredFieldValidator ID="valBillDate" runat="server" ControlToValidate="txtBillDate"
                                                    ValidationGroup="SupplierBillEntry" CssClass="text-danger small field-validation-error"
                                                    Display="Dynamic" ErrorMessage="Bill date is required." />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" CssClass="form-label">Status</asp:Label>
                                                <asp:Label ID="lblEntryStatus" runat="server" CssClass="sb-status-chip d-block" Text="Draft" />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="txtRemarks" CssClass="form-label">Remarks</asp:Label>
                                                <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="250" TextMode="MultiLine" Rows="2" />
                                            </div>
                                            <div class="mr-footer-total small">
                                                Total: <asp:Label ID="lblEntryTotal" runat="server" Text="0.000" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-8">
                                    <div class="mr-lines-card">
                                        <div class="mr-card-caption sb-mrr-caption">
                                            <span class="sb-mrr-caption-title">Billable MRR lines</span>
                                            <div class="sb-mrr-filter">
                                                <span class="sb-mrr-filter-label">Receive</span>
                                                <asp:TextBox ID="txtMrrReceiveFrom" runat="server" CssClass="form-control form-control-sm sb-mrr-date" TextMode="Date" title="Receive from" />
                                                <span class="sb-mrr-filter-label">To</span>
                                                <asp:TextBox ID="txtMrrReceiveTo" runat="server" CssClass="form-control form-control-sm sb-mrr-date" TextMode="Date" title="Receive to" />
                                                <asp:Button ID="btnFilterMrr" runat="server" Text="Filter" CssClass="btn btn-outline-primary btn-sm"
                                                    OnClick="btnFilterMrr_Click" CausesValidation="false" />
                                                <asp:Button ID="btnClearMrrFilter" runat="server" Text="Clear" CssClass="btn btn-outline-secondary btn-sm"
                                                    OnClick="btnClearMrrFilter_Click" CausesValidation="false" />
                                            </div>
                                        </div>
                                        <div class="mr-card-body sb-mrr-grid">
                                            <div class="table-responsive">
                                                <asp:GridView ID="gvBillableMrr" runat="server"
                                                    CssClass="table table-sm table-striped table-hover align-middle mb-0"
                                                    GridLines="None" AutoGenerateColumns="false" DataKeyNames="MaterialReceiveId"
                                                    OnRowDataBound="gvBillableMrr_RowDataBound" EmptyDataText="Select a supplier to load MRRs.">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Select">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkSelectMrr" runat="server" CssClass="form-check-input"
                                                                    AutoPostBack="true" OnCheckedChanged="chkSelectMrr_CheckedChanged" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="MRRNo" HeaderText="MRR" />
                                                        <asp:BoundField DataField="InvoiceNo" HeaderText="Invoice no" />
                                                        <asp:BoundField DataField="InvoiceDate" HeaderText="Invoice date" DataFormatString="{0:yyyy-MM-dd}" />
                                                        <asp:BoundField DataField="PoNo" HeaderText="PO" />
                                                        <asp:BoundField DataField="ReceiveDate" HeaderText="Receive date" DataFormatString="{0:yyyy-MM-dd}" />
                                                        <asp:BoundField DataField="LineTotal" HeaderText="Amount" DataFormatString="{0:N3}" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer py-2">
                            <asp:Button ID="btnSaveDraft" runat="server" Text="Save draft" CssClass="btn btn-primary btn-sm"
                                ValidationGroup="SupplierBillEntry" OnClick="btnSaveDraft_Click" />
                            <asp:Button ID="btnSubmitBill" runat="server" Text="Submit" CssClass="btn btn-success btn-sm"
                                ValidationGroup="SupplierBillEntry" OnClick="btnSubmitBill_Click"
                                OnClientClick="return confirm('Submit this bill for verification?');" />
                            <button type="button" class="btn btn-outline-secondary btn-sm" data-bs-dismiss="modal">Close</button>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/supplier-bill-modal.js") %>"></script>

</asp:Content>