<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="erp-dashboard">

        <section class="erp-dashboard-section erp-dashboard-section--master" aria-labelledby="dashMasterSetup">
            <h2 id="dashMasterSetup" class="erp-dashboard-section-title">Master setup</h2>
            <div class="row g-3">
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/Companies" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">Co</span>
                                <h3 class="erp-dash-title">Companies</h3>
                                <p class="erp-dash-desc">Legal entities and organization master data.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/ChartOfAccounts" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">GL</span>
                                <h3 class="erp-dash-title">Chart of accounts</h3>
                                <p class="erp-dash-desc">Main groups, map classes, and GL heads.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/Suppliers" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">Sp</span>
                                <h3 class="erp-dash-title">Suppliers</h3>
                                <p class="erp-dash-desc">Vendor directory for bills and payables.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/VoucherTypes" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">VT</span>
                                <h3 class="erp-dash-title">Voucher types</h3>
                                <p class="erp-dash-desc">Payment, receipt, and journal categories.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/Currencies" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">Cy</span>
                                <h3 class="erp-dash-title">Currencies</h3>
                                <p class="erp-dash-desc">Codes and exchange rates per company.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/PaymentModes" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">Pm</span>
                                <h3 class="erp-dash-title">Payment modes</h3>
                                <p class="erp-dash-desc">Cash, cheque, bank, and other methods.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/VoucherPaymentModes" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">Vm</span>
                                <h3 class="erp-dash-title">Voucher payment mapping</h3>
                                <p class="erp-dash-desc">Payment modes allowed per voucher type.</p>
                            </div>
                        </article>
                    </a>
                </div>
            </div>
        </section>

        <section class="erp-dashboard-section erp-dashboard-section--operations" aria-labelledby="dashOperations">
            <h2 id="dashOperations" class="erp-dashboard-section-title">Operations</h2>
            <div class="row g-3">
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/MaterialReceive" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">MR</span>
                                <h3 class="erp-dash-title">Material receive</h3>
                                <p class="erp-dash-desc">MRR receipts and inventory lines.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/SupplierBills" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">SB</span>
                                <h3 class="erp-dash-title">Supplier bills</h3>
                                <p class="erp-dash-desc">Create and submit bills from MRRs.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/SupplierBillVerification" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">BV</span>
                                <h3 class="erp-dash-title">Bill verification</h3>
                                <p class="erp-dash-desc">Review bills and create BV vouchers.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/VoucherPosting" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">VP</span>
                                <h3 class="erp-dash-title">Voucher posting</h3>
                                <p class="erp-dash-desc">Create and edit accounting vouchers.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/VoucherApproval" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">VA</span>
                                <h3 class="erp-dash-title">Voucher approval</h3>
                                <p class="erp-dash-desc">Approve or reject submitted vouchers.</p>
                            </div>
                        </article>
                    </a>
                </div>
            </div>
        </section>

        <section class="erp-dashboard-section erp-dashboard-section--reports" aria-labelledby="dashReports">
            <h2 id="dashReports" class="erp-dashboard-section-title">Reports</h2>
            <div class="row g-3">
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/SupplierLedgerReport" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">SL</span>
                                <h3 class="erp-dash-title">Supplier ledger</h3>
                                <p class="erp-dash-desc">Supplier statement by account and period.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/GeneralLedgerReport" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">LG</span>
                                <h3 class="erp-dash-title">General ledger</h3>
                                <p class="erp-dash-desc">Account activity for a date range.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/TrialBalanceReport" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">TB</span>
                                <h3 class="erp-dash-title">Trial balance</h3>
                                <p class="erp-dash-desc">Balances for a selected period.</p>
                            </div>
                        </article>
                    </a>
                </div>
                <div class="col-sm-6 col-lg-4 col-xl-3">
                    <a runat="server" href="~/PaymentRegisterReport" class="erp-dash-tile">
                        <article class="erp-dash-card h-100">
                            <div class="card-body">
                                <span class="erp-dash-icon" aria-hidden="true">PR</span>
                                <h3 class="erp-dash-title">Payment register</h3>
                                <p class="erp-dash-desc">Approved CP, BP, and LCP payments.</p>
                            </div>
                        </article>
                    </a>
                </div>
            </div>
        </section>

        <asp:PlaceHolder ID="phAdminDashboard" runat="server" Visible="false">
            <section class="erp-dashboard-section erp-dashboard-section--admin" aria-labelledby="dashAdministration">
                <h2 id="dashAdministration" class="erp-dashboard-section-title">Administration</h2>
                <div class="row g-3">
                    <div class="col-sm-6 col-lg-4 col-xl-3">
                        <a runat="server" href="~/Users" class="erp-dash-tile">
                            <article class="erp-dash-card h-100">
                                <div class="card-body">
                                    <span class="erp-dash-icon" aria-hidden="true">Us</span>
                                    <h3 class="erp-dash-title">Users</h3>
                                    <p class="erp-dash-desc">Accounts, roles, and company access.</p>
                                </div>
                            </article>
                        </a>
                    </div>
                    <div class="col-sm-6 col-lg-4 col-xl-3">
                        <a runat="server" href="~/CostCenters" class="erp-dash-tile">
                            <article class="erp-dash-card h-100">
                                <div class="card-body">
                                    <span class="erp-dash-icon" aria-hidden="true">CC</span>
                                    <h3 class="erp-dash-title">Cost centers</h3>
                                    <p class="erp-dash-desc">Centers and groups per company.</p>
                                </div>
                            </article>
                        </a>
                    </div>
                </div>
            </section>
        </asp:PlaceHolder>

    </div>

</asp:Content>