using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Result.Models
{
    public class AuthenticateResult
    {
        public string RefrenceNumber { get; set; }
        public string SeqNumber { get; set; }
        public string TransDate { get; set; }
        public int AppliedPinValidationType { get; set; }

        public static AuthenticateResult Set(CardAuthenticateResponse response)
        {
            if (response == null)
                return null;

            return new AuthenticateResult()
            {
                RefrenceNumber = response.RefrenceNumber,
                SeqNumber = response.SeqNumber,
                TransDate = response.TransDate,
                AppliedPinValidationType = response.AppliedPinValidationType
            };
        }
    }
}
