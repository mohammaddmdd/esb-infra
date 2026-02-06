using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.InfoObject
{
    public class IpgVersion
    {
        public string BankName { get; set; }
        public string Version { get; set; } 
        public List<PublishPattern> Pattern { get; set; }
    }
}
