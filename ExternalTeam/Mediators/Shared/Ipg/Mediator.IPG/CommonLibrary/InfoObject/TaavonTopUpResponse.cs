using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPG.CommonLibrary.InfoObject
{
    public class TaavonTopUpResponse
    {
        public string invoiceId { get; set; }
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string transactionId { get; set; }
        public string otherParams { get; set; }
    }
}
