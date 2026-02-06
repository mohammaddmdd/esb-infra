using Mediator.Hamyari.RequestLoan.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Hamyari.RequestLoan.Helpers
{
    public class Validation
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (inputRequestModel.LoanScoreTypeCode == 1 && string.IsNullOrEmpty(inputRequestModel.RuleDepositNumber))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "RuleDepositNumber" } });

            if (!inputRequestModel.BankerAgent && string.IsNullOrEmpty(inputRequestModel.CustomerNum))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "CustomerNum" } });
           
            if (!inputRequestModel.BankerAgent && string.IsNullOrEmpty(inputRequestModel.PanelType))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "PanelType" } });

            if (inputRequestModel.BankerAgent && inputRequestModel.LoanThirdPartyDeposits != null &&
                inputRequestModel.LoanThirdPartyDeposits.Any())
                for (int i = 0; i < inputRequestModel.LoanThirdPartyDeposits.Count; i++)
                {
                    if(string.IsNullOrEmpty( inputRequestModel.LoanThirdPartyDeposits[i].DepositNumber))
                        throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = $"DepositNumber[{i}]" } });
                }
                if (inputRequestModel.BankerAgent && string.IsNullOrEmpty(inputRequestModel.ReferenceHamyarCode))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "ReferenceHamyarCode" } });

            if (inputRequestModel.BankerAgent && string.IsNullOrEmpty(inputRequestModel.BankerCode))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "BankerCode" } });
        }
    }
}
