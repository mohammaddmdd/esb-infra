using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.CRM.GetToken
{
    public class SuccessResponseModel
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
    }

    public class ErrorResponseModel
    {
        public string error { get; set; }
        public string error_description {get;set;}
    }
}
