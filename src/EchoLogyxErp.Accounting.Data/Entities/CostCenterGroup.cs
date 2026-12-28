namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class CostCenterGroup
    {
        public long CostCenterGroupId { get; set; }

        public long CompanyId { get; set; }

        public string GroupName { get; set; } = string.Empty;

        public string Remarks { get; set; }
    }
}