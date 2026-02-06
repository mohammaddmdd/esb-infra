using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.ResponseModels
{
    public class BaseServiceCallResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }

        public BaseServiceCallResponse()
        {
        }

        public BaseServiceCallResponse(bool isSuccess, int rsCode)
        {
            IsSuccess = isSuccess;
            RsCode = rsCode;
        }

        public static BaseServiceCallResponse Create(bool isSuccess, int rsCode)
        {
            return new BaseServiceCallResponse(isSuccess, rsCode);
        }
    }
}
