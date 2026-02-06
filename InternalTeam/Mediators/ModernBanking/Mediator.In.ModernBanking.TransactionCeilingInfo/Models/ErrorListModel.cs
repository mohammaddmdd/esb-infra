using Mediator.In.ModernBanking.TransactionCeilingInfo.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.TransactionCeilingInfo.Models
{
    public class ErrorListModel
    {
        public static List<ErrorItem> Create(FailedResponseModel failedResponseModel)
        {
            if (failedResponseModel == null || failedResponseModel.Validations == null || !failedResponseModel.Validations.Any())
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();
            foreach (var validation in failedResponseModel.Validations)
            {
                if (validation.Value.Any())
                {
                    var paramName = GetEsbInputName(validation.Key);
                    var errorItem = new ErrorItem { Desc = validation.Value.FirstOrDefault(), Code = (int)RsCodeType.WrongInputParameters, ParamName = paramName, ParamPath = paramName };
                    errorItems.Add(errorItem);
                }
            }
            return errorItems;
        }

        private static string GetEsbInputName(string modernInputName)
        {
            if (InputMapping.ContainsKey(modernInputName))
                return InputMapping[modernInputName];
            else
                return modernInputName;
        }

        public static Dictionary<string, string> InputMapping = new Dictionary<string, string>
        {
            {"input.TrxType" , "TransactionType"},
            {"input.TransferType" , "TransferType"}
        };
    }
}
