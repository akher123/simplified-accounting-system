<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="erp-dashboard-welcome">
        <p class="text-uppercase small text-muted mb-1" style="letter-spacing: 0.08em;">Overview</p>
        <h1>Welcome, <asp:Literal ID="litWelcomeName" runat="server" /></h1>
        <p class="text-muted mb-0">
            Simplified Accounts &amp; Finance — supplier bills, vouchers, payments, and RDLC reporting.
        </p>
    </section>

    <div class="row g-3 g-lg-4">
        <div class="col-sm-6 col-xl-4">
            <div class="card erp-dash-card">
                <div class="card-body">
                    <h3>Companies</h3>
                    <p>Legal entities, prefixes, and organization master data.</p>
                    <a runat="server" href="~/Companies" class="btn btn-sm btn-primary">Open</a>
                </div>
            </div>
        </div>
        <div class="col-sm-6 col-xl-4">
            <div class="card erp-dash-card">
                <div class="card-body">
                    <h3>Suppliers</h3>
                    <p>Vendor directory for bills and accounts payable.</p>
                    <a runat="server" href="~/Suppliers" class="btn btn-sm btn-primary">Open</a>
                </div>
            </div>
        </div>
        <div class="col-sm-6 col-xl-4">
            <div class="card erp-dash-card">
                <div class="card-body">
                    <h3>Voucher types</h3>
                    <p>Categories for payment, receipt, and journal vouchers.</p>
                    <a runat="server" href="~/VoucherTypes" class="btn btn-sm btn-primary">Open</a>
                </div>
            </div>
        </div>
        <asp:PlaceHolder ID="phAdminCard" runat="server" Visible="false">
            <div class="col-sm-6 col-xl-4">
                <div class="card erp-dash-card">
                    <div class="card-body">
                        <h3>Users</h3>
                        <p>Accounts, roles, and access for workflow personas.</p>
                        <a runat="server" href="~/Users" class="btn btn-sm btn-primary">Open</a>
                    </div>
                </div>
            </div>
        </asp:PlaceHolder>
        <div class="col-sm-6 col-xl-4">
            <div class="card erp-dash-card erp-dash-card-soon">
                <div class="card-body">
                    <span class="badge bg-secondary erp-soon-badge mb-2">Coming soon</span>
                    <h3>Supplier bills</h3>
                    <p>Create and submit bills from purchase/consumption data.</p>
                </div>
            </div>
        </div>
        <div class="col-sm-6 col-xl-4">
            <div class="card erp-dash-card erp-dash-card-soon">
                <div class="card-body">
                    <span class="badge bg-secondary erp-soon-badge mb-2">Coming soon</span>
                    <h3>Vouchers &amp; approval</h3>
                    <p>Double-entry vouchers and senior executive verification.</p>
                </div>
            </div>
        </div>
        <div class="col-sm-6 col-xl-4">
            <div class="card erp-dash-card erp-dash-card-soon">
                <div class="card-body">
                    <span class="badge bg-secondary erp-soon-badge mb-2">Coming soon</span>
                    <h3>Payments</h3>
                    <p>Full and partial supplier payments with payment vouchers.</p>
                </div>
            </div>
        </div>
        <div class="col-sm-6 col-xl-4">
            <div class="card erp-dash-card erp-dash-card-soon">
                <div class="card-body">
                    <span class="badge bg-secondary erp-soon-badge mb-2">Coming soon</span>
                    <h3>Financial reports</h3>
                    <p>RDLC reports: ledger, aging, trial balance, and registers.</p>
                </div>
            </div>
        </div>
    </div>

</asp:Content>