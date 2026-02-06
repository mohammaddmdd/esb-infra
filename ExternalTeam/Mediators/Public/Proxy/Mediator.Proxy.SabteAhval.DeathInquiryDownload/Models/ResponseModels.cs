using Mediator.Proxy.SabteAhval.DeathInquiryDownload.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;

namespace Mediator.Proxy.SabteAhval.DeathInquiryDownload.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public ResponseData ResultData { get; set; }
    }
}