using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.SwServices
{
    public class GetTransactionByOrgInputModel
    {
        public string OrganizationCode { get; set; }
        public string EndDate { get; set; }
        public string StartDate { get; set; }
        public string TimeStamp { get; set; }

    }
}
