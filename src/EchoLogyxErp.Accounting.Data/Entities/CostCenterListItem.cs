namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class CostCenterListItem
    {
        public long CostCenterId { get; set; }

        public long CompanyId { get; set; }

        public long CostCenterGroupId { get; set; }

        public string CostCenterCode { get; set; } = string.Empty;

        public string CostCenterName { get; set; } = string.Empty;

        public string Remarks { get; set; }

        public string GroupName { get; set; } = string.Empty;
    }
}