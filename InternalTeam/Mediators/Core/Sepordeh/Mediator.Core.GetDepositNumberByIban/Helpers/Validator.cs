using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Core.GetDepositNumberByIban.Helpers
{
    public class Validator
    {
        public static void IbanValidation(string iban)
        {
            if (!iban.ToLower().StartsWith("ir"))
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "IbanNumber" } });
            }
        }
    }
}
