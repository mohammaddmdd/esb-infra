using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.External.Pichak.TransferChequeWrapper.Models
{
    class PichakRequestModel
    {
        public string holder { get; set; }

        public string bankCode { get; set; }

        public List<Receiver> receivers { get; set; }

        public List<Signers> signers { get; set; }

        public string sayadId { get; set; }

        public int acceptTransfer { get; set; }

        public string description { get; set; }

        public string toIban { get; set; }
        public string reason { get; set; }
        public int? giveBack { get; set; }
    }
    public class Holder
    {
        public string shahabId { get; set; }

        public string idCode { get; set; }

        public int idType { get; set; }
    }

    public class Receiver
    {
        public string name { get; set; }

        public string shahabId { get; set; }

        public string idCode { get; set; }

        public int idType { get; set; }

    }

    public class Signers
    {
        public int legalStamp { get; set; }

        public Signer signer { get; set; }

    }

    public class Signer
    {
        public string name { get; set; }

        public string shahabId { get; set; }

        public string idCode { get; set; }

        public string idType { get; set; }
    }
}
