using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Shared;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.ResultModelBuilder
{
    public class ResultDataTest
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

        public ResultUserTest User { get; set; }

        public List<ResultShareClientTest> ShareClients { get; set; }
        public List<string> DuplicateClientId { get; set; }

        public static ResultDataTest Create(Response response)
        {
            if (response == null || !string.IsNullOrWhiteSpace(response.ErrorDescription))
                return null;

            return new ResultDataTest()
            {
                Algorithm = response.Algorithm,
                ClientId = response.ClientId,
                ExpireTime = response.ExpireTime.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeFormatString),
                Identifier = response.Identifier,
                KeyFormat = response.KeyFormat,
                KeyId = response.KeyId,
                PrivateKey = response.PrivateKey,
                PublicKey = response.PublicKey,
                SecretKey = response.SecretKey,
                UserIdentity = response.UserIdentity,
                User = ResultUserTest.Create(response.User),
                ShareClients = response.ShareClients?.Select(ResultShareClientTest.Create).ToList(),
                DuplicateClientId = response.DuplicateClientId?.ToList()
            };
        }
    }
}