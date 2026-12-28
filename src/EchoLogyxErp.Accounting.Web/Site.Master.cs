using System;
using System.Text;
using System.Web;
using System.Web.UI;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var pageTitle = string.IsNullOrWhiteSpace(Page.Title) ? "Dashboard" : Page.Title;
            litBreadcrumb.Text =
                "<span class=\"erp-breadcrumb\">Dashboard / <strong>" + HttpUtility.HtmlEncode(pageTitle) + "</strong></span>";

            litSidebarBrand.Text = BuildBrandBlock();
            var navHtml = BuildNavigationHtml();
            litSidebarNav.Text = "<nav class=\"erp-nav-wrap\" aria-label=\"Sidebar\">" + navHtml + "</nav>";
            litOffcanvasNav.Text = "<nav class=\"erp-nav-wrap\" aria-label=\"Mobile sidebar\">" + navHtml + "</nav>";

            var loginUrl = ResolveUrl("~/Login.aspx");
            var logoutUrl = ResolveUrl("~/Logout.aspx");
            lnkLogin.NavigateUrl = loginUrl;
            if (lnkLogoutDropdown != null)
            {
                lnkLogoutDropdown.NavigateUrl = logoutUrl;
            }

            if (lnkLogoutTop != null)
            {
                lnkLogoutTop.NavigateUrl = logoutUrl;
            }

            var user = PortalContext.CurrentUser;
            if (user != null)
            {
                phUserMenu.Visible = true;
                phGuestMenu.Visible = false;
                litUserDisplayName.Text = HttpUtility.HtmlEncode(user.DisplayName);
                litUserRoleBadge.Text = HttpUtility.HtmlEncode(user.RoleName);
                litUserMenuHeader.Text = HttpUtility.HtmlEncode(user.UserName);
                erpUserInitials.InnerText = GetInitials(user.DisplayName);
            }
            else
            {
                phUserMenu.Visible = false;
                phGuestMenu.Visible = true;
            }
        }

        private string BuildBrandBlock()
        {
            return
                "<div class=\"erp-brand\">" +
                "<p class=\"erp-brand-title\">EchoLogyx ERP</p>" +
                "<p class=\"erp-brand-subtitle\">Accounts &amp; Finance</p>" +
                "</div>";
        }

        private string BuildNavigationHtml()
        {
            var isAdmin = PortalContext.IsInRole(RoleCodes.SystemAdmin);
            var current = GetNormalizedPath();
            var sb = new StringBuilder();

            AppendSection(sb, "Overview");
            AppendNavLink(sb, "Dashboard", ResolveUrl("~/"), IsActive(current, "default.aspx", "/"), false);

            AppendSection(sb, "Master setup");
            AppendNavLink(sb, "Companies", ResolveUrl("~/Companies"), IsActive(current, "companies"), false);
            AppendNavLink(sb, "Suppliers", ResolveUrl("~/Suppliers"), IsActive(current, "suppliers"), false);
            AppendNavLink(sb, "Voucher types", ResolveUrl("~/VoucherTypes"), IsActive(current, "vouchertypes"), false);
            AppendNavLink(sb, "Currencies", ResolveUrl("~/Currencies"), IsActive(current, "currencies"), false);
            AppendNavLink(sb, "Payment modes", ResolveUrl("~/PaymentModes"), IsActive(current, "paymentmodes"), false);
            AppendNavLink(sb, "Voucher payment mapping", ResolveUrl("~/VoucherPaymentModes"), IsActive(current, "voucherpaymentmodes"), false);
            if (isAdmin)
            {
                AppendNavLink(sb, "Users", ResolveUrl("~/Users"), IsActive(current, "users"), false);
                AppendNavLink(sb, "Cost centers", ResolveUrl("~/CostCenters"), IsActive(current, "costcenters"), false);
            }

            AppendSection(sb, "Operations");
            // Future: role-filter e.g. BILL_PREPARER for supplier bills only.
            AppendNavLink(sb, "Supplier bills", "#", false, true, "Bill creation and submission");
            AppendNavLink(sb, "Bill verification", "#", false, true, "Accountant Executive review");
            AppendNavLink(sb, "Accounting vouchers", "#", false, true, "Double-entry vouchers");
            AppendNavLink(sb, "Voucher approval", "#", false, true, "Senior executive approval");
            AppendNavLink(sb, "Supplier payments", "#", false, true, "Payment processing");

            AppendSection(sb, "Reports (RDLC)");
            AppendNavLink(sb, "Supplier ledger", "#", false, true, "Supplier ledger statement");
            AppendNavLink(sb, "AP aging", "#", false, true, "Accounts payable aging");
            AppendNavLink(sb, "General ledger", "#", false, true, "General ledger report");
            AppendNavLink(sb, "Trial balance", "#", false, true, "Trial balance");
            AppendNavLink(sb, "Payment register", "#", false, true, "Supplier payment register");

            return sb.ToString();
        }

        private static void AppendSection(StringBuilder sb, string label)
        {
            sb.Append("<p class=\"erp-nav-section-label\">");
            sb.Append(HttpUtility.HtmlEncode(label));
            sb.Append("</p>");
        }

        private static void AppendNavLink(
            StringBuilder sb,
            string text,
            string href,
            bool active,
            bool disabled = false,
            string title = null)
        {
            if (disabled)
            {
                sb.Append("<span class=\"erp-nav-link disabled\" title=\"");
                sb.Append(HttpUtility.HtmlEncode(title ?? "Coming soon"));
                sb.Append("\">");
                sb.Append(HttpUtility.HtmlEncode(text));
                sb.Append(" <span class=\"erp-soon-badge badge bg-secondary\">Soon</span></span>");
                return;
            }

            sb.Append("<a class=\"erp-nav-link");
            if (active)
            {
                sb.Append(" active\" href=\"");
                sb.Append(HttpUtility.HtmlAttributeEncode(href));
                sb.Append("\" aria-current=\"page\">");
            }
            else
            {
                sb.Append("\" href=\"");
                sb.Append(HttpUtility.HtmlAttributeEncode(href));
                sb.Append("\">");
            }

            sb.Append(HttpUtility.HtmlEncode(text));
            sb.Append("</a>");
        }

        private string GetNormalizedPath()
        {
            var path = Request.AppRelativeCurrentExecutionFilePath ?? string.Empty;
            return path.TrimStart('~', '/').ToLowerInvariant();
        }

        private static bool IsActive(string currentPath, params string[] fragments)
        {
            if (string.IsNullOrEmpty(currentPath))
            {
                return false;
            }

            foreach (var fragment in fragments)
            {
                if (string.IsNullOrEmpty(fragment))
                {
                    continue;
                }

                if (fragment == "/" && (currentPath == "default.aspx" || currentPath.Length == 0))
                {
                    return true;
                }

                if (currentPath.Contains(fragment.ToLowerInvariant()))
                {
                    return true;
                }
            }

            return false;
        }

        private static string GetInitials(string displayName)
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                return "?";
            }

            var parts = displayName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpperInvariant();
            }

            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }
    }
}