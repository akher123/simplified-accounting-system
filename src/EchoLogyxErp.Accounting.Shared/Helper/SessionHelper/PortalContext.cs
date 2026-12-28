namespace EchoLogyxErp.Accounting.Shared.Helper.SessionHelper
{
    public static class PortalContext
    {
        public static PortalUser CurrentUser => SessionManager.GetCurrentUser();

        public static bool IsAuthenticated => CurrentUser != null;

        public static bool IsInRole(string roleCode)
        {
            var user = CurrentUser;
            if (user == null || string.IsNullOrEmpty(roleCode))
            {
                return false;
            }

            return string.Equals(user.RoleCode, roleCode, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}