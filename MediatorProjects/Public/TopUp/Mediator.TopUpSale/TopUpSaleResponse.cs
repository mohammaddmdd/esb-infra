using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.TopUpSale
{
    public class TopUpSaleResponse
    {
        public string RsCode { get; set; }
        public string Message { get; set; }
        public string CommandStatus { get; set; }
        public string OrigResponseMessage { get; set; }
        public string ErrorMsg { get; set; }
        public string ResultCode { get; set; }
        public string TransactionID { get; set; }
        public string SaleID { get; set; }
    }
}
