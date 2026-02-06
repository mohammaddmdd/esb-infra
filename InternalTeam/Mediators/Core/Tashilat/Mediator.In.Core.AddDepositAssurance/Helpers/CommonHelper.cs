using Mediator.In.Core.AddDepositAssurance.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;
 

namespace Mediator.In.Core.AddDepositAssurance.Helpers
{
    public static class CommonHelper
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if(inputRequestModel.DepositNumber == null || !inputRequestModel.DepositNumber.Any())
                throw new MediatorException("Invalid DepositNumber", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DepositNumber" } });
           
            for (int i = 0; i < inputRequestModel.DepositNumber.Count; i++)
            {
                if (string.IsNullOrEmpty(inputRequestModel.DepositNumber[i]))
                    throw new MediatorException("Invalid DepositNumber", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DepositNumber[{i}]" } });
            }

            if (inputRequestModel.DepositUsableAmount == null || !inputRequestModel.DepositUsableAmount.Any())
                throw new MediatorException("Invalid DepositUsableAmount", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DepositUsableAmount" } });
            long depositUsableAmount = 0;
           
            for (int i = 0; i < inputRequestModel.DepositUsableAmount.Count; i++)
            {
                if (string.IsNullOrEmpty(inputRequestModel.DepositUsableAmount[i]))
                    throw new MediatorException("Invalid DepositUsableAmount", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DepositUsableAmount[{i}]" } });
                if (!long.TryParse( inputRequestModel.DepositUsableAmount[i],out depositUsableAmount))
                    throw new MediatorException("Invalid DepositUsableAmount", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = $"DepositUsableAmount[{i}]" } });

            }
            
        }

        public static string GetCoreCollectionFormat(this List<string> values)
        {
            if (values != null)
            {
                return string.Join("#", values);
            }
            return "";
        }
    }
}
