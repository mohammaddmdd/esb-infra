using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.AcceptCheque.Mock
{
    class ChequeModel
    {
        public string BankCode { get; set; }
        public string SayadId { get; set; }
        public short Accept { get; set; }
        public string AcceptDescription { get; set; }
        public string Acceptor { get; set; }
        public string AcceptorAgent { get; set; }

    }

    class CustomerModel
    {
        public string RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
    }
    class ResultData
    {
        public string CustomerType { get; set; }
        public string NationalCode { get; set; }
        public string Shahab { get; set; }
        public string UniversalId { get; set; }


    }

    class RequestModel
    {
        public string sayadId { get; set; }
        public short accept { get; set; }
        public string acceptDescription { get; set; }
        public Acceptor acceptor { get; set; }
        public Acceptor acceptorAgent { get; set; }
        public string acceptDate { get; set; }

    }

    class Acceptor
    {
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }
    }

}
