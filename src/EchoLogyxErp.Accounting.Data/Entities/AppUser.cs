using System;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class AppUser
    {
        public long UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public long RoleId { get; set; }

        public long CompanyId { get; set; }

        public string CompanyName { get; set; }

        public string RoleCode { get; set; }

        public string RoleName { get; set; }

        public bool IsActive { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public long CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public long UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}