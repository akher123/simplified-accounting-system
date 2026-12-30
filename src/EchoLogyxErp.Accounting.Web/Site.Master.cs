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
                lnkLogoutDropdown.Attributes["href"] = logoutUrl;
            }

            var user = PortalContext.CurrentUser;
            if (user != null)
            {
                phUserMenu.Visible = true;
                phGuestMenu.Visible = false;
                var displayName = HttpUtility.HtmlEncode(user.DisplayName);
                var roleName = HttpUtility.HtmlEncode(user.RoleName);
                var userName = HttpUtility.HtmlEncode(user.UserName);
                var initials = GetInitials(user.DisplayName);

                litUserDisplayName.Text = displayName;
                litUserRoleBadge.Text = roleName;
                litUserMenuDisplayName.Text = displayName;
                litUserMenuHeader.Text = userName;
                litUserRoleBadgeMenu.Text = roleName;
                litUserMenuInitials.Text = HttpUtility.HtmlEncode(initials);
                erpUserInitials.InnerText = initials;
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
                "<p class=\"erp-brand-title\">" +
                "<span class=\"erp-brand-word-echo\">Echo</span><span class=\"erp-brand-word-logyx\">Logyx</span>" +
                "<span class=\"erp-brand-title-suffix\"> ERP</span></p>" +
                "<p class=\"erp-brand-subtitle\">Accounts &amp; Finance</p>" +
                "</div>";
        }

        private string BuildNavigationHtml()
        {
            var isAdmin = PortalContext.IsInRole(RoleCodes.SystemAdmin);
            var current = GetNormalizedPath();
            var sb = new StringBuilder();

            var adminActive = IsActive(current, "users", "costcenters");

            AppendNavTreeStart(sb);

            AppendNavTreeLink(sb, "Dashboard", ResolveUrl("~/"), IsActive(current, "default.aspx", "/"), false);

            AppendNavGroupStart(sb, "master-setup", "Master setup", expanded: true);
            AppendNavTreeLink(sb, "Companies", ResolveUrl("~/Companies"), IsActive(current, "companies"), false);
            AppendNavTreeLink(sb, "Chart of accounts", ResolveUrl("~/ChartOfAccounts"), IsActive(current, "chartofaccounts"), false);
            AppendNavTreeLink(sb, "Suppliers", ResolveUrl("~/Suppliers"), IsActive(current, "suppliers"), false);
            AppendNavTreeLink(sb, "Voucher types", ResolveUrl("~/VoucherTypes"), IsActive(current, "vouchertypes"), false);
            AppendNavTreeLink(sb, "Currencies", ResolveUrl("~/Currencies"), IsActive(current, "currencies"), false);
            AppendNavTreeLink(sb, "Payment modes", ResolveUrl("~/PaymentModes"), IsActive(current, "paymentmodes"), false);
            AppendNavTreeLink(sb, "Voucher payment mapping", ResolveUrl("~/VoucherPaymentModes"), IsActive(current, "voucherpaymentmodes"), false);
            AppendNavGroupEnd(sb);

            if (isAdmin)
            {
                AppendNavGroupStart(sb, "administration", "Administration", expanded: adminActive);
                AppendNavTreeLink(sb, "Users", ResolveUrl("~/Users"), IsActive(current, "users"), false);
                AppendNavTreeLink(sb, "Cost centers", ResolveUrl("~/CostCenters"), IsActive(current, "costcenters"), false);
                AppendNavGroupEnd(sb);
            }

            AppendNavGroupStart(sb, "operations", "Operations", expanded: false);
            AppendNavTreeLink(sb, "Material receive", ResolveUrl("~/MaterialReceive"), IsActive(current, "materialreceive"), false);
            AppendNavTreeLink(sb, "Supplier bills", ResolveUrl("~/SupplierBills"), IsActive(current, "supplierbills"), false, "Bill creation and submission");
            AppendNavTreeLink(sb, "Bill verification", ResolveUrl("~/SupplierBillVerification"), IsActive(current, "supplierbillverification"), false, "Accountant Executive review");
            AppendNavTreeLink(sb, "Accounting vouchers", ResolveUrl("~/VoucherPosting"), IsActive(current, "voucherposting"), false);
            AppendNavTreeLink(sb, "Voucher approval", ResolveUrl("~/VoucherApproval"), IsActive(current, "voucherapproval"), false);
            AppendNavGroupEnd(sb);

            AppendNavGroupStart(sb, "reports", "Reports", expanded: false);
            AppendNavTreeLink(sb, "Supplier ledger", ResolveUrl("~/SupplierLedgerReport"), IsActive(current, "supplierledgerreport"), false, "Supplier ledger statement");
            AppendNavTreeLink(sb, "AP aging", ResolveUrl("~/ApAgingReport"), IsActive(current, "apagingreport"), false, "Accounts payable aging");
            AppendNavTreeLink(sb, "General ledger", ResolveUrl("~/GeneralLedgerReport"), IsActive(current, "generalledgerreport"), false, "General ledger report");
            AppendNavTreeLink(sb, "Trial balance", ResolveUrl("~/TrialBalanceReport"), IsActive(current, "trialbalancereport"), false);
            AppendNavTreeLink(sb, "Payment register", ResolveUrl("~/PaymentRegisterReport"), IsActive(current, "paymentregisterreport"), false, "Supplier payment register");
            AppendNavGroupEnd(sb);

            AppendNavTreeEnd(sb);

            return sb.ToString();
        }

        private static void AppendNavTreeStart(StringBuilder sb)
        {
            sb.Append("<ul class=\"erp-nav-tree\">");
        }

        private static void AppendNavTreeEnd(StringBuilder sb)
        {
            sb.Append("</ul>");
        }

        private static void AppendNavTreeLink(
            StringBuilder sb,
            string text,
            string href,
            bool active,
            bool disabled = false,
            string title = null)
        {
            sb.Append("<li class=\"erp-nav-tree-item\">");
            AppendNavLink(sb, text, href, active, disabled, title);
            sb.Append("</li>");
        }

        private static void AppendNavGroupStart(StringBuilder sb, string groupId, string label, bool expanded)
        {
            var expandedAttr = expanded ? "true" : "false";
            var collapsedClass = expanded ? string.Empty : " erp-nav-group-collapsed";

            sb.Append("<li class=\"erp-nav-group");
            sb.Append(collapsedClass);
            sb.Append("\" data-nav-group=\"");
            sb.Append(HttpUtility.HtmlAttributeEncode(groupId));
            sb.Append("\">");

            sb.Append("<button type=\"button\" class=\"erp-nav-group-toggle\" data-nav-group=\"");
            sb.Append(HttpUtility.HtmlAttributeEncode(groupId));
            sb.Append("\" aria-expanded=\"");
            sb.Append(expandedAttr);
            sb.Append("\" aria-controls=\"erp-nav-group-");
            sb.Append(HttpUtility.HtmlAttributeEncode(groupId));
            sb.Append("\">");

            sb.Append("<span class=\"erp-nav-group-label\">");
            sb.Append(HttpUtility.HtmlEncode(label));
            sb.Append("</span>");
            sb.Append("<span class=\"erp-nav-chevron\" aria-hidden=\"true\"></span>");
            sb.Append("</button>");

            sb.Append("<ul class=\"erp-nav-group-items\" id=\"erp-nav-group-");
            sb.Append(HttpUtility.HtmlAttributeEncode(groupId));
            sb.Append("\">");
        }

        private static void AppendNavGroupEnd(StringBuilder sb)
        {
            sb.Append("</ul></li>");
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