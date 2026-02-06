using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Infra.Fraud.SendToQ
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }

       
    }


}

