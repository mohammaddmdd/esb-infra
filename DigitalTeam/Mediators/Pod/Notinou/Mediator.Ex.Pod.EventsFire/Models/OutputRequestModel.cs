using Mediator.Ex.Pod.EventsFire.Helpers;
using Mediator.Ex.Pod.EventsFire.Models.OutputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Pod.EventsFire.Models
{
    public class OutputRequest
    {
        [JsonProperty("fireId")]
        public string FireId { get; set; }

        [JsonProperty("recipientInfos")]
        public List<OutputRecipientInfos> RecipientInfos { get; set; }

        [JsonProperty("variables")]
        public Dictionary<string, string> Variables { get; set; }

        [JsonProperty("emailInfo")]
        public OutputEmailInfo EmailInfo { get; set; }

        [JsonProperty("pushInfo")]
        public OutputPushInfo PushInfo { get; set; }

        [JsonProperty("trackerId")]

        public string TrackerId { get; set; }

        public static OutputRequest Create(InputRequest data, string reqId)
        {
            if (data == null) return null;

            return new OutputRequest
            {
                FireId = data.FireId,
                RecipientInfos = data.RecipientInfos?.Select(OutputRecipientInfos.Create).ToList(),
                Variables = data.Variables,//CommonHelper.CalcNullObject(data.Variables),
                EmailInfo = OutputEmailInfo.Create(data.EmailInfo),//OutputEmailInfo.CheckIsNull(data.EmailInfo) ? null : OutputEmailInfo.Create(data.EmailInfo),
                PushInfo = OutputPushInfo.Create(data.PushInfo),//OutputPushInfo.CheckIsNull(data.PushInfo) ? null : OutputPushInfo.Create(data.PushInfo),
                TrackerId = reqId
            };
        }
    }

    public class OutputRequestQueue
    {
        public static string Create(string token, string peerName, int ttl, string methodUri, OutputRequest outputRequest, ILogger logger)
        {
            var reqStep3 = new RequestThirdWrapper
            {
                body = outputRequest.ToCustomJsonWithIgnoreNull(logger),
                headers = new RequestHeaders { apiToken = new List<string> { token } },
                method = "POST",
                uri = methodUri//"/events/fire/"
            }.ToSafeJson();

            var reqStep2 = new RequestSecondWrapper
            {
                content = reqStep3,
                peerName = peerName,
                ttl = ttl
            }.ToSafeJson();

            return new RequestFirstWrapper
            {
                content = reqStep2,
                type = 3
            }.ToSafeJson();
        }
    }

    public class RequestHeaders
    {
        public IList<string> apiToken { get; set; }
    }

    public class RequestThirdWrapper
    {
        public string uri { get; set; }
        public string method { get; set; }
        public RequestHeaders headers { get; set; }
        public string body { get; set; }
    }

    public class RequestSecondWrapper
    {
        public string content { get; set; }
        public string peerName { get; set; }
        public long ttl { get; set; }
    }

    public class RequestFirstWrapper
    {
        public int type { get; set; } = 3;
        public string content { get; set; }
    }

}
