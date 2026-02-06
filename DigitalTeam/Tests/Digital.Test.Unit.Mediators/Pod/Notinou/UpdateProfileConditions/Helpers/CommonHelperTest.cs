using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.OutputRequstModels;
using Digital.Test.Unit.Shared.Resources;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Helpers
{
    internal class CommonHelperTest
    {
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
                            object actionStaement = body.JsonDeserialize<OutputActionStatementTest>();
                            objects.Add(actionStaement);
                        }
                        else if (body.StartsWith('['))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var actionStaements = ConvertCamelActionStatementToPascal(innerObject, logger).ToList();
                            objects.Add(actionStaements);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertPascalObjectToCamel_Error:{ex.Message}");
                throw new MediatorException("ActionStatements", RsCodeResource.WrongInputParameters.ToSafeInt(), new List<ErrorItemWithValue>() { ExceptionHelperTest.GenerateError(RsCodeResource.WrongInputParameters.ToSafeInt(), "ActionStatements") });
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
                            object conditionStatement = body.JsonDeserialize<OutputConditionStatementTest>();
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
                logger.LogError(ex, $"ConvertPascalObjectToCamel_Error:{ex.Message}");
                throw new MediatorException("ConditionStatements", RsCodeResource.WrongInputParameters.ToSafeInt(), new List<ErrorItemWithValue>() { ExceptionHelperTest.GenerateError(RsCodeResource.WrongInputParameters.ToSafeInt(), "ConditionStatements") });
            }
            return objects;
        }
    }
}