using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;
using Mediator.Dgt.PodNotinou.GetEventsCondition.Shared;
using Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResultModel;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNullOrWhiteSpace(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(propertyName, data);
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

        public static List<object> ConvertCamelActionStatementToPascal(List<object> actionStatements, ILogger logger)
        {
            if (actionStatements == null || !actionStatements.Any()) return null;

            var objects = new List<object>();
            try
            {
                foreach (var item in actionStatements)
                {
                    if (item == null)
                        objects.Add(null);
                    else
                    {
                        string body = item.ToString();

                        if (body.StartsWith('{'))
                        {
                            object actionStatement = body.JsonDeserialize<ResultActionStatement>();
                            objects.Add(actionStatement);
                        }
                        else if (body.StartsWith('['))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var actions = ConvertCamelActionStatementToPascal(innerObject, logger).ToList();
                            objects.Add(actions);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertCamelObjectToPascal_Error:{ex.Message}");
                throw new MediatorException("ActionStatements", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeTypes.WrongInputParameters, "ActionStatements") });
            }

            return objects;
        }

        public static List<object> ConvertCamelConditionStatementToPascal(List<object> conditionStatements, ILogger logger)
        {
            if (conditionStatements == null || !conditionStatements.Any()) return null;

            var objects = new List<object>();
            try
            {
                foreach (var item in conditionStatements)
                {
                    if (item == null)
                        objects.Add(null);
                    else
                    {
                        string body = item.ToString();

                        if (body.StartsWith('{'))
                        {
                            object conditionStatement = body.JsonDeserialize<ResultConditionStatement>();
                            objects.Add(conditionStatement);
                        }
                        else if (body.StartsWith('['))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var conditions = ConvertCamelConditionStatementToPascal(innerObject, logger).ToList();
                            objects.Add(conditions);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertCamelObjectToPascal_Error:{ex.Message}");
                throw new MediatorException("ConditionStatements", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeTypes.WrongInputParameters, "ConditionStatements") });
            }
            return objects;
        }
    }
}
