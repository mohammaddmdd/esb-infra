using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Edgham.Kowsar.InstallmentPayment.Models
{

    public class PureResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ContractInfo ResultData { get; set; }

    }
}
