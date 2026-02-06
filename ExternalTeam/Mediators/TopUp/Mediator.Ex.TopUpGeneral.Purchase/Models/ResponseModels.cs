using Mediator.Ex.TopUpGeneral.Purchase.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.TopUpGeneral.Purchase.Models
{
    public class Response
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }        
    }

    public class EbtekarResponse : Response
    {
        public List<ErrorItem> ErrorList { get; set; }
        public ResponseData ResultData { get; set; }
    }

    public class ParsianTopupSaleResponse : Response
    {
        public string TransactionId { get; set; }

        public string TransactionDate { get; set; }
    }
}
