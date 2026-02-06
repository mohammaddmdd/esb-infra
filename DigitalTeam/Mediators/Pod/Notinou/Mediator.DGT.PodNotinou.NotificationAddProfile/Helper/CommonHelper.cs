using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Shared;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.Extensions.Logging;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationAddProfile.Helper
{
    public class CommonHelper
    {
        internal static List<object> ConvertActionStatementPascalObjectToCamel(List<object> actionStatements, ILogger logger)
        {
            if (actionStatements == null && !actionStatements.Any()) return null;

            var objects = new List<object>();

            try
            {
                if (actionStatements == null)
                    return null;
                else
                {
                    foreach (var item in actionStatements)
                    {
                        if (item == null)
                            objects.Add(null);
                        else
                        {
                            var body = item.ToString();

                            if (body.StartsWith("{"))
                            {
                                object actionStaement = body.JsonDeserialize<OutputOperand>();
                                objects.Add(actionStaement);
                            }
                            else if (body.StartsWith("["))
                            {
                                var innerObject = body.JsonDeserialize<List<object>>();
                                var actionStaements = ConvertActionStatementPascalObjectToCamel(innerObject, logger).ToList();
                                objects.Add(actionStaements);
                            }
                            else
                                objects.Add(body);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertActionStatementPascalObjectToCamel_Error:{ex.Message}");
                throw new MediatorException("ActionStatements", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeType.WrongInputParameters, "ActionStatements") });
            }

            return objects;
        }

        internal static List<object> ConvertCamelConditionStatementToPascal(List<object> conditionStatements, ILogger logger)
        {
            if (conditionStatements == null && !conditionStatements.Any()) return null;

            var objects = new List<object>();

            try
            {
                foreach (var item in conditionStatements)
                {
                    if (item == null)
                        objects.Add(null);
                    else
                    {
                        var body = item.ToString();

                        if (body.StartsWith("{"))
                        {
                            object condition = body.JsonDeserialize<OutputConditionStatement>();
                            objects.Add(condition);
                        }
                        else if (body.StartsWith("["))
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
                logger.LogError(ex,$"ConvertCamelConditionStatementToPascal_Error:{ex.Message}");                
                throw new MediatorException("ConditionStatement", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeType.WrongInputParameters, "ConditionStatement") });
            }

            return objects;
        }
    }
}
