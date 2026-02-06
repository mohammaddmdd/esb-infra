using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.CancelCheque.Mock
{
    class ChequeModel
    {
        public string SayadId { get; set; }
        public string CancelDescription { get; set; }
        public string Canceller { get; set; }
        public string CancellerAgent { get; set; }
        public string BankCode { get; set; }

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
        public string NationalId { get; set; }  // most of the time is Empty ... for extra validation and checking


    }


    class RequestModel
    {
        public string sayadId { get; set; }
        public string cancelDescription { get; set; }
        public Canceller canceller { get; set; }
        public Canceller cancellerAgent { get; set; }
        public string cancelDate { get; set; }
    }
    class Canceller
    {
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

    }

}
