using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class AccountMain
    {
        public long AccountMainId { get; set; }

        public long CompanyId { get; set; }

        public long AccountClassId { get; set; }

        public string MainCode { get; set; }

        public string MainName { get; set; }
    }
}
