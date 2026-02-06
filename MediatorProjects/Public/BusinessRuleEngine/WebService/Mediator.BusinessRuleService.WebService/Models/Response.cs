using System;
using ServiceBus.ApiGateway.Core.Business.Mediator;
namespace Mediator.BusinessRule.WebService
{

    public class Response
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public object ResultData { get; set; }

        internal string GetResponseJson()
        {
            if (ResultData == null)
                return new
                {
                    RsCode,
                    IsSuccess,
                    Message
                }.ToJson();
            else
                return this.ToJson();
        }
    }


}
