using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.ReTopUpSale
{
    public class ReTopUpSaleResponse
    {
        public int RsCode { get; set; }
        public bool IsSuccessful { get; set; }
        public string Message { get; set; }
        public string CommandStatus { get; set; }
        public string OrigResponseMessage { get; set; }
        public string ErrorMsg { get; set; }
        public int ResultCode { get; set; }
        public string TransactionID { get; set; }
        public string SaleID { get; set; }
    }
}
