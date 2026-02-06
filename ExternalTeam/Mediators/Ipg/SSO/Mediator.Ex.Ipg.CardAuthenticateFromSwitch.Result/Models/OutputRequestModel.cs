using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Result.Models
{
    public class OutputRequest
    {
        public string CardNumber { get; set; }

        public static OutputRequest Set(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return null;

            return new OutputRequest()
            {
                CardNumber = cardNumber
            };
        }
    }
}
