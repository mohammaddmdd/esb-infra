using Mediator.In.Fraud.General.Helpers;
using Mediator.In.Fraud.General.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;

namespace Mediator.In.Fraud.General
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();



                var templateName = dispatcherMessage.StaticValues.GetValue("FraudTemplateName");
  
                var requestType = dispatcherMessage.StaticValues.GetValue("RequestType");

                if (string.IsNullOrEmpty(templateName) || string.IsNullOrEmpty(requestType))
                    throw new MediatorException("Check Service static values", 0);

                Validator.ValidateInputRequest(dispatcherMessage, inputRequestModel,requestType);

                HeadersHelper.AddHeader(dispatcherMessage, inputRequestModel.FdmActor);

                switch (Enum.Parse(typeof(RequestType), requestType))
                {
                    case RequestType.GetDocuments:
                        dispatcherMessage.EndPointModel.EndPointUri += $"Tcm/OutdoorApi/Constraint/{templateName}/Doc";
                        dispatcherMessage.HttpMethod = HttpMethodType.Get;
                        dispatcherMessage.ContentType = "text/plain";
                        break;

                    case RequestType.GetConstraints:
                        dispatcherMessage.EndPointModel.EndPointUri += $"Tcm/OutdoorApi/Constraint/{templateName}/constraints?Take={inputRequestModel.Take}&Skip={inputRequestModel.Skip}";
                        dispatcherMessage.HttpMethod = HttpMethodType.Get;
                        dispatcherMessage.ContentType = "text/plain";
                        break;

                    case RequestType.GetConstraint:                      
                        dispatcherMessage.EndPointModel.EndPointUri += $"Tcm/OutdoorApi/Constraint/{templateName}/{inputRequestModel.ConstraintId}";
                        dispatcherMessage.HttpMethod = HttpMethodType.Get;
                        dispatcherMessage.ContentType = "text/plain";
                        break;

                    case RequestType.RegisterConstraint:
                        dispatcherMessage.EndPointModel.EndPointUri += $"Tcm/OutdoorApi/Constraint/{templateName}";
                        var registerRestrictionInput = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Dictionary<string, object>>();
                        registerRestrictionInput.Remove(nameof(inputRequestModel.FdmActor));
                        registerRestrictionInput.Remove(nameof(inputRequestModel.ConstraintId));
                        dispatcherMessage.SecondaryBodyBytes = registerRestrictionInput.ToSafeJson().ConvertToBytes();
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/json";
                        break;

                    case RequestType.EnableConstraint:
                        

                        dispatcherMessage.EndPointModel.EndPointUri += $"Tcm/OutdoorApi/Constraint/{templateName}/{inputRequestModel.ConstraintId}/action/enable";
                        dispatcherMessage.HttpMethod = HttpMethodType.Put;
                        dispatcherMessage.ContentType = "text/plain";
                        break;

                    case RequestType.DisableConstraint:
                       
                        dispatcherMessage.EndPointModel.EndPointUri += $"Tcm/OutdoorApi/Constraint/{templateName}/{inputRequestModel.ConstraintId}/action/disable";
                        dispatcherMessage.HttpMethod = HttpMethodType.Put;
                        dispatcherMessage.ContentType = "text/plain";
                        break;

                    case RequestType.EditConstraint:
                       
                        dispatcherMessage.EndPointModel.EndPointUri += $"Tcm/OutdoorApi/Constraint/{templateName}/{inputRequestModel.ConstraintId}";
                        var editRestrictionInput = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Dictionary<string, object>>();
                        editRestrictionInput.Remove(nameof(inputRequestModel.FdmActor));
                        editRestrictionInput.Remove(nameof(inputRequestModel.ConstraintId));
                        dispatcherMessage.SecondaryBodyBytes = editRestrictionInput.ToSafeJson().ConvertToBytes();
                        dispatcherMessage.HttpMethod = HttpMethodType.Put;
                        dispatcherMessage.ContentType = "application/json";
                        break;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    logger.LogWarning("Status code is not success.");
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else
                {
                    var inputRequestModel = dispatcherMessage.GlobalInputBody.JsonDeserialize<InputRequestModel>();
                    var requestType = dispatcherMessage.StaticValues.GetValue("RequestType");

                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    if (responseModel.IsSuccess)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        switch (Enum.Parse(typeof(RequestType), requestType))
                        {
                            case RequestType.GetDocuments:
                            case RequestType.GetConstraints:
                                dispatcherMessage.EndPointResponse = ResultModel.CreateWithArrayResult(message, responseModel);
                                break;

                            case RequestType.GetConstraint:
                            case RequestType.RegisterConstraint:
                            case RequestType.EnableConstraint:
                            case RequestType.DisableConstraint:
                            case RequestType.EditConstraint:
                                dispatcherMessage.EndPointResponse = ResultModel.CreateWithSingleResult(message, responseModel);
                                break;
                        }
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = await ResultModel.CreateWithErrors(requestManager, responseModel);
                    }
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
