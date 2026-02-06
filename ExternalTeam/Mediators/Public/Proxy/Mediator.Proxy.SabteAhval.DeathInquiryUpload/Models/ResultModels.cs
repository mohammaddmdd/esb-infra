using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Proxy.SabteAhval.DeathInquiryUpload.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty("Issuccess")]
        public bool IsSuccess { get; set; }

        public static Result Set(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            };
        }

        public static Result Set(Response response)
        {
            if (response == null)
                return null;

            return new Result
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.Issuccess 
            };
        }
    }
}
