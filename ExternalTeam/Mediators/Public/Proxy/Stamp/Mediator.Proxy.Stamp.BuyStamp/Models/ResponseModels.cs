using Mediator.Proxy.Stamp.BuyStamp.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Proxy.Stamp.BuyStamp.Models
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
