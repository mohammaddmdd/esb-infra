using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels;
namespace Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Helpers
{
    public class CommonHelper
    {
        public static List<object> ConvertCamelConditionStatementToPascal(List<object> conditionStatement)
        {
            if (conditionStatement == null) return null;

            var objects = new List<object>();
            foreach (var item in conditionStatement)
            {
                if (item == null)
                    objects.Add(null);
                else
                {
                    string body = string.Empty;
                    if (item.GetType().FullName != "System.String")
                        body = item.ToSafeJson().ToString();
                    else
                        body = item.ToString();

                    if (body.StartsWith('{'))
                    {
                        object actionStaement = body.JsonDeserialize<ResultConditionStatement>();
                        objects.Add(actionStaement);
                    }
                    else if (body.StartsWith('['))
                    {
                        var innerObject = body.JsonDeserialize<List<object>>();
                        var conditionStatements = ConvertCamelConditionStatementToPascal(innerObject).ToList();
                        objects.Add(conditionStatements);
                    }
                    else
                        objects.Add(body);
                }
            }
            return objects;
        }
        public static List<object> ConvertCamelActionStatementToPascal(List<object> actionStatement)
        {
            if (actionStatement == null) return null;

            var objects = new List<object>();
            foreach (var item in actionStatement)
            {
                if (item == null)
                    objects.Add(null);
                else
                {
                    string body = string.Empty;
                    if (item.GetType().FullName != "System.String")
                        body = item.ToSafeJson().ToString();
                    else
                        body = item.ToString();

                    if (body.StartsWith('{'))
                    {
                        object actionStatemnt = body.JsonDeserialize<ResultActionStatement>();
                        objects.Add(actionStatemnt);
                    }
                    else if (body.StartsWith('['))
                    {
                        var innerObject = body.JsonDeserialize<List<object>>();
                        var actionStatements = ConvertCamelConditionStatementToPascal(innerObject).ToList();
                        objects.Add(actionStatements);
                    }
                    else
                        objects.Add(body);
                }
            }
            return objects;
        }
    }
}
