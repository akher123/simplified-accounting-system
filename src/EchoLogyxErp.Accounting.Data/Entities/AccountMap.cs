using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class AccountMap
    {
        public long AccountMapId { get; set; }

        public long CompanyId { get; set; }

        public long AccountMainId { get; set; }

        public long? ParentAccountMapId { get; set; }

        public string MapCode { get; set; } 

        public string MapName { get; set; }
    }
}
