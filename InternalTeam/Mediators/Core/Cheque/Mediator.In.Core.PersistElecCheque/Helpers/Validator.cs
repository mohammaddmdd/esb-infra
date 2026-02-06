using Mediator.In.Core.PersistElecCheque.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.PersistElecCheque.Helpers
{
    public class Validator
    {
        public static void InputValidate(InputRequestModel inputRequestModel)
        {
            if (!inputRequestModel.Signers.Any())
            {
                throw new MediatorException(string.Empty, 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Signers", ParamPath = "Signers" } });
            }
        }
    }
}
