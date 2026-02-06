using Mediator.Proxy.Gomrok.WS93.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Proxy.Gomrok.WS93.Models
{
    public class NixResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
        
        public NixResultData ResultData { get; set; }
    }
}
