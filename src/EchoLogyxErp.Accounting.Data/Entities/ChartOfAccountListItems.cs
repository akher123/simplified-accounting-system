namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class CreateAccountResult
    {
        public long AccountId { get; set; }

        public string ErrorMessage { get; set; }
    }

    public class AccountCategoryListItem
    {
        public long AccountCategoryId { get; set; }

        public long CompanyId { get; set; }

        public string CategoryCode { get; set; }

        public string CategoryName { get; set; }
    }

    public class AccountClassListItem
    {
        public long AccountClassId { get; set; }

        public long CompanyId { get; set; }

        public long AccountCategoryId { get; set; }

        public string ClassCode { get; set; }

        public string ClassName { get; set; }

        public string CategoryCode { get; set; }
    }

    public class AccountMainListItem
    {
        public long AccountMainId { get; set; }

        public long CompanyId { get; set; }

        public long AccountClassId { get; set; }

        public string MainCode { get; set; }

        public string MainName { get; set; }

        public string ClassCode { get; set; }
    }

    public class AccountMapListItem
    {
        public long AccountMapId { get; set; }

        public long CompanyId { get; set; }

        public long AccountMainId { get; set; }

        public long? ParentAccountMapId { get; set; }

        public string MapCode { get; set; }

        public string MapName { get; set; }

        public string MainCode { get; set; }

        public string ClassCode { get; set; }

        public string ParentMapCode { get; set; }
    }

    public class AccountListItem
    {
        public long AccountId { get; set; }

        public long CompanyId { get; set; }

        public long AccountMainId { get; set; }

        public long AccountMapId { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }

        public string LegacyCode { get; set; }

        public string SerialNo { get; set; }

        public string MapCode { get; set; }

        public string MainCode { get; set; }

        public string ClassCode { get; set; }
    }

    public sealed class ChartOfAccountDataBundle
    {
        public System.Collections.Generic.List<AccountCategoryListItem> Categories { get; set; }

        public System.Collections.Generic.List<AccountClassListItem> Classes { get; set; }

        public System.Collections.Generic.List<AccountMainListItem> Mains { get; set; }

        public System.Collections.Generic.List<AccountMapListItem> Maps { get; set; }

        public System.Collections.Generic.List<AccountListItem> Accounts { get; set; }
    }
}