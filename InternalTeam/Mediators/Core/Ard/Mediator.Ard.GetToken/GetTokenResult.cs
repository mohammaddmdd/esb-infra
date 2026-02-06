using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ard.GetToken
{
    class GetTokenResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Token { get; set; }
    }
}
