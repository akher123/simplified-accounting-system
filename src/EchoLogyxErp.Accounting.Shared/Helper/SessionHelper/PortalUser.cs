namespace EchoLogyxErp.Accounting.Shared.Helper.SessionHelper
{
    public class PortalUser
    {
        public long UserId { get; set; }

        public long CompanyId { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string RoleCode { get; set; } = string.Empty;

        public string RoleName { get; set; } = string.Empty;
    }
}