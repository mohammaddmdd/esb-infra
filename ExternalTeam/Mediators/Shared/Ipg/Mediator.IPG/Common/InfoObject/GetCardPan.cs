using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.InfoObject
{
    public class GetCardPanRequestObject
    {
        public string MerchantId { get; set; }
        //public string TerminalId { get; set; }
        public string BeginTransactionDate { get; set; }
        public string EndTransactionDate { get; set; }
        public string ShaparakRefId { get; set; }

    }


    public class GetCardPanResponseObject
    {
        public string CardNumber { get; set; }
    }
}