<%@ Page Title="Sign in" Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.Login" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Sign in - EchoLogyx ERP</title>
    <link href="~/favicon.ico" rel="shortcut icon" type="image/x-icon" />
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />
    <link href="~/Content/erp-theme.css" rel="stylesheet" runat="server" />
    <link href="~/Content/login.css" rel="stylesheet" runat="server" />
    <link href="~/Content/erp-loading.css" rel="stylesheet" runat="server" />
</head>
<body class="login-body erp-body">
    <form id="form1" runat="server" class="login-form-wrap">
        <div class="login-shell">
            <aside class="login-hero" aria-label="EchoLogyx ERP">
                <div class="login-hero-inner">
                    <p class="login-hero-product mb-0">
                        <span class="erp-brand-word-echo">Echo</span><span class="erp-brand-word-logyx">Logyx</span><span class="erp-brand-title-suffix"> ERP</span>
                    </p>
                    <p class="login-hero-module">Accounts &amp; Finance</p>
                    <p class="login-hero-lead">Secure access to vouchers, supplier bills, chart of accounts, and financial reporting for your organization.</p>
                </div>
            </aside>

            <section class="login-panel" aria-labelledby="loginHeading">
                <div class="login-panel-inner">
                    <div class="login-card card">
                        <div class="card-body p-4 p-lg-5">
                            <h1 id="loginHeading" class="login-title h4 mb-1">Sign in</h1>
                            <p class="login-subtitle text-muted mb-4">Use your organization account to continue.</p>

                            <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false" />

                            <div class="mb-3">
                                <asp:Label runat="server" AssociatedControlID="txtUserName" CssClass="form-label">User name</asp:Label>
                                <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" autocomplete="username"
                                    placeholder="Enter your user name" />
                                <asp:RequiredFieldValidator ID="valUserName" runat="server" ControlToValidate="txtUserName"
                                    CssClass="text-danger small" Display="Dynamic" ErrorMessage="User name is required." />
                            </div>
                            <div class="mb-4">
                                <asp:Label runat="server" AssociatedControlID="txtPassword" CssClass="form-label">Password</asp:Label>
                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" autocomplete="current-password"
                                    placeholder="Enter your password" />
                                <asp:RequiredFieldValidator ID="valPassword" runat="server" ControlToValidate="txtPassword"
                                    CssClass="text-danger small" Display="Dynamic" ErrorMessage="Password is required." />
                            </div>
                            <asp:Button ID="btnLogin" runat="server" Text="Sign in" CssClass="btn btn-primary w-100 login-submit" OnClick="btnLogin_Click" />
                        </div>
                    </div>
                    <p class="login-footer small text-muted mb-0">&copy; EchoLogyx ERP &middot; Accounts &amp; Finance</p>
                </div>
            </section>
        </div>

        <div id="erpLoadingOverlay" class="erp-loading-overlay" aria-hidden="true" role="status" aria-live="polite">
            <div class="erp-loading-panel">
                <div class="spinner-border erp-loading-spinner" aria-hidden="true"></div>
                <p class="erp-loading-text mb-0">Loading&hellip;</p>
            </div>
        </div>
    </form>
    <script src="<%= ResolveUrl("~/Scripts/js/erp-loading.js") %>"></script>
</body>
</html>