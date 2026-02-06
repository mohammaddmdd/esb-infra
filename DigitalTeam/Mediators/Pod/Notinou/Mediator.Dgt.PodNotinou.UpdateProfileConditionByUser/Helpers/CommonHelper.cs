using Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Models.OutputRequestModels;
using Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNullOrWhiteSpace(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(propertyName, data);
        }

        public static List<object> ConvertPascalActionStatementToCamel(List<object> actionStatements, ILogger logger)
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
                            object actionStatement = body.JsonDeserialize<OutputActionStatement>();
                            objects.Add(actionStatement);
                        }
                        else if (body.StartsWith('['))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var actions = ConvertPascalActionStatementToCamel(innerObject, logger).ToList();
                            objects.Add(actions);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertPascalObjectToCamel_Error:{ex.Message}");
                throw new MediatorException("ActionStatements", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeTypes.WrongInputParameters, "ActionStatements") });
            }

            return objects;
        }

        public static List<object> ConvertPascalConditionStatementToCamel(List<object> conditionStatements, ILogger logger)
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
                            object conditionStatement = body.JsonDeserialize<OutputConditionStatement>();
                            objects.Add(conditionStatement);
                        }
                        else if (body.StartsWith('['))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var conditions = ConvertPascalConditionStatementToCamel(innerObject, logger).ToList();
                            objects.Add(conditions);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertPascalObjectToCamel_Error:{ex.Message}");
                throw new MediatorException("ConditionStatements", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeTypes.WrongInputParameters, "ConditionStatements") });
            }
            return objects;
        }
    }
}
