using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResponseModels;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static Response BuildValidModel()
        {
            return new Response()
            {
                ErrorDescription = string.Empty,
                Algorithm = RandomGenerator.StringMaker.Get(),
                ClientId = RandomGenerator.StringMaker.Get(),
                KeyId = RandomGenerator.StringMaker.Get(),
                ExpireTime = RandomGenerator.LongMaker.Get(),
                Error = string.Empty,
                Identifier = RandomGenerator.StringMaker.Get(),
                KeyFormat = RandomGenerator.StringMaker.Get(),
                PrivateKey = RandomGenerator.StringMaker.Get(),
                PublicKey = RandomGenerator.StringMaker.Get(),
                SecretKey = RandomGenerator.StringMaker.Get(),
                UserIdentity = RandomGenerator.StringMaker.Get(),
                User = new ResponseUser
                {
                    FamilyName = RandomGenerator.StringMaker.Get(),
                    GivenName = RandomGenerator.StringMaker.Get(),
                    Id = RandomGenerator.LongMaker.Get(),
                    Picture = RandomGenerator.StringMaker.Get(),
                    PreferredUsername = RandomGenerator.StringMaker.Get()
                },
                ShareClients = new List<ResponseShareClient>
                {
                    new ResponseShareClient
                    {
                        ClientId = RandomGenerator.StringMaker.Get(),
                        Icon = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get()
                    }
                },
                DuplicateClientId = new List<string> { "2", "3" }
            };
        }

        protected static Response BuildBaseNullModel()
        {
            return new Response()
            {
                ErrorDescription = null,
                Algorithm = null,
                ClientId = null,
                KeyId = null,
                ExpireTime = null,
                Error = null,
                Identifier = null,
                KeyFormat = null,
                PrivateKey = null,
                PublicKey = null,
                SecretKey = null,
                UserIdentity = null,
                User = new ResponseUser
                {
                    FamilyName = null,
                    GivenName = null,
                    Id = null,
                    Picture = null,
                    PreferredUsername = null
                },
                ShareClients = new List<ResponseShareClient>
                {
                    new ResponseShareClient
                    {
                        ClientId = null,
                        Icon =  null,
                        Name = null
                    }
                },
                DuplicateClientId = new List<string> { null }
            };
        }
    }
}
