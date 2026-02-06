using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.ModernBanking.BlockModernUserAccess
{


    class ErrorResponseModel
    {
        public Validations validations { get; set; }
        public string code { get; set; }
        public string message { get; set; }
        public string Error { get; set; }
    }

    class Validations
    {
        [JsonProperty("input.AuthenticationMethod")]
        public string[] inputAuthenticationMethod { get; set; }
    }
}
