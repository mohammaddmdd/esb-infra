using Mediator.In.Core.SearchCustomerActivityRelation.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SearchCustomerActivityRelation.Helper
{
    public class CommonHelper
    {

        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (inputRequestModel.CustomerNumbers == null || !inputRequestModel.CustomerNumbers.AnyNotNull())
            {
                throw new MediatorException("Invalid input request", 1038, new List<ErrorItem>() { new ErrorItem { Code = 1038, ParamName = "CustomerNumbers", ParamPath = "CustomerNumbers" } });
            }
        }
    }
}
