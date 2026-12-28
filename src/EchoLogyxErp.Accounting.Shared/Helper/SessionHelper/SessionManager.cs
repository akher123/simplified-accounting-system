using System.Web;

namespace EchoLogyxErp.Accounting.Shared.Helper.SessionHelper
{
    public static class SessionManager
    {
        public static PortalUser GetCurrentUser()
        {
            var session = HttpContext.Current?.Session;
            if (session == null)
            {
                return null;
            }

            return session[SessionKeys.PortalUser] as PortalUser;
        }

        public static void SetCurrentUser(PortalUser user)
        {
            var session = HttpContext.Current?.Session;
            if (session == null)
            {
                return;
            }

            session[SessionKeys.PortalUser] = user;
        }

        public static void Clear()
        {
            var session = HttpContext.Current?.Session;
            if (session == null)
            {
                return;
            }

            session.Remove(SessionKeys.PortalUser);
            session.Clear();
            session.Abandon();
        }
    }
}