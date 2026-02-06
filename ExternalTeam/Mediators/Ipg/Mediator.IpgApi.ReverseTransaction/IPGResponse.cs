using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.IpgApi.ReverseTransaction    
{
    public class IPGResponse
    {
        public int RsCode { get; set; }
        public object ResultData { get; set; }
        public long? RefNumber { get; set; }
        public string TransDate { get; set; }
        public string Message { get; set; }
        public int? SeqNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Amount { get; set; }
    }
}
