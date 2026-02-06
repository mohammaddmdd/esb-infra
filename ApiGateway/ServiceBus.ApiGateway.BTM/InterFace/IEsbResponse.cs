using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.InterFace
{
    public class IEsbResponse
    {
        bool IsSuccess { get; set; }
        string Message { get; set; }
        int RsCode { get; set; }
        object ResultData { get; set; }
    }
}
