using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.BCP.AcceptorList.Models
{
    internal class ResultItem
    {
        public string Iban { get; set; }
        public int Type { get; set; }
        public string DepositNumber { get; set; }
        public string PspCode { get; set; }
    }
}
