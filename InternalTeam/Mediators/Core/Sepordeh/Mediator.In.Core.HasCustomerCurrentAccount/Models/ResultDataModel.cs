using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.HasCustomerCurrentAccount.Models
{
    public class ResultDataModel
    {
        public bool HasCurrentAccount { get; set; }
        public string Message { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                HasCurrentAccount = responseModel.HasCurrentAccount.ToSafeBool(),
                Message = responseModel.Message
            };
        }
    }
}