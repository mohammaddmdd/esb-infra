using Mediator.Proxy.Stamp.ReservedStampInquiry.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Proxy.Stamp.ReservedStampInquiry.Models
{
    public class SitaadResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public SiraadResultData ResultData { get; set; }
    }
}
