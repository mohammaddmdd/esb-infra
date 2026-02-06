using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.InterFace;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class EsbResponse: IEsbResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public object ResultData { get; set; }
    }
}
