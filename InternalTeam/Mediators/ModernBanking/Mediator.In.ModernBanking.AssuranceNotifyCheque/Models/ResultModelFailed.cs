using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;


namespace Mediator.In.ModernBanking.AssuranceNotifyCheque.Models
{
    public class ResultModelFailed : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModelFailed
            {
                IsSuccess = message.RsCode == 1,
                Message = !string.IsNullOrEmpty(errorResponseModel?.Title) ? errorResponseModel.Title : message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errorResponseModel == null ? null : GenerateErrorListItem(errorResponseModel)
            }.ToJson();
        }

        public static List<ErrorItem> GenerateErrorListItem(ErrorResponseModel errorModel)
        {
            if (errorModel == null || errorModel.Errors == null || !errorModel.Errors.Any())
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();
            foreach (var error in errorModel.Errors)
            {
                foreach (var value in error.Value)
                {
                    var propertyName = error.Key?.Split('.')?.LastOrDefault();
                    var paramName = propertyName.FirstOrDefault().ToSafeString().ToUpper() + string.Join("", propertyName.Skip(1));
                    var paramPath = error.Key.Replace(propertyName, paramName);
                    var errorItem = new ErrorItem { Desc = value, Code = 1038, ParamName = paramName, ParamPath = paramPath };
                    errorItems.Add(errorItem);
                }
            }
            return errorItems;
        }
    }

    public class ErrorResponseModel
    {
        [JsonProperty(PropertyName = "title")]
        public string Title { get; set; }

        [JsonProperty(PropertyName = "status")]
        public int Status { get; set; }

        [JsonProperty(PropertyName = "errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}
