using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.TopUp.GetToken
{
    public class ResponseModel
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public long expires_in { get; set; }
        public string refresh_token { get; set; }
    }
}
