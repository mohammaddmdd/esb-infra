using Mediator.In.Core.CloseCurrentSavingDeposits.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.CloseCurrentSavingDeposits.Helpers
{
    public class Validator
    {
        public static void InputValidation(List<string> DepositNumbers)
        {
                if (!DepositNumbers.Any())
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = string.Empty, ParamName = "DepositNumbers" } });
                }
                else if (DepositNumbers.Any(item => string.IsNullOrEmpty(item)))
                {
                    var errorItems = new List<ErrorItem>();
                    for (int i = 0; i < DepositNumbers.Count; i++)
                    {
                        if (DepositNumbers[i] == string.Empty || DepositNumbers[i] == null)
                        {
                            errorItems.Add(new ErrorItem { Code = 2941, Desc = string.Empty, ParamName = $"DepositNumbers[{i}]", ParamPath = $"DepositNumbers[{i}]" });
                        }
                    }
                    if (errorItems.Any())
                    {
                        throw new MediatorException("Invalid input", 1038, errorItems);
                    }
                }
        }
    }
}
