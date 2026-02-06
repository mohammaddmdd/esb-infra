using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Proxy.Fida.GetIdentificationDocumentTypes.Models
{
    public class Result
    {
        public string EndPointResponse { get; set; }

        public string Message { get; set; }

        public string ResultData { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public static Result Create(Message message,NixResponse response = null)
        {
            if(message is null)
                return null;
            return new Result
            {
                EndPointResponse = response?.ResultData != null ? response.ResultData.ToSafeJson() : string.Empty,
                ResultData = response?.ResultData != null ? response.ResultData.ToSafeJson() : string.Empty,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode
            };
        }
    }
}
