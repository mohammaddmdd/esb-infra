using Mediator.Dgt.Pod.SSO.ShareKeyId.Helpers;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResultModels;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.ShareKeyId.Models
{
    public class ResultData
    {
        public string KeyId { get; set; }

        public string Algorithm { get; set; }

        public string Identifier { get; set; }

        public string ClientId { get; set; }

        public string PublicKey { get; set; }

        public string PrivateKey { get; set; }

        public string SecretKey { get; set; }

        public string UserIdentity { get; set; }

        public string KeyFormat { get; set; }

        public string ExpireTime { get; set; }

        public ResultUser User { get; set; }

        public List<ResultShareClient> ShareClients { get; set; }
        public List<string> DuplicateClientId { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null || !string.IsNullOrWhiteSpace(response.ErrorDescription))
                return null;

            return new ResultData()
            {
                Algorithm = response.Algorithm,
                ClientId = response.ClientId,
                ExpireTime = response.ExpireTime.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.DateTimeFormatString),
                Identifier = response.Identifier,
                KeyFormat = response.KeyFormat,
                KeyId = response.KeyId,
                PrivateKey = response.PrivateKey,
                PublicKey = response.PublicKey,
                SecretKey = response.SecretKey,
                UserIdentity = response.UserIdentity,
                User = ResultUser.Create(response.User),
                ShareClients = response.ShareClients?.Select(ResultShareClient.Create).ToList(),
                DuplicateClientId = response.DuplicateClientId?.ToList()
            };
        }
    }
}
