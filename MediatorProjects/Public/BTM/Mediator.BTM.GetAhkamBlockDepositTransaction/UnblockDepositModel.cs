using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BTM.GetAhkamBlockDepositTransaction
{
    class UnblockDepositModel
    {
        public int Organization { get; set; }
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public string BlockLetterNumber { get; set; }
    }
}
