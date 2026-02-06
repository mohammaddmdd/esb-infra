using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Edgham.ChangeKosarPin2Card
{
    public class OutputRequestModel
    {
        public string CardNumber { get; set; }
        public string Pin { get; set; }
        public string NewPin2 { get; set; }

        internal static OutputRequestModel Set(string cardNumber,string pin, string newPin2)
        {
            if(cardNumber == null)
            {
                return null;
            }
            return new OutputRequestModel
            {
                CardNumber = cardNumber,
                Pin = pin,
                NewPin2 = newPin2
            };
        }
    }
}
