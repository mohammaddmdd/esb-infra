using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Cms.GetCustomerCardsListWrapper.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            return new
            {
                customerNumber = inputRequestModel.CustomerNumber,
                nationalCode = inputRequestModel.NationalCode
            }
            .ToJson()
            .ConvertToBytes();
        }
    }
}
