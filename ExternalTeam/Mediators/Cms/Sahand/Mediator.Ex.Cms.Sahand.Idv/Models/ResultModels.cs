using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Cms.Sahand.Idv.Models
{
    public interface IResultModel
    {
        int Status { get; set; }
        string Description { get; set; }
    }

    public class SuccessResult : IResultModel
    {
        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("result")]
        public SuccessResultData Result { get; set; }
        public static IResultModel CreateSuccess(Message message, Response response)
        {
            if (message == null)
                return null;

            return new SuccessResult
            {
                Status = (int)Enums.Status.Success,
                Description = !string.IsNullOrWhiteSpace(response.Message) ? response.Message : message.FaMessage,
                Result = SuccessResultData.Set(response)
            };
        }
    }

    public class FailedResult : IResultModel
    {
        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("result")]
        public List<FailedResultData> Result { get; set; }

        public static IResultModel CreateFailed(int status, string message, List<FailedResultData> errorList = null)
        {
            if (message == null)
                return null;

            return new FailedResult
            {
                Status = status,
                Description = message,
                Result = errorList
            };
        }
    }
}
