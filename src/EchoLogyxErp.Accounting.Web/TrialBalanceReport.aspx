<%@ Page Title="Trial balance" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="TrialBalanceReport.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.TrialBalanceReport" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="erp-page">
        <header class="erp-page-header">
            <p class="erp-page-kicker">Reports</p>
            <h1 class="erp-page-title">Trial balance</h1>
            <p class="erp-page-lead">Choose a period for your signed-in company, then preview the report below.</p>
        </header>

        <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-warning d-block" Visible="false" />

        <div class="card mb-4">
            <div class="card-header">
                <h2 class="h6 mb-0">Report filters</h2>
            </div>
            <div class="card-body">
                <div class="row g-3 align-items-end">
                    <div class="col-md-4">
                        <asp:Label runat="server" CssClass="form-label">Company</asp:Label>
                        <asp:Label ID="lblCompanyName" runat="server" CssClass="form-control-plaintext fw-semibold" />
                    </div>
                    <div class="col-md-3">
                        <asp:Label runat="server" AssociatedControlID="txtFromDate" CssClass="form-label">From date</asp:Label>
                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="valFromDate" runat="server" ControlToValidate="txtFromDate"
                            CssClass="text-danger small" ErrorMessage="From date is required." Display="Dynamic" ValidationGroup="TrialBalance" />
                    </div>
                    <div class="col-md-3">
                        <asp:Label runat="server" AssociatedControlID="txtToDate" CssClass="form-label">To date</asp:Label>
                        <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" />
                        <asp:RequiredFieldValidator ID="valToDate" runat="server" ControlToValidate="txtToDate"
                            CssClass="text-danger small" ErrorMessage="To date is required." Display="Dynamic" ValidationGroup="TrialBalance" />
                        <asp:CompareValidator ID="valDateRange" runat="server" ControlToValidate="txtToDate"
                            ControlToCompare="txtFromDate" Operator="GreaterThanEqual" Type="Date"
                            CssClass="text-danger small" ErrorMessage="To date must be on or after from date." Display="Dynamic" ValidationGroup="TrialBalance" />
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnViewReport" runat="server" Text="View report" CssClass="btn btn-primary w-100"
                            OnClick="btnViewReport_Click" ValidationGroup="TrialBalance" />
                    </div>
                </div>
            </div>
        </div>

        <asp:Panel ID="pnlReport" runat="server" Visible="false" CssClass="card">
            <div class="card-body p-2">
                <rsweb:ReportViewer ID="rvTrialBalance" runat="server"
                    ProcessingMode="Local"
                    ShowParameterPrompts="false"
                    ShowToolBar="true"
                    Width="100%"
                    Height="650px"
                    AsyncRendering="true"
                    SizeToReportContent="false" />
            </div>
        </asp:Panel>
    </div>

</asp:Content>