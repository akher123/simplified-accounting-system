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

    internal static class CostCenterGroupStoredProcedures
    {
        public const string GetCostCenterGroups = "[accounting].GetCostCenterGroups";
        public const string GetCostCenterGroupById = "[accounting].GetCostCenterGroupById";
        public const string CreateCostCenterGroup = "[accounting].CreateCostCenterGroup";
        public const string UpdateCostCenterGroup = "[accounting].UpdateCostCenterGroup";
        public const string DeleteCostCenterGroup = "[accounting].DeleteCostCenterGroup";
    }

    internal static class CostCenterStoredProcedures
    {
        public const string GetCostCenters = "[accounting].GetCostCenters";
        public const string GetCostCenterById = "[accounting].GetCostCenterById";
        public const string CreateCostCenter = "[accounting].CreateCostCenter";
        public const string UpdateCostCenter = "[accounting].UpdateCostCenter";
        public const string DeleteCostCenter = "[accounting].DeleteCostCenter";
    }

    internal static class CurrencyStoredProcedures
    {
        public const string GetCurrencies = "[accounting].GetCurrencies";
        public const string GetCurrencyById = "[accounting].GetCurrencyById";
        public const string CreateCurrency = "[accounting].CreateCurrency";
        public const string UpdateCurrency = "[accounting].UpdateCurrency";
        public const string DeleteCurrency = "[accounting].DeleteCurrency";
    }

    internal static class PaymentModeStoredProcedures
    {
        public const string GetPaymentModes = "[accounting].GetPaymentModes";
        public const string GetPaymentModeById = "[accounting].GetPaymentModeById";
        public const string CreatePaymentMode = "[accounting].CreatePaymentMode";
        public const string UpdatePaymentMode = "[accounting].UpdatePaymentMode";
        public const string DeletePaymentMode = "[accounting].DeletePaymentMode";
    }

    internal static class VoucherTypePaymentModeStoredProcedures
    {
        public const string GetVoucherTypePaymentModes = "[accounting].GetVoucherTypePaymentModes";
        public const string GetMappedPaymentModeIds = "[accounting].GetMappedPaymentModeIds";
        public const string SetVoucherTypePaymentModes = "[accounting].SetVoucherTypePaymentModes";
        public const string DeleteVoucherTypePaymentMode = "[accounting].DeleteVoucherTypePaymentMode";
    }

    internal static class SupplierStoredProcedures
    {
        public const string GetSuppliers = "[accounting].GetSuppliers";
        public const string GetSuppliersForCompany = "[accounting].GetSuppliersForCompany";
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

    internal static class VoucherStoredProcedures
    {
        public const string GetNextVoucherPostNo = "[accounting].GetNextVoucherPostNo";
        public const string VoucherNoExists = "[accounting].VoucherNoExists";
        public const string GetVouchers = "[accounting].GetVouchers";
        public const string GetVoucherById = "[accounting].GetVoucherById";
        public const string GetVoucherLines = "[accounting].GetVoucherLines";
        public const string ClearVoucherTempLines = "[accounting].ClearVoucherTempLines";
        public const string LoadVoucherTempFromVoucher = "[accounting].LoadVoucherTempFromVoucher";
        public const string GetVoucherTempLines = "[accounting].GetVoucherTempLines";
        public const string SaveVoucherTempLine = "[accounting].SaveVoucherTempLine";
        public const string DeleteVoucherTempLine = "[accounting].DeleteVoucherTempLine";
        public const string SaveVoucher = "[accounting].SaveVoucher";
        public const string DeleteVoucher = "[accounting].DeleteVoucher";
        public const string SetVoucherApproval = "[accounting].SetVoucherApproval";
        public const string GetPendingBillVouchers = "[accounting].GetPendingBillVouchers";
    }

    internal static class ReportStoredProcedures
    {
        public const string GetTrialBalanceReport = "[accounting].GetTrialBalanceReport";

        public const string GetVoucherReport = "[accounting].GetVoucherReport";

        public const string GetGeneralLedgerReport = "[accounting].GetGeneralLedgerReport";
        public const string GetSupplierLedgerReport = "[accounting].GetSupplierLedgerReport";
        public const string GetPaymentRegisterReport = "[accounting].GetPaymentRegisterReport";
        public const string GetApAgingReport = "[accounting].GetApAgingReport";
    }

    internal static class SupplierBillStoredProcedures
    {
        public const string GetNextSupplierBillNo = "[accounting].GetNextSupplierBillNo";
        public const string GetSupplierBills = "[accounting].GetSupplierBills";
        public const string GetSupplierBillById = "[accounting].GetSupplierBillById";
        public const string GetSupplierBillDetails = "[accounting].GetSupplierBillDetails";
        public const string GetBillableMaterialReceives = "[accounting].GetBillableMaterialReceives";
        public const string SaveSupplierBill = "[accounting].SaveSupplierBill";
        public const string SubmitSupplierBill = "[accounting].SubmitSupplierBill";
        public const string VerifySupplierBill = "[accounting].VerifySupplierBill";
        public const string GetSupplierBillJournalPreview = "[accounting].GetSupplierBillJournalPreview";
        public const string CreateBvVoucherFromSupplierBill = "[accounting].CreateBvVoucherFromSupplierBill";
    }

    internal static class MaterialReceiveStoredProcedures
    {
        public const string GetNextMRRNo = "[inventory].GetNextMRRNo";
        public const string GetMaterialReceives = "[inventory].GetMaterialReceives";
        public const string GetMaterialReceiveById = "[inventory].GetMaterialReceiveById";
        public const string GetMaterialReceiveDetails = "[inventory].GetMaterialReceiveDetails";
        public const string ClearMaterialReceiveTempDetails = "[inventory].ClearMaterialReceiveTempDetails";
        public const string LoadMaterialReceiveTempFromMaterialReceive = "[inventory].LoadMaterialReceiveTempFromMaterialReceive";
        public const string GetMaterialReceiveTempDetails = "[inventory].GetMaterialReceiveTempDetails";
        public const string SaveMaterialReceiveTempDetail = "[inventory].SaveMaterialReceiveTempDetail";
        public const string DeleteMaterialReceiveTempDetail = "[inventory].DeleteMaterialReceiveTempDetail";
        public const string SaveMaterialReceive = "[inventory].SaveMaterialReceive";
        public const string DeleteMaterialReceive = "[inventory].DeleteMaterialReceive";
    }

    internal static class ItemStoredProcedures
    {
        public const string GetItems = "[inventory].GetItems";
    }

    internal static class ChartOfAccountStoredProcedures
    {
        public const string GetAccountCategories = "[accounting].GetAccountCategories";
        public const string GetAccountClasses = "[accounting].GetAccountClasses";
        public const string GetAccountMains = "[accounting].GetAccountMains";
        public const string GetAccountMaps = "[accounting].GetAccountMaps";
        public const string GetAccounts = "[accounting].GetAccounts";
        public const string GetGlAccountsByAccountMain = "[accounting].GetGlAccountsByAccountMain";
        public const string GetAccountMainById = "[accounting].GetAccountMainById";
        public const string GetAccountMapById = "[accounting].GetAccountMapById";
        public const string GetAccountMapByMapCode = "[accounting].GetAccountMapByMapCode";
        public const string GetAccountById = "[accounting].GetAccountById";
        public const string AccountMainNameExists = "[accounting].AccountMainNameExists";
        public const string AccountMapNameExists = "[accounting].AccountMapNameExists";
        public const string AccountNameExists = "[accounting].AccountNameExists";
        public const string CreateAccountMain = "[accounting].CreateAccountMain";
        public const string CreateAccountMap = "[accounting].CreateAccountMap";
        public const string CreateAccount = "[accounting].CreateAccount";
        public const string UpdateAccountMain = "[accounting].UpdateAccountMain";
        public const string UpdateAccountMap = "[accounting].UpdateAccountMap";
        public const string UpdateAccount = "[accounting].UpdateAccount";
        public const string AccountHasVoucherLines = "[accounting].AccountHasVoucherLines";
        public const string DeleteAccount = "[accounting].DeleteAccount";
    }
}