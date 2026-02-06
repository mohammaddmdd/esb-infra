using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;
using Mediator.In.ModernBanking.OfflineTransferRegister.Models;

namespace Mediator.In.ModernBanking.OfflineTransferRegister.Helpers
{
    public class Validator
    {
        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].FirstOrDefault().ToString() };
        }
        public static void InputValidation(InputRequestModel inputRequestModel)
        {
            if (inputRequestModel.Destinations is null && !inputRequestModel.Destinations.Any())
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = string.Empty, ParamName = "Destinations" } });
            }
            if (inputRequestModel.Destinations.Count == 0)
            {
                var errorItems = new List<ErrorItem>() {
                new ErrorItem { Code = 3064, Desc = string.Empty, ParamName = $"Iban", ParamPath = $"Destinations.Iban" },
                new ErrorItem { Code = 3064, Desc = string.Empty, ParamName = $"Amount", ParamPath = $"Destinations.Amount" },
                new ErrorItem { Code = 3064, Desc = string.Empty, ParamName = $"DestinationFullName", ParamPath = $"Destinations.DestinationFullName" }
                };
                if (errorItems.Any())
                {
                    throw new MediatorException("Invalid input", 1038, errorItems);
                }
            }
            if (inputRequestModel.Destinations is not null && inputRequestModel.Destinations.Any())
            {
                var errorItems = new List<ErrorItem>();
                for (int i = 0; i < inputRequestModel.Destinations.Count; i++)
                {
                    if (string.IsNullOrEmpty(inputRequestModel.Destinations[i].Iban))
                    {
                        errorItems.Add(new ErrorItem { Code = 3064, Desc = string.Empty, ParamName = $"Iban", ParamPath = $"Destinations[{i}].Iban" });
                    }
                    if (string.IsNullOrEmpty(inputRequestModel.Destinations[i].Amount) || !double.TryParse(inputRequestModel.Destinations[i].Amount, out _))
                    {
                        errorItems.Add(new ErrorItem { Code = 3064, Desc = string.Empty, ParamName = $"Amount", ParamPath = $"Destinations[{i}].Amount" });
                    }
                    if (string.IsNullOrEmpty(inputRequestModel.Destinations[i].DestinationFullName))
                    {
                        errorItems.Add(new ErrorItem { Code = 3064, Desc = string.Empty, ParamName = $"DestinationFullName", ParamPath = $"Destinations[{i}].DestinationFullName" });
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