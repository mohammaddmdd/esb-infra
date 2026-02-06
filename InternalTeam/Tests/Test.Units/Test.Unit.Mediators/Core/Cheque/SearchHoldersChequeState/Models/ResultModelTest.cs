using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Models
{
    public class ResultModelTest
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultTest> ResultData { get; set; }

        public static string Set(Message message, ResponseModelTest responseModel = null)
        {
            return new ResultModelTest
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultTest.Set(responseModel)
            }.ToJson();
        }
    }

    public class ResultTest
    {
        public string BankCode { get; set; }

        public string BankName { get; set; }

        public string ChequeNumber { get; set; }

        public string ChequeDate { get; set; }

        public string ChequeAmount { get; set; }

        public string ChequeState { get; set; }

        public string LastRequestState { get; set; }

        public string LastRequestStateDate { get; set; }

        public string TotalCount { get; set; }

        public string ResponseMessage { get; set; }

        public string ResponseCode { get; set; }

        public bool IsChequeStateDeleted { get; set; }

        public string DeleteChequeDepositReason { get; set; }

        public static List<ResultTest> Set(ResponseModelTest responseModel)
        {
            return responseModel?.ApiChequeDepositSearchResultVO?.Select(item => new ResultTest
            {
                BankCode = item.BankCode,
                BankName = item.BankName,
                ChequeNumber = item.ChequeNumber,
                ChequeDate = item.ChequeDate,
                ChequeAmount = item.ChequeAmount,
                ChequeState = item.ChequeState,
                LastRequestState = item.LastRequestState,
                LastRequestStateDate = item.LastRequestStateDate,
                TotalCount = item.TotalCount,
                ResponseMessage = item.ResponseMessage,
                ResponseCode = item.ResponseCode,
                IsChequeStateDeleted = item.IsChequeStateDeleted,
                DeleteChequeDepositReason = item.Deletechequedepositreason
            }).ToList();
        }
    }
}
