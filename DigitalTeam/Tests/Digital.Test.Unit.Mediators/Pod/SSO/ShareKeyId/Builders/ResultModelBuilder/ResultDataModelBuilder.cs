using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Shared;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response)
        {
            return new ResultData
            {
                Algorithm = response.Algorithm,
                ClientId = response.ClientId,
                ExpireTime = ExtensionMethods.ToSafeStringDateTimeWithoutDefault(response.ExpireTime, ConstVariables.DateTimeFormatString),
                Identifier = response.Identifier,
                KeyFormat = response.KeyFormat,
                KeyId = response.KeyId,
                PrivateKey = response.PrivateKey,
                PublicKey = response.PublicKey,
                SecretKey = response.SecretKey,
                UserIdentity = response.UserIdentity,
                User = new ResultUser
                {
                    Id = response.User.Id,
                    FirstName = response.User.GivenName,
                    LastName = response.User.FamilyName,
                    Picture = response.User.Picture,
                    UserName = response.User.PreferredUsername
                },
                ShareClients = response.ShareClients.Select(shareClient => new ResultShareClient
                {
                    ClientId = shareClient.ClientId,
                    Name = shareClient.Name,
                    Icon = shareClient.Icon
                }).ToList(),
                DuplicateClientId = response.DuplicateClientId.ToList()



            };
        }

        public ResultData CreateUnSuccessful(Response response)
        {
            return null;
        }
    }
}
