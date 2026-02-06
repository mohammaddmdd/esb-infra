using Mediator.ShahkarPlus.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.ShahkarPlus.Models
{
    public class InternalServerErrorResult
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("messageCode")]
        public string MessageCode { get; set; }

        [JsonProperty("data")]
        public string Data { get; set; }

        public static InternalServerErrorResult Create(string message, string messageCode)
        {
            return new InternalServerErrorResult {
                MessageCode = messageCode,
                Message = message,
                Data = null,
            };
        }
    }
    
    public class EsbResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("response")]
        public long? Response { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        public static EsbResult CreateSuccess(Data data, string requestId)
        {
            if (data is null || string.IsNullOrWhiteSpace(requestId))
                return null;

            return new EsbResult
            {
                Result = data.Result,
                RequestId = requestId,
                Response = data.Response,
                Comment = data.Comment,
                Id = null
            };
        }

        public static EsbResult CreateUnSuccess(string requestId, long? response, string result, string comment)
        {
            if (string.IsNullOrWhiteSpace(requestId) || string.IsNullOrWhiteSpace(comment) || response is null)
                return null;

            return new EsbResult
            {
                Result = result,
                RequestId = requestId,
                Response = response,
                Comment = comment,
                Id = null
            };
        }
    }
}
