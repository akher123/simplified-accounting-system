<%@ Page Title="Supplier ledger" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SupplierLedgerReport.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.SupplierLedgerReport" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/general-ledger-report.css") %>" rel="stylesheet" />

<div class="erp-page">
    <header class="erp-page-header">
        <h1 class="erp-page-title">Supplier ledger</h1>
    </header>

    <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-warning d-block" Visible="false" />

    <div class="row g-3 gl-report-split">
        <div class="col-12 col-lg-3">
            <div class="card gl-report-filters-card h-100">
                <div class="card-header">
                    <h2 class="h6 mb-0">Report filters</h2>
                </div>
                <div class="card-body d-flex flex-column gap-3">
                    <div>
                        <asp:Label runat="server" AssociatedControlID="slAccountSearch" CssClass="form-label">Payable account</asp:Label>
                        <div class="gl-account-wrap">
                            <asp:TextBox ID="slAccountSearch" runat="server" ClientIDMode="Static"
                                CssClass="form-control" autocomplete="off" placeholder="Search payable account code or name" />
                            <asp:HiddenField ID="hfSupplierAccountId" runat="server" ClientIDMode="Static" Value="0" />
                            <div id="slAccountSuggestions" class="gl-account-suggestions" aria-live="polite"></div>
                        </div>
                        <asp:CustomValidator ID="valAccount" runat="server"
                            CssClass="text-danger small d-block"
                            ErrorMessage="Select a payable account from the list."
                            Display="Dynamic"
                            ValidationGroup="SupplierLedger"
                            OnServerValidate="valAccount_ServerValidate"
                            ClientValidationFunction="validateSupplierLedgerAccount" />
                    </div>
                    <div>
                        <asp:Label runat="server" AssociatedControlID="txtFromDate" CssClass="form-label">From date</asp:Label>
                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="valFromDate" runat="server" ControlToValidate="txtFromDate"
                            CssClass="text-danger small" ErrorMessage="From date is required." Display="Dynamic" ValidationGroup="SupplierLedger" />
                    </div>
                    <div>
                        <asp:Label runat="server" AssociatedControlID="txtToDate" CssClass="form-label">To date</asp:Label>
                        <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="valToDate" runat="server" ControlToValidate="txtToDate"
                            CssClass="text-danger small" ErrorMessage="To date is required." Display="Dynamic" ValidationGroup="SupplierLedger" />
                        <asp:CompareValidator ID="valDateRange" runat="server" ControlToValidate="txtToDate"
                            ControlToCompare="txtFromDate" Operator="GreaterThanEqual" Type="Date"
                            CssClass="text-danger small" ErrorMessage="To date must be on or after from date." Display="Dynamic" ValidationGroup="SupplierLedger" />
                    </div>
                    <div class="mt-auto pt-1">
                        <asp:Button ID="btnViewReport" runat="server" Text="Preview" CssClass="btn btn-primary w-100"
                            OnClick="btnViewReport_Click" ValidationGroup="SupplierLedger" />
                    </div>
                </div>
            </div>
        </div>
        <div class="col-12 col-lg-9">
            <asp:Panel ID="pnlReportPlaceholder" runat="server" CssClass="card gl-report-viewer-card h-100">
                <div class="card-body gl-report-placeholder d-flex align-items-center justify-content-center">
                    <p class="text-muted mb-0 text-center">Select filters and click <strong>Preview</strong> to generate the report.</p>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlReport" runat="server" Visible="false" CssClass="card gl-report-viewer-card h-100">
                <div class="card-body p-2 gl-report-viewer-body">
                    <rsweb:ReportViewer ID="rvSupplierLedger" runat="server"
                        ProcessingMode="Local"
                        ShowParameterPrompts="false"
                        ShowToolBar="true"
                        Width="100%"
                        Height="720px"
                        AsyncRendering="true"
                        SizeToReportContent="false" />
                </div>
            </asp:Panel>
        </div>
    </div>
</div>

<script type="text/javascript">
    function validateSupplierLedgerAccount(source, args) {
        var hidden = document.getElementById('hfSupplierAccountId');
        if (!hidden) {
            args.IsValid = false;
            return;
        }
        var id = parseInt(hidden.value, 10);
        args.IsValid = !isNaN(id) && id > 0;
    }
</script>
<script src="<%= ResolveUrl("~/Scripts/js/supplier-ledger-report.js") %>"></script>

</asp:Content>