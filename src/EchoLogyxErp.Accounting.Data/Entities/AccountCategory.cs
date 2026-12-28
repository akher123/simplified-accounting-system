using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class AccountCategory
    {
        public long AccountCategoryId { get; set; }

        public long CompanyId { get; set; }

        public string CategoryCode { get; set; } 

        public string CategoryName { get; set; }
    }
}
