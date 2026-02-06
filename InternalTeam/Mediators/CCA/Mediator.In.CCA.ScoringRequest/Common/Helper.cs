using Mediator.In.CCA.ScoringRequest.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.ScoringRequest.Common
{
    public static class Helper
    {
        public static void ValidateParameter(List<Parameter> CalculateParameters, List<Parameter> SearchParameters)
        {
            var erros = new List<ErrorItem>();
            if (CalculateParameters.Any())
            {

                for (int i = 0; i < CalculateParameters.Count; i++)
                {
                    if (string.IsNullOrEmpty(CalculateParameters[i].Name))
                    {
                        erros.Add(new ErrorItem() { Code = 3064, ParamName = "Name", ParamPath = $"CalculateParameters[{i}].Name" });
                    }
                    if (string.IsNullOrEmpty(CalculateParameters[i].Value))
                    {
                        erros.Add(new ErrorItem() { Code = 3064, ParamName = "Value", ParamPath = $"CalculateParameters[{i}].Value" });
                    }
                }
            }
            else
                erros.Add(new ErrorItem() { Code = 1038, ParamPath = "CalculateParameters", ParamName = "CalculateParameters" });

            if (SearchParameters.Any())
            {


                for (int i = 0; i < SearchParameters.Count; i++)
                {
                    if (string.IsNullOrEmpty(SearchParameters[i].Name))
                    {
                        erros.Add(new ErrorItem() { Code = 3064, ParamName = "Name", ParamPath = $"SearchParameters[{i}].Name" });
                    }
                    if (string.IsNullOrEmpty(SearchParameters[i].Value))
                    {
                        erros.Add(new ErrorItem() { Code = 3064, ParamName = "Value", ParamPath = $"SearchParameters[{i}].Value" });
                    }
                }
            }
            else
                erros.Add(new ErrorItem() { Code = 1038, ParamPath = "SearchParameters", ParamName = "SearchParameters" });


            if (erros.Any())
                throw new MediatorException("ValidationErr", 1038, erros);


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
