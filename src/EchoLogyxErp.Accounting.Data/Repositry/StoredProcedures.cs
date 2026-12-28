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

    internal static class SupplierStoredProcedures
    {
        public const string GetSuppliers = "[accounting].GetSuppliers";
        public const string GetSupplierById = "[accounting].GetSupplierById";
        public const string CreateSupplier = "[accounting].CreateSupplier";
        public const string UpdateSupplier = "[accounting].UpdateSupplier";
        public const string DeleteSupplier = "[accounting].DeleteSupplier";
    }
}