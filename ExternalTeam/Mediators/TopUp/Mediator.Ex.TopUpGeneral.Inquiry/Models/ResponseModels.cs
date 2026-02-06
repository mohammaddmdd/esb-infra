using Mediator.Ex.TopUpGeneral.Inquiry.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.TopUpGeneral.Inquiry.Models
{
    public class Response
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }        
    }

    public class EbtekarResponse : Response
    {
        public ResponseData ResultData { get; set; }
    }

    public class ParsianResponse : Response
    {
        public string TransactionId { get; set; }
    }
}
