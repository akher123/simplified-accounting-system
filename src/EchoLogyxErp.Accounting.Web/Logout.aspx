<%@ Page Title="Signed out" Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.Logout" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Signed out - EchoLogyx ERP</title>
    <link href="~/favicon.ico" rel="shortcut icon" type="image/x-icon" />
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />
    <link href="~/Content/erp-theme.css" rel="stylesheet" runat="server" />
    <link href="~/Content/login.css" rel="stylesheet" runat="server" />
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
                    <p class="login-hero-lead">Your session has ended. Thank you for using EchoLogyx ERP.</p>
                </div>
            </aside>

            <section class="login-panel" aria-labelledby="logoutHeading">
                <div class="login-panel-inner">
                    <div class="login-card card">
                        <div class="card-body p-4 p-lg-5 text-center text-lg-start">
                            <div class="logout-status-icon mb-3 mx-auto mx-lg-0" aria-hidden="true"></div>
                            <h1 id="logoutHeading" class="login-title h4 mb-1">Signed out</h1>
                            <p class="logout-message text-muted mb-4">You have been signed out securely. Sign in again to continue working in Accounts &amp; Finance.</p>
                            <a href="<%= ResolveUrl("~/Login.aspx") %>" class="btn btn-primary w-100 login-submit">Sign in again</a>
                        </div>
                    </div>
                    <p class="login-footer small text-muted mb-0">&copy; EchoLogyx ERP &middot; Accounts &amp; Finance</p>
                </div>
            </section>
        </div>
    </form>
</body>
</html>