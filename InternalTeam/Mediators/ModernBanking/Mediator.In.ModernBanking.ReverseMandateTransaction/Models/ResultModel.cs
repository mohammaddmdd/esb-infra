using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.ReverseMandateTransaction.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }
        public static string Create(Message message, ResponseModelFailed errorModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errorModel == null ? null : GenerateErrorListItem(errorModel)
            }.ToJson();
        }

        public static List<ErrorItem> GenerateErrorListItem(ResponseModelFailed errorModel)
        {
            if (errorModel == null || errorModel.Errors == null)
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();
            foreach (var validation in errorModel.Errors)
            {
                foreach (var item in validation.Value)
                {
                    errorItems.Add(new ErrorItem { Code = 0, Desc = item, ParamPath = "UniqueNumber", ParamName = "UniqueNumber" });
                }
            }
            return errorItems;
        }
    }
}
