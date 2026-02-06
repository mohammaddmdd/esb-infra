using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.In.CCA.ScoringFilter.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System;

namespace Mediator.In.CCA.ScoringFilter.Helper
{
    public class CommonHelper
    {
        public static bool ValidateStartDate(InputRequestModel inputRequestModel)
        {
            string sPattern1 = @"^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}.\d{0,16})Z$";
            string sPattern2 = @"^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}.\d{0,17})$";

            if (string.IsNullOrEmpty(inputRequestModel.StartDate))
            {
                return true;
            }
            if (!string.IsNullOrEmpty(inputRequestModel.StartDate))
            {
                if (System.Text.RegularExpressions.Regex.IsMatch(inputRequestModel.StartDate, sPattern1)
                || System.Text.RegularExpressions.Regex.IsMatch(inputRequestModel.StartDate, sPattern2))
                {
                    return true;
                }
            }
            throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "StartDate" } });
        }


        public static bool ValidateEndDate(InputRequestModel inputRequestModel)
        {
            string sPattern1 = @"^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}.\d{0,16})Z$";
            string sPattern2 = @"^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}.\d{0,17})$";

            if (string.IsNullOrEmpty(inputRequestModel.EndDate))
            {
                return true;
            }
            if (!string.IsNullOrEmpty(inputRequestModel.EndDate))
            {
                if (System.Text.RegularExpressions.Regex.IsMatch(inputRequestModel.EndDate, sPattern1)
                || System.Text.RegularExpressions.Regex.IsMatch(inputRequestModel.EndDate, sPattern2))
                {
                    return true;
                }
            }
            throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "EndDate" } });
        }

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
                dispatcherMessage.RequestHeaders.Add("ScoringSubscriberBusinessId", new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString() });
            }
            else
                dispatcherMessage.RequestHeaders["ScoringSubscriberBusinessId"] = new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString() };
        }
    }
}