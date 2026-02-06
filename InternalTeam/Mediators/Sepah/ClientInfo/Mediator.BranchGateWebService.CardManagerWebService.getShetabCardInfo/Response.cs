using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BranchGateWebService.CardManagerWebService.getShetabCardInfo
{
    class ResponseType
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string ResultData { get; set; }
        public int RsCode { get; set; }
    }
}
