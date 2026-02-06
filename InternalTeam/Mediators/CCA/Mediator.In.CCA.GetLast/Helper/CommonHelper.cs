using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.In.CCA.GetLast.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.CCA.GetLast.Helper
{
    public class CommonHelper
    {
        public static void ValidateParameter(InputRequestModel inputRequestModel)
        {
            var erros = new List<ErrorItem>();
            if (inputRequestModel.SearchParameters != null && inputRequestModel.SearchParameters.Any())
            {
                for (int i = 0; i < inputRequestModel.SearchParameters.Count; i++)
                {
                    if (string.IsNullOrEmpty(inputRequestModel.SearchParameters[i].Name))
                    {
                        erros.Add(new ErrorItem() { Code = 3064, ParamName = "Name", ParamPath = $"SearchParameters[{i}].Name" });
                    }
                    if (string.IsNullOrEmpty(inputRequestModel.SearchParameters[i].Value))
                    {
                        erros.Add(new ErrorItem() { Code = 3064, ParamName = "Value", ParamPath = $"SearchParameters[{i}].Value" });
                    }
                }
            }
            if (erros.Any())
                throw new MediatorException("ValidationErr", 1038, erros);
        }

        public static void SetRequestHeaders(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {

            if (!dispatcherMessage.RequestHeaders.ContainsKey("ScoringSubscriberBusinessId"))
            {
                dispatcherMessage.RequestHeaders.Add("ScoringSubscriberBusinessId", new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString()});
            }
            else
                dispatcherMessage.RequestHeaders["ScoringSubscriberBusinessId"] = new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString() };
        }
    }
}