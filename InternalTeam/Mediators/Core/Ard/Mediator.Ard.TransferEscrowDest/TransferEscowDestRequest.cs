using System;

namespace Mediator.Ard.TransferEscrowDest
{
    public class TransferEscowDestRequest
    {
        public string TokenId { get; set; }
    }

    public class DestinationAccountInformation
    {
        public string AccountNumber { get; set; }
        public long Amount { get; set; }
        public string DestinationComment { get; set; }

    }

}
