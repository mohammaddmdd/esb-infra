using Mediator.Dgt.Pod.Sso.GetListKeys.Shared;
using Mediator.Dgt.Pod.SSO.GetListKeys.Helpers;
using Mediator.Dgt.Pod.SSO.GetListKeys.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.SSO.GetListKeys.Models;

public class ResultGetListKeys
{
    public long? HandshakeId { get; set; }

    public string KeyId { get; set; }

    public string Identifier { get; set; }

    public string Algorithm { get; set; }

    public string ClientId { get; set; }

    public ResultUser User { get; set; }

    public string PrivateKey { get; set; }

    public string PublicKey { get; set; }

    public string SecretKey { get; set; }

    public string UserIdentity { get; set; }

    public string KeyFormat { get; set; }

    public string ExpireTime { get; set; }

    public List<ResultShareClient> ShareClients { get; set; }



    public static ResultGetListKeys Create(Response data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultGetListKeys
        {
            HandshakeId = data.HandshakeId,
            KeyId = data.KeyId,
            Algorithm = data.Algorithm,
            ClientId = data.ClientId,
            Identifier = data.Identifier,
            KeyFormat = data.KeyFormat,
            PrivateKey = data.PrivateKey,
            PublicKey = data.PublicKey,
            SecretKey = data.SecretKey,
            UserIdentity = data.UserIdentity,
            ExpireTime = data.ExpireTime != null ? ExtensionMethods.ConvertMillisecondToDateTimeString(data.ExpireTime, ConstVariables.ResultDateTimeFormat, logger) : null,
            User = ResultUser.Create(data.User),
            ShareClients = data.ShareClients?.Select(ResultShareClient.Create).ToList()
        };
    }
}
