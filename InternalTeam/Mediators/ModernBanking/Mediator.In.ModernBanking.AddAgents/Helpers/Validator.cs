using Mediator.In.ModernBanking.AddAgents.Models;
using Mediator.In.ModernBanking.AddAgents.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.AddAgents.Helpers
{
    public class Validator
    {
        public static void AccessTokenValidation(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue(Consts.InputTokenName, out var token))
            {
                throw new MediatorException(
                    "Invalid input",
                    1038,
                    new List<ErrorItem>
                    {
                        new ErrorItem
                        {
                            Code = 2941,
                            Desc = string.Empty,
                            ParamName = Consts.InputTokenName,
                            ParamPath = "Header"
                        }
                    });
            }
            else
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey(Consts.OutputTokenName))
                {
                    dispatcherMessage.RequestHeaders.Remove(Consts.OutputTokenName);
                }
                dispatcherMessage.RequestHeaders.Add(Consts.OutputTokenName, token);
            }
        }

        public static void InputValidation(InputRequestModel inputRequestModel)
        {
            if (!inputRequestModel.AgentNationalCodes.Any())
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = string.Empty, ParamName = "AgentNationalCodes" } });
            }
            else if (inputRequestModel.AgentNationalCodes.Any())
            {
                var errorItems = new List<ErrorItem>();
                for (int i = 0; i < inputRequestModel.AgentNationalCodes.Count; i++)
                {
                    if (inputRequestModel.AgentNationalCodes[i] == string.Empty)
                    {
                        errorItems.Add(new ErrorItem { Code = 2941, Desc = string.Empty, ParamName = $"AgentNationalCodes[{i}]", ParamPath = $"AgentNationalCodes[{i}]" });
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
