using Mediator.Cms.GetCustomerCardsList.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Cms.GetCustomerCardsList.Helpers
{
    internal class Validator
    {
        public static void ValidateInputs(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var errorItems = new List<ErrorItem>();
            if (string.IsNullOrEmpty(inputRequestModel.CustomerNumber) && string.IsNullOrEmpty(inputRequestModel.NationalCode))
            {

                errorItems.Add(new ErrorItem { Code = 2941, ParamName = $"CustomerNumber", ParamPath = $"CustomerNumber" });
                errorItems.Add(new ErrorItem { Code = 2941, ParamName = $"NationalCode", ParamPath = $"NationalCode" });
            }

            if (inputRequestModel.CardTypes is not null && inputRequestModel.CardTypes.Any())
            {
                for (int i = 0; i < inputRequestModel.CardTypes.Count; i++)
                {
                    if (string.IsNullOrEmpty(inputRequestModel.CardTypes[i]) || !double.TryParse(inputRequestModel.CardTypes[i], out _))
                    {
                        errorItems.Add(new ErrorItem { Code = 1038, Desc = string.Empty, ParamName = $"CardTypes", ParamPath = $"CardTypes[{i}]" });
                    }
                }
            }
            if (errorItems.Any())
            {
                throw new MediatorException("Invalid input", 1038, errorItems);
            }
        }
    }
}