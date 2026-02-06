using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ModernBanking.UnBlockModernUserAccess
{
    class SuccessResponseModel
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
    }


    public class ErrorResponseModel
    {
        public Validations validations { get; set; }
        public string code { get; set; }
        public string message { get; set; }
        public string Error { get; set; }
    }

    public class Validations
    {
        [JsonProperty("input.AuthenticationMethod")]
        public string[] inputAuthenticationMethod { get; set; }
    }

}
