using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.OutputRequstModels;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Helpers
{
    public class CommonHelper
    {
        public static List<object> ConvertCamelActionStatementToPascal(List<object> actionStatements, ILogger logger)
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

                        string body = item.ToString();

                        if (body.StartsWith('{'))
                        {
                            object actionStaement = body.JsonDeserialize<OutputRequestOperand>();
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
                logger.LogError(ex,$"ConvertPascalObjectToCamel_Error:{ex.Message}");
                throw new MediatorException("ActionStatements", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeType.WrongInputParameters, "ActionStatements") });
            }
            return objects;
        }

        public static List<object> ConvertCamelConditionStatementToPascal(List<object> conditionStatements, ILogger logger)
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
                        string body=item.ToString();

                        if (body.StartsWith('{'))
                        {
                            object actionStaement = body.JsonDeserialize<OutputRequestConditionStatement>();
                            objects.Add(actionStaement);
                        }
                        else if (body.StartsWith('['))
                        {
                            var innerObject = body.JsonDeserialize<List<object>>();
                            var actionStaements = ConvertCamelConditionStatementToPascal(innerObject, logger).ToList();
                            objects.Add(actionStaements);
                        }
                        else                        
                            objects.Add(body);                        
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex,$"ConvertPascalObjectToCamel_Error:{ex.Message}");            
                throw new MediatorException("ConditionStatement", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeType.WrongInputParameters, "ConditionStatement") });
            }
            return objects;
        }
    }
}
