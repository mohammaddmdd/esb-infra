using Mediator.In.Pod.GetPublicKey.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.In.Pod.GetPublicKey.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Linq;
using Mediator.In.Pod.GetPublicKey.Helpers;
using Mediator.In.Pod.GetPublicKey.Shared;

namespace Mediator.In.Pod.GetPublicKey.Models
{
    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string KeyId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ExpireTime { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Identifier { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Algorithm { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ClientId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PublicKey { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UserIdentity { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string KeyFormat { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Error { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ErrorDescription { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultUser User { get; set; }


        public static List<ResultData> Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;
            return response.Results?.Select(item => new ResultData
            {
                KeyId = item.KeyId,
                ExpireTime = item.ExpireTime.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.DefaultDateTimeForamt),
                Identifier = item.Identifier,
                Algorithm = item.Algorithm,
                ClientId = item.ClientId,
                PublicKey = item.PublicKey,
                UserIdentity = item.UserIdentity,
                KeyFormat = item.KeyFormat,
                Error = item.Error,
                ErrorDescription = item.ErrorDescription,
                User = ResultUser.Create(item.User)
            }).ToList();
        }
    }

    


}
