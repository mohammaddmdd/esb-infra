using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.In.GetCardInformation.Result.Models
{
    public class CardAuthenticateResponse
    {
        public string RefrenceNumber { get; set; }
        public string SeqNumber { get; set; }
        public string TransDate { get; set; }
        public int AppliedPinValidationType { get; set; }
    }
}
