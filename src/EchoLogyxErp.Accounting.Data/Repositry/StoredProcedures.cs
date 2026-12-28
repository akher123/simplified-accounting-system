namespace EchoLogyxErp.Accounting.Data.Repositry
{
    internal static class CompanyStoredProcedures
    {
        public const string GetCompanies = "[accounting].GetCompanies";
        public const string GetCompanyById = "[accounting].GetCompanyById";
        public const string CreateCompany = "[accounting].CreateCompany";
        public const string UpdateCompany = "[accounting].UpdateCompany";
        public const string DeleteCompany = "[accounting].DeleteCompany";
    }

    internal static class VoucherTypeStoredProcedures
    {
        public const string GetVoucherTypes = "[accounting].GetVoucherTypes";
        public const string GetVoucherTypeById = "[accounting].GetVoucherTypeById";
        public const string CreateVoucherType = "[accounting].CreateVoucherType";
        public const string UpdateVoucherType = "[accounting].UpdateVoucherType";
        public const string DeleteVoucherType = "[accounting].DeleteVoucherType";
    }

    internal static class SupplierStoredProcedures
    {
        public const string GetSuppliers = "[accounting].GetSuppliers";
        public const string GetSupplierById = "[accounting].GetSupplierById";
        public const string CreateSupplier = "[accounting].CreateSupplier";
        public const string UpdateSupplier = "[accounting].UpdateSupplier";
        public const string DeleteSupplier = "[accounting].DeleteSupplier";
    }

    internal static class RoleStoredProcedures
    {
        public const string GetRoles = "[accounting].GetRoles";
        public const string GetRoleById = "[accounting].GetRoleById";
    }

    internal static class UserStoredProcedures
    {
        public const string GetUsers = "[accounting].GetUsers";
        public const string GetUserById = "[accounting].GetUserById";
        public const string GetUserByUserName = "[accounting].GetUserByUserName";
        public const string CreateUser = "[accounting].CreateUser";
        public const string UpdateUser = "[accounting].UpdateUser";
        public const string UpdateUserLastLogin = "[accounting].UpdateUserLastLogin";
    }
}