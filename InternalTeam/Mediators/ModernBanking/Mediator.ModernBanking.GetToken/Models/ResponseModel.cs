using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.ModernBanking.GetToken.Models
{
    class SuccessResponseModel
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
    }

    public class ErrorResponseModel
    {
        public string code { get; set; }
        public string message { get; set; }
        public string Error { get; set; }
    }

}
