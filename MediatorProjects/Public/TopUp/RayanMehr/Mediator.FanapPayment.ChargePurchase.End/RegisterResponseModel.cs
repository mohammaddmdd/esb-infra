using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.FanapPayment.ChargePurchase.End
{
    class RegisterResponseModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        public string EChargeId { get; set; }
        public string OperatorTId { get; set; }
    }
}
