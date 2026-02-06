using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Inquiry.InquiaryFinalTrxStatusEnd.Models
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
        public string EndNew { get; set; }

        public decimal Amount { get; set; }

        public string DestinationIban { get; set; }

        public string TransactionId { get; set; }

        public string NewFormatState { get; set; }

        public bool IsSuccess { get; set; }
    }
}
