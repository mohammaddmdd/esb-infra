using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Mediator.CI.VerifyShetabCardEnd
{

    public class Request
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }

    }

}
