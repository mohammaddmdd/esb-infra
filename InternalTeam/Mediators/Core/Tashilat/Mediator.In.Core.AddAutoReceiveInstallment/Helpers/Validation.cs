using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;


namespace Mediator.In.Core.AddAutoReceiveInstallment.Helpers
{
    public class Validation
    {
        public static void ValidateRequest(List<string> depositNumbers)
        {
            if (!depositNumbers.Any() || depositNumbers.Any(string.IsNullOrEmpty))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "DepositNumbers" } });

        }
    }
}
