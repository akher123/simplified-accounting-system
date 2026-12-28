using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class AccountClass
    {
        public long AccountClassId { get; set; }

        public long CompanyId { get; set; }

        public long AccountCategoryId { get; set; }

        public string ClassCode { get; set; }

        public string ClassName { get; set; }
    }

}
