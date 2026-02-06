
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Psp.ShopGetToken
{
    public class SuccessResponseModel
    {
        [JsonProperty(PropertyName = "token")]
        public string Token { get; set; }
        [JsonProperty(PropertyName = "username")]
        public string Username { get; set; }
        [JsonProperty(PropertyName = "roles")]
        public List<Authorities> Roles { get; set; }
    }
    public class Authorities
    {
        [JsonProperty(PropertyName = "authority")]
        public string Authority { get; set; }
    }
}