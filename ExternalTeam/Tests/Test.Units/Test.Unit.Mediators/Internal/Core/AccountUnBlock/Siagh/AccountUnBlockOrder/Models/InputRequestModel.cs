using System;

namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Models
{
    public class InputRequest
    {
        public string Organization { get; set; }

        public string LetterNumber { get; set; }

        public string AccountNumber { get; set; }

        public string BlockLetterNumber { get; set; }

        public string PersonType { get; set; }

        public string PersonCode { get; set; }

        public bool? IsReal { get; set; }
    }
}

