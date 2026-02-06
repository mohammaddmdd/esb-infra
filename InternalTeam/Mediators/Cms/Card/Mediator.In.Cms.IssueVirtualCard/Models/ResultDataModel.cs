using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Cms.IssueVirtualCard.Models
{
    public class ResultDataModel
    {
        public string CardNumber { get; set; }
        public string ExpireDate { get; set; }
        public static ResultDataModel Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultDataModel
            {
                CardNumber = responseModel.CardPAN,
                ExpireDate = responseModel.ExpireDate
            };
        }
    }
}


