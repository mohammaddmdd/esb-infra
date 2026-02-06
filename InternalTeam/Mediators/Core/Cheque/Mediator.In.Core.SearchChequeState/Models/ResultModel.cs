using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchChequeState.Models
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
                    ChequeNumber = x.ChequeNumber,
                    ChequeDate = x.ChequeDate,
                    ChequeAmount = x.ChequeAmount,
                    ChequeState = x.ChequeState,
                    LastRequestState = x.LastRequestState,
                    LastRequestStateDate = x.LastRequestStateDate,
                    TotalCount = x.TotalCount,
                    ResponseMessage = x.ResponseMessage,
                    ResponseCode = x.ResponseCode,
                    IsChequeStateDeleted = string.IsNullOrEmpty(x.IsChequeStateDeleted) ? null : x.IsChequeStateDeleted.ToSafeBool(),
                    Deletechequedepositreason = x.Deletechequedepositreason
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
        public string ResponseMessage { get; set; }
        public string ResponseCode { get; set; }
        public bool? IsChequeStateDeleted { get; set; }
        public string Deletechequedepositreason { get; set; }
    }
}
