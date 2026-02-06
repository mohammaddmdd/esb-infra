using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.OutputRequestModels;
using Digital.Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Helpers
{
    public class CommonHelperTest
    {
        internal static List<object> ConvertActionStatementPascalObjectToCamel(List<object> actionStatements)
        {
            if (actionStatements == null) return null;

            var objects = new List<object>();

            try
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
                            object actionStaement = body.JsonDeserialize<OutputOperandTest>();
                            objects.Add(actionStaement);
                        }
                        else if (body.StartsWith("["))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var actionStaements = ConvertActionStatementPascalObjectToCamel(innerObject).ToList();
                            objects.Add(actionStaements);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception)
            {
                throw new MediatorException("ActionStatements", RsCodeResource.WrongInputParameters.ToSafeInt(), new List<ErrorItemWithValue>());
            }

            return objects;
        }

        internal static List<object> ConvertCamelConditionStatementToPascal(List<object> conditionStatements)
        {
            if (conditionStatements == null) return null;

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
                            object condition = body.JsonDeserialize<OutputConditionStatementTest>();
                            objects.Add(condition);
                        }
                        else if (body.StartsWith("["))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var conditions = ConvertCamelConditionStatementToPascal(innerObject).ToList();
                            objects.Add(conditions);
                        }
                        else
                            objects.Add(body);
                    }
                }
            }
            catch (Exception)
            {
                throw new MediatorException("ConditionStatement", RsCodeResource.WrongInputParameters.ToSafeInt(), new List<ErrorItemWithValue>());
            }

            return objects;
        }
    }
}
