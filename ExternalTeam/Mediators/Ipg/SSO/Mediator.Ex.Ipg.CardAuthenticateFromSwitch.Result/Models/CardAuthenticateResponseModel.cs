using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Result.Models
{
    public class CardAuthenticateResponse
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string RefrenceNumber { get; set; }
        public string SeqNumber { get; set; }
        public string TransDate { get; set; }
        public int AppliedPinValidationType { get; set; }
    }
}
