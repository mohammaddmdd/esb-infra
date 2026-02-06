using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Core.InquirySatna.End.Models
{
    public class BatchSatnaResponseModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public ResultDataGroupSatna ResultData { get; set; }
    }

    public class ResultDataGroupSatna
    {
        public List<ResultSearchGroupSatna> SearchGroupSatna { get; set; }
    }

    public class ResultSearchGroupSatna
    {
        static List<string> indexes = new List<string> { "-1", "-2", "-3", "-4", "-5", "-6", "-7", "-8", "-9" };
        private string transactionId;

        public string UserReferenceNumber { get; set; }
        public decimal Amount { get; set; }
        public string DestinationIban { get; set; }
        public string TransactionId
        {
            get => transactionId; set => transactionId = indexes.Contains(value?[^2..]) ?
                    value?[..^2] : value;
        }
        public string StatusValue { get; set; }
        public bool IsSuccess { get; set; }
        public string TransactionCode { get; set; }
        public string SrcTMBillNumber { get; set; }


    }

    public class UnSuccessBatch
    {
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }
}
