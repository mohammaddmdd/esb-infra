using Mediator.In.CCA.ScoringByApiServices.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;


namespace Mediator.In.CCA.ScoringByApiServices.Helpers
{
    internal class CommonHelper
    {
        public static void ValidateInputRequest(InputRequestModel inputRequest)
        {
            var errorList = new List<ErrorItem>();
            if (!inputRequest.CalculateParameters.Any())
            {
                errorList.Add(new ErrorItem { Code = 1038, ParamName = $"CalculateParameters", ParamPath = $"CalculateParameters" });
            }
            if (inputRequest.CalculateParameters.Any())
            {
                for (int i = 0; i < inputRequest.CalculateParameters.Count; i++)
                {
                    if (string.IsNullOrEmpty(inputRequest.CalculateParameters[i].Name))
                    {
                        errorList.Add(new ErrorItem { Code = 3064, ParamName = $"Name", ParamPath = $"CalculateParameters[{i}].Name" });
                    }
                    if (string.IsNullOrEmpty(inputRequest.CalculateParameters[i].Value))
                    {
                        errorList.Add(new ErrorItem { Code = 3064, ParamName = $"Value", ParamPath = $"CalculateParameters[{i}].Value" });
                    }
                }
            }

            if (!inputRequest.SearchParameters.Any())
            {
                errorList.Add(new ErrorItem { Code = 1038, ParamName = $"SearchParameters", ParamPath = $"SearchParameters" });
            }
            if (inputRequest.SearchParameters.Any())
            {
                for (int i = 0; i < inputRequest.SearchParameters.Count; i++)
                {
                    if (string.IsNullOrEmpty(inputRequest.SearchParameters[i].Name))
                    {
                        errorList.Add(new ErrorItem { Code = 3064, ParamName = $"Name", ParamPath = $"SearchParameters[{i}].Name" });
                    }
                    if (string.IsNullOrEmpty(inputRequest.SearchParameters[i].Value))
                    {
                        errorList.Add(new ErrorItem { Code = 3064, ParamName = $"Value", ParamPath = $"SearchParameters[{i}].Value" });
                    }
                }
            }
            if (!inputRequest.ApiServicesToBeCalled.Any() || inputRequest.ApiServicesToBeCalled.Any(string.IsNullOrEmpty))
            {
                errorList.Add(new ErrorItem { Code = 1038, ParamName = $"ApiServicesToBeCalled", ParamPath = $"ApiServicesToBeCalled" });
            }
            if (errorList.Any())
                throw new MediatorException("Invalid input", 1038,errorList);
        }

        public static void AddToHeader(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {

            if (!dispatcherMessage.RequestHeaders.ContainsKey("ScoringSubscriberBusinessId"))
                dispatcherMessage.RequestHeaders.Add("ScoringSubscriberBusinessId", new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString() });
            else
                dispatcherMessage.RequestHeaders["ScoringSubscriberBusinessId"] = new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString() };

        }
    }
}
