using Mediator.Ex.SamaCheque.GetMinChequeInfo.Models.SubModels;
using Mediator.Ex.SamaCheque.GetMinChequeInfo.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.SamaCheque.GetMinChequeInfo.Models
{
    public interface IResult { }

    public class Result : IResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

    }

    public class SuccessResult : Result
    {

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SuccessResultData ResultData { get; set; }
        internal static SuccessResult Create(Message message, GetMinimumChequeInfoByIdChequeResultResponse response)
        {
            if (message is null || response is null)
                return null;
            return new SuccessResult
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SuccessResultData.Create(response)
            };
        }
    }

    public class UnsuccessResult : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public UnsuccessResultData ResultData { get; set; }
        internal static UnsuccessResult Create(Message message, GetMinimumChequeInfoByIdChequeResultResponse response, List<ErrorItem> errors)
        {
            if (message is null || response is null)
                return null;
            return new UnsuccessResult
            {
                ErrorList = errors,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = UnsuccessResultData.Create(response)
            };
        }
    }
}
