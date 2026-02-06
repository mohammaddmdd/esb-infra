using Mediator.Dgt.PodNotinou.InvokeEvent.Helpers;
using Mediator.Dgt.PodNotinou.InvokeEvent.Models.OutputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models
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

        [JsonProperty("label")]
        public string Label { get; set; }

        /// <summary>
        ///لیست نقش های کاربری  
        /// </summary>
        [JsonProperty("roles")]
        public List<string> Roles { get; set; }

        public static OutputRequest Create(InputRequest request, string reqId)
        {
            if (request == null) return null;

            //var recipientInfos = request.RecipientInfos?.Where(x => !OutputRecipientInfos.CheckIsNull(x)).Select(OutputRecipientInfos.Create).ToList();
            //if (recipientInfos == null || !recipientInfos.Any())
            //    recipientInfos = null;

            return new OutputRequest
            {
                FireId = request.FireId,
                RecipientInfos = request.RecipientInfos?.Select(OutputRecipientInfos.Create).ToList(),
                Variables = request.Variables,//CommonHelper.CalcNullObject(request.Variables),
                EmailInfo = OutputEmailInfo.Create(request.EmailInfo),//OutputEmailInfo.CheckIsNull(request.EmailInfo) ? null : OutputEmailInfo.Create(request.EmailInfo),
                PushInfo = OutputPushInfo.Create(request.PushInfo),//OutputPushInfo.CheckIsNull(request.PushInfo) ? null : OutputPushInfo.Create(request.PushInfo),
                TrackerId = reqId,
                Roles = request.Roles,
                Label = request.Label
            };
        }
    }

    public class OutputRequestQueue
    {
        public static string Create(string token, string peerName, int ttl, string methodUrl, OutputRequest outputRequest, ILogger logger)
        {
            var reqStep3 = new RequestThirdWrapper
            {
                body = outputRequest.ToCustomJsonWithIgnoreNull(logger),
                headers = new RequestHeaders { apiToken = new List<string> { token } },
                method = "POST",
                uri = methodUrl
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