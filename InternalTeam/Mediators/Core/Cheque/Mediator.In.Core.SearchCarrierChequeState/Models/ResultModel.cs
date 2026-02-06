using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchCarrierChequeState.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultData> ResultData { get; set; }

        public static string Set(Message message, List<ApiChequeDepositSearchResultVO> responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseModel?.Select(x => new ResultData
                {
                    BankCode = x.BankCode,
                    BankName = x.BankName,
                    ChequeAmount = x.ChequeAmount,
                    ChequeDate = x.ChequeDate,
                    ChequeNumber = x.ChequeNumber,
                    ChequeState = x.ChequeState,
                    LastRequestState = x.LastRequestState,
                    LastRequestStateDate = x.LastRequestStateDate,
                    TotalCount = x.TotalCount,
                    ResponseCode = x.ResponseCode,
                    ResponseMessage = x.ResponseMessage,
                    IsChequeStateDeleted = string.IsNullOrEmpty(x.IsChequeStateDeleted) ? null : x.IsChequeStateDeleted.ToSafeBool(),
                    DeleteChequeDepositReason = x.Deletechequedepositreason
                }).ToList()
            }.ToJson();
        }
    }

    public class ResultData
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
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public bool? IsChequeStateDeleted { get; set; }
        public string DeleteChequeDepositReason { get; set; }
    }
}
