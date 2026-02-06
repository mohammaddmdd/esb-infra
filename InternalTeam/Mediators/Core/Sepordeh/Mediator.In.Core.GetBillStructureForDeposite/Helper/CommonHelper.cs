using Mediator.In.Core.GetBillStructureForDeposite.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetBillStructureForDeposite.Helper
{
    public class CommonHelper
    {
        public static RequestModel GenerateRequestModel(DispatcherMessage dispatcherMessage)
        {
            RequestModel requestModel = new RequestModel();
            var extraValue = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.CORE.GETDEPOSITNUMBERBYIBAN")?.JsonDeserialize<DepositNumberByIbanResponseModel>();
            if (extraValue != null)
            {
                var extraDeposit = extraValue.ResultData?.DepositNumber;
                requestModel.DepositNumber = !string.IsNullOrEmpty(extraDeposit) ? extraDeposit : requestModel.DepositNumber;
            }
            else
                requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            return requestModel;
        }
    }
}
