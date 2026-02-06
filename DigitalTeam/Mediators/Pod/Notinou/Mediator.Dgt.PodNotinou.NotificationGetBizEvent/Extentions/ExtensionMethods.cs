using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResultModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Extentions
{
    public static class ExtensionMethods
    {
        public static string ToSafeStringDateTimeWithoutDefault(this long? diffMiliseconds, ILogger logger)
        {
            string result;
            try
            {
                if (!(diffMiliseconds == null || diffMiliseconds == 0))
                {
                    var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                    result = dateTime.ToString("yyyy/MM/dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                }
                else
                    result = null;

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Error_ToSafeStringDateTimeWithoutDefault", ex);
                result = null;
            }
            return result;
        }

        internal static List<object> ToPascalConditionStatement(this List<object> conditionStatements, ILogger logger)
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
                            object condition = body.JsonDeserialize<ConditionStatementResult>();
                            objects.Add(condition);
                        }
                        else if (body.StartsWith("["))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var conditions = ToPascalConditionStatement(innerObject, logger).ToList();
                            objects.Add(conditions);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertCamelConditionStatementToPascal_Error:{ex.Message}");
                throw new MediatorException("ConvertCamelConditionStatementToPascalFailed", 0);
            }

            return objects;
        }

        internal static List<object> ToPascalActionStatement(this List<object> conditionStatements, ILogger logger)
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
                            object condition = body.JsonDeserialize<ActionStatementResult>();
                            objects.Add(condition);
                        }
                        else if (body.StartsWith("["))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var conditions = ToPascalActionStatement(innerObject, logger).ToList();
                            objects.Add(conditions);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ConvertCamelActionStatementToPascal_Error:{ex.Message}");
                throw new MediatorException("ConvertCamelActionStatementToPascalFailed", 0);
            }

            return objects;
        }
    }


}
