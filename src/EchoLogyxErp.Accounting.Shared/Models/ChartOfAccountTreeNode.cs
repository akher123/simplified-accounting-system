using System.Collections.Generic;

namespace EchoLogyxErp.Accounting.Shared.Models
{
    public class ChartOfAccountTreeNode
    {
        public long RecordId { get; set; }

        public string ControlCode { get; set; }

        public string ParentCode { get; set; }

        public string Code { get; set; }

        public string MapCode { get; set; }

        public string Text { get; set; }

        public string Name { get; set; }

        public bool Expanded { get; set; }

        public bool HasChildMaps { get; set; }

        public bool HasGlHeads { get; set; }

        public List<ChartOfAccountTreeNode> Items { get; set; } = new List<ChartOfAccountTreeNode>();
    }

    public class ChartOfAccountSaveCommand
    {
        public long CompanyId { get; set; }

        public long RecordId { get; set; }

        public string ControlCode { get; set; }

        public string ChildControlCode { get; set; }

        public string ParentCode { get; set; }

        public string Code { get; set; }

        public string MapCode { get; set; }

        public string Name { get; set; }
    }
}