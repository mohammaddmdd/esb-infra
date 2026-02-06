using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.InternetPackReserve
{
    public class TopupReserveResponse
    {
        public int ResultCode { get; set; }
        public string Message { get; set; }
        public string SaleId { get; set; }
        public string ErrMsg { get; set; }
    }
}
