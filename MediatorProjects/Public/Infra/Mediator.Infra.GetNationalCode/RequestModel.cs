using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Infra.GetNationalCode
{

    public class ServiceRequestModel
    {
        public string DepositNumberOrIBAN { get; set; }
        public string DepositNumber { get; set; }
        public string Sheba { get; set; }

    }
    public class RequestModel
    {
        public string srcAccountNumber { get; set; }
        public object DepositNumberOrIBAN { get; set; }
        public List<string> SourceIBans { get; set; }
        public List<string> SourceDeposits { get; set; }
        public List<string> DestIBans { get; set; }
        public List<string> DestDeposits { get; set; }
    }


}
