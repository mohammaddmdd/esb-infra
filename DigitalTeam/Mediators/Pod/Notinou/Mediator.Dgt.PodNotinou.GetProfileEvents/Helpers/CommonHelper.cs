using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Shared;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels;

namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Helpers
{
    public class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, long? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

        public static List<object> ConvertCamelConditionStatementToPascal(List<object> conditionStatement, ILogger logger)
        {
            if (conditionStatement == null) return null;

            var objects = new List<object>();
            try
            {
                foreach (var item in conditionStatement)
                {
                    if (item == null)
                        objects.Add(null);
                    else
                    {

                        string body = item.ToString();

                        if (body.StartsWith('{'))
                        {
                            object actionStaement = body.JsonDeserialize<ResultConditionStatement>();
                            objects.Add(actionStaement);
                        }
                        else if (body.StartsWith('['))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var conditionStatements = ConvertCamelConditionStatementToPascal(innerObject, logger).ToList();
                            objects.Add(conditionStatements);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertCamelObjectToPascal_Error:{ex.Message}");
                throw new MediatorException("ConditionStatement", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeTypes.WrongInputParameters, "ActionStatements") });
            }
            return objects;
        }
        public static List<object> ConvertCamelActionStatementToPascal(List<object> actionStatement, ILogger logger)
        {
            if (actionStatement == null) return null;

            var objects = new List<object>();
            try
            {
                foreach (var item in actionStatement)
                {
                    if (item == null)
                        objects.Add(null);
                    else
                    {

                        string body = item.ToString();

                        if (body.StartsWith('{'))
                        {
                            object actionStaement = body.JsonDeserialize<ResultActionStatement>();
                            objects.Add(actionStaement);
                        }
                        else if (body.StartsWith('['))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var actionStatements = ConvertCamelConditionStatementToPascal(innerObject, logger).ToList();
                            objects.Add(actionStatements);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertCamelObjectToPascal_Error:{ex.Message}");
                throw new MediatorException("ActionStatement", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeTypes.WrongInputParameters, "ActionStatements") });
            }
            return objects;
        }
    }
}
