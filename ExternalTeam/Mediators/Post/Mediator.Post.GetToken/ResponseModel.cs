using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Post.GetToken
{
    class SuccessResponseModel
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public double expires_in { get; set; }

    }
    class FailedResponseModel
    {
        public string error { get; set; }
        public string error_description { get; set; }
    }
}
