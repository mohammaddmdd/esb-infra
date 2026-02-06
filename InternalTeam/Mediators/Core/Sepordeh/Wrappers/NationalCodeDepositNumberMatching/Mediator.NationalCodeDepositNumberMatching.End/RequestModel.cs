using System;
using System.Collections.Generic;

namespace Mediator.NationalCodeDepositNumberMatching.End
{
    public class ResponseModel
    {
        public List<string> IbanList { get; set; }
        public List<string> AccountNumberList { get; set; }
    }
}
