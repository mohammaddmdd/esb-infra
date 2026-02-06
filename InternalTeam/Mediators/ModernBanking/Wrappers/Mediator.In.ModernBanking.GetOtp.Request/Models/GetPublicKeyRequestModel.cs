using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetOtp.Request.Models
{
    public class GetPublicKeyRequestModel
    {
        public List<UserIdentityList> UserIdentityList { get; set; }
    }

    public class UserIdentityList
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;WhiteList(NationalCode,PhoneNumber,UserName,Id)=>1038")]
        public string UserIdentityType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string UserIdentity { get; set; }
    }
}
