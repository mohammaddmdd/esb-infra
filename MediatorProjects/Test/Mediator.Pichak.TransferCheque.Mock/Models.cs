using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.TransferCheque.Mock
{
    public class CustomerDetail
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }

    }

    public class ResultData
    {
        public CustomerType CustomerType { get; set; }
        public string Shahab { get; set; }
        public string NationalCode { get; set; }
        public string UniversalId { get; set; }
    }
    public enum CustomerType
    {
        RealCustomer = 1,
        LegalCustomer,
        ForeignRealCustomer,
        ForeignLegalCustomer
    }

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
    public class PichackFailedResponseModel
    {
        public string errorMessage { get; set; }
        public string errorCode { get; set; }
    }

    public class ResponseModel
    {
        public string resultCode { get; set; }
    }
}
