<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="erp-dashboard-welcome">
        <p class="erp-page-kicker mb-1">Overview</p>
        <h1>Welcome, <asp:Literal ID="litWelcomeName" runat="server" /></h1>
        <p class="erp-page-lead mb-0">
            Simplified Accounts &amp; Finance — supplier bills, vouchers, payments, and RDLC reporting.
        </p>
    </section>

    <div class="table-responsive">
        <table class="table table-striped table-hover align-middle erp-module-table">
            <thead>
                <tr>
                    <th scope="col">Module</th>
                    <th scope="col">Description</th>
                    <th scope="col" class="text-end" style="width: 7rem;">Action</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td class="fw-semibold">Companies</td>
                    <td class="text-muted">Legal entities, prefixes, and organization master data.</td>
                    <td class="text-end"><a runat="server" href="~/Companies" class="btn btn-sm btn-primary">Open</a></td>
                </tr>
                <tr>
                    <td class="fw-semibold">Suppliers</td>
                    <td class="text-muted">Vendor directory for bills and accounts payable.</td>
                    <td class="text-end"><a runat="server" href="~/Suppliers" class="btn btn-sm btn-primary">Open</a></td>
                </tr>
                <tr>
                    <td class="fw-semibold">Voucher types</td>
                    <td class="text-muted">Categories for payment, receipt, and journal vouchers.</td>
                    <td class="text-end"><a runat="server" href="~/VoucherTypes" class="btn btn-sm btn-primary">Open</a></td>
                </tr>
                <asp:PlaceHolder ID="phAdminRow" runat="server" Visible="false">
                    <tr>
                        <td class="fw-semibold">Users</td>
                        <td class="text-muted">Accounts, roles, and access for workflow personas.</td>
                        <td class="text-end"><a runat="server" href="~/Users" class="btn btn-sm btn-primary">Open</a></td>
                    </tr>
                </asp:PlaceHolder>
                <tr class="text-muted">
                    <td>Supplier bills <span class="badge bg-secondary erp-soon-badge">Soon</span></td>
                    <td>Create and submit bills from purchase/consumption data.</td>
                    <td class="text-end">—</td>
                </tr>
                <tr>
                    <td><a href="VoucherPosting">Voucher posting</a> · <a href="VoucherApproval">Approval</a></td>
                    <td>Double-entry vouchers and senior executive verification.</td>
                    <td class="text-end"><a href="VoucherApproval" class="btn btn-sm btn-outline-primary">Approval</a></td>
                </tr>
                <tr class="text-muted">
                    <td>Payments <span class="badge bg-secondary erp-soon-badge">Soon</span></td>
                    <td>Full and partial supplier payments with payment vouchers.</td>
                    <td class="text-end">—</td>
                </tr>
                <tr class="text-muted">
                    <td>Financial reports <span class="badge bg-secondary erp-soon-badge">Soon</span></td>
                    <td>RDLC reports: ledger, aging, trial balance, and registers.</td>
                    <td class="text-end">—</td>
                </tr>
            </tbody>
        </table>
    </div>

</asp:Content>