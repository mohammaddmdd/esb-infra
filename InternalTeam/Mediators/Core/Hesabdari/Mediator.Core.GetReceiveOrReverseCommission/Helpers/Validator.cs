using Mediator.Core.GetReceiveOrReverseCommission.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.Core.GetReceiveOrReverseCommission.Helpers
{
    public class Validator
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (inputRequestModel.Item != null && inputRequestModel.Item.Any(x => (string.IsNullOrEmpty(x.Name) && !string.IsNullOrEmpty(x.Param)) || (string.IsNullOrEmpty(x.Param) && !string.IsNullOrEmpty(x.Name))))
            {
                throw new MediatorException("", 1038, new ErrorItem { Code = 1038, ParamName = "Item" });
            }
        }
    }
}