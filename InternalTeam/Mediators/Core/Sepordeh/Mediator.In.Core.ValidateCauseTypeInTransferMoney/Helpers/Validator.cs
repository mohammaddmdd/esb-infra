using Mediator.In.Core.ValidateCauseTypeInTransferMoney.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ValidateCauseTypeInTransferMoney.Helpers
{
    internal class Validator
    {
        internal static void ValidateInputRequestBody(InputRequestModel inputRequestModel)
        {
            if (!inputRequestModel.Items.AnyNotNull())
            {
                throw new MediatorException("Invalid request body.", 1038, new ErrorItem { Code = 3064, ParamName = "Items", ParamPath = "Items" });
            }
        }
    }
}
