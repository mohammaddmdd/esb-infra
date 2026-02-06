using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models.Responses
{
    public class SearchGroupPayaDetailsResponseModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public List<ResultSearchGroupPaya> SearchGroupPaya { get; set; }
    }

    public class ResultSearchGroupPaya
    {
        static List<string> indexes = new List<string> { "-1", "-2", "-3", "-4", "-5", "-6", "-7", "-8", "-9" };
        private string transactionId;
        public string EndNew { get; set; }

        public decimal Amount { get; set; }

        public string DestinationIban { get; set; }

        public string TransactionId
        {
            get => transactionId; set => transactionId = indexes.Contains(value?[^2..]) ?
                    value?[..^2] : value;
        }
        public string NewFormatState { get; set; }

        public bool IsSuccess { get; set; }
        public string SrcTMBillNumber { get; set; }

    }
}
