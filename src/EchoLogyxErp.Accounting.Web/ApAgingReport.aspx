<%@ Page Title="AP aging" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ApAgingReport.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.ApAgingReport" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/general-ledger-report.css") %>" rel="stylesheet" />

    <div class="erp-page">
        <header class="erp-page-header">
            <h1 class="erp-page-title">Accounts payable aging</h1>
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
                            <asp:Label runat="server" AssociatedControlID="txtAsOfDate" CssClass="form-label">As-of date</asp:Label>
                            <asp:TextBox ID="txtAsOfDate" runat="server" CssClass="form-control" TextMode="Date" />
                            <asp:RequiredFieldValidator ID="valAsOfDate" runat="server" ControlToValidate="txtAsOfDate"
                                CssClass="text-danger small" ErrorMessage="As-of date is required." Display="Dynamic" ValidationGroup="ApAging" />
                        </div>
                        <div>
                            <asp:Label runat="server" AssociatedControlID="ddlSupplier" CssClass="form-label">Supplier</asp:Label>
                            <asp:DropDownList ID="ddlSupplier" runat="server" CssClass="form-select" />
                        </div>
                        <div class="mt-auto pt-1">
                            <asp:Button ID="btnViewReport" runat="server" Text="Preview" CssClass="btn btn-primary w-100"
                                OnClick="btnViewReport_Click" ValidationGroup="ApAging" />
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
                        <rsweb:ReportViewer ID="rvApAging" runat="server"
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

</asp:Content>