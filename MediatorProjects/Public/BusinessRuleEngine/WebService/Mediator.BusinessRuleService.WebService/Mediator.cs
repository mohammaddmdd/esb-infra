using Mediator.BusinessRule.WebService.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.BusinessRule.WebService
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var accessToken = dispatcherMessage.GetExtraValue<string>(MediatorConsts.DashboradApiToken);

                ValidateRequest(dispatcherMessage, accessToken);
                await CreateRequestHeader(dispatcherMessage, logger, accessToken);

                var serviceUrl = GetServiceUrl(dispatcherMessage);
                dispatcherMessage.EndPointModel.EndPointUri = new Uri(new Uri(dispatcherMessage.EndPointModel.EndPointUri), serviceUrl).ToString(); //baseUrl + serviceUrl;
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.ContentType = "application/json";

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }

        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response.IsSuccess)
                {
                    response.ResultData = GetResultData(dispatcherMessage, response.ResultData);
                    response.Message = (await requestManager.GetResultMessageByRsCode(response.RsCode)).FaMessage;
                    dispatcherMessage.EndPointResponse = response.GetResponseJson();
                    return;
                }


                if (response.ResultData != null)
                {
                    var wsEntityExceptionDTO = ((JObject)response.ResultData).ToObject<WsEntityExceptionDTO>();
                    dispatcherMessage.EndPointResponse = new
                    {
                        response.IsSuccess,
                        response.RsCode,
                        Message = wsEntityExceptionDTO.UserMessage,
                    }.ToJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        response.IsSuccess,
                        response.RsCode,
                        Message = (response.RsCode != 0 || string.IsNullOrEmpty(response.Message)) ? (await requestManager.GetResultMessageByRsCode(response.RsCode)).FaMessage : response.Message //GetMessage(requestManager, response),
                    }.ToJson();
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }


        #region PrivateMethods

        private string GetServiceUrl(DispatcherMessage dispatcherMessage)
        {
            string result = "";
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var model = requestContent.JsonDeserialize<Request>();

            var serviceName = dispatcherMessage.RequestResponse.Module.RequestModuleApi.OperationId;

            var clientId = dispatcherMessage.Client.Id;
            switch (serviceName)
            {
                case MediatorConsts.GetTemplates:
                    dispatcherMessage.HttpMethod = HttpMethodType.Get;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}";
                    break;
                case MediatorConsts.GetBusinessRules:
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestContent.JsonDeserialize<ModuleApiName>().ToJson());
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}";
                    break;
                case MediatorConsts.AddBusinessRule:
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestContent.JsonDeserialize<AddBusinessRule>().ToJson());
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}";
                    break;
                case MediatorConsts.EditBusinessRule:
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestContent.JsonDeserialize<EditBusinessRule>().ToJson());
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}";
                    break;
                case MediatorConsts.DeleteBusinessRule:
                    var businessRule = requestContent.JsonDeserialize<BusinessRule>();
                    dispatcherMessage.HttpMethod = HttpMethodType.Delete;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}/{businessRule.RuleId}";
                    break;
                case MediatorConsts.GetBusinessRuleItems:
                    var getBusinessRule = requestContent.JsonDeserialize<BusinessRule>();
                    dispatcherMessage.HttpMethod = HttpMethodType.Get;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}/{getBusinessRule.RuleId}";
                    break;
                case MediatorConsts.AddBusinessRuleItem:
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestContent.JsonDeserialize<AddBusinessRuleItem>().ToJson());
                    dispatcherMessage.HttpMethod = HttpMethodType.Put;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}";
                    break;
                case MediatorConsts.EditBusinessRuleItem:
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestContent.JsonDeserialize<EditBusinessRuleItem>().ToJson());
                    dispatcherMessage.HttpMethod = HttpMethodType.Put;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}";
                    break;
                case MediatorConsts.EditBusinessRuleItemMetaData:
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestContent.JsonDeserialize<EditBusinessRuleItemMetaData>().ToJson());
                    dispatcherMessage.HttpMethod = HttpMethodType.Put;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}";
                    break;
                case MediatorConsts.DeleteBusinessRuleItem:
                    var deleteBusinessRuleItem = requestContent.JsonDeserialize<DeleteBusinessRuleItem>();
                    dispatcherMessage.HttpMethod = HttpMethodType.Delete;
                    result = MediatorConsts.ServiceUrl + @$"{serviceName}/{clientId}/{model?.ApiKey}/{deleteBusinessRuleItem.ItemId}";
                    break;

                default:
                    throw new MediatorException("Service Not Found", 3657, serviceName);
            }

            return result;

        }

        private object GetResultData(DispatcherMessage dispatcherMessage, object resultData)
        {
            object result = null;
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var model = requestContent.JsonDeserialize<Request>();
            var serviceName = dispatcherMessage.RequestResponse.Module.RequestModuleApi.OperationId;
            switch (serviceName)
            {
                case MediatorConsts.GetTemplates:

                    result = ((JArray)resultData).ToObject<List<BusinessRuleTemplate>>() //resultData.ToJson().JsonDeserialize<List<BusinessRuleTemplate>>() //((List<BusinessRuleTemplate>)resultData)
                        .Select(a => new
                        {
                            TemplateId = a.Id,
                            a.Title,
                            //a.RuleType,
                            PropTypes = a.BusinessRuleTemplatePropTypeMaps.Select(b => new
                            {
                                Id = b.BusinessRuleTemplatePropType.Id,
                                b.BusinessRuleTemplatePropType.Name,
                                b.BusinessRuleTemplatePropType.Title,
                                Operators = b.BusinessRuleTemplatePropType.BusinessRuleTemplatePropOperators.Select(c => new
                                {
                                    c.Id,
                                    c.Name,
                                    c.Title,
                                    c.InputType
                                })
                            })
                        });

                    break;
                case MediatorConsts.GetBusinessRules:
                    var webServiceResult = ((JArray)resultData).ToObject<List<BusinessRuleMapDto>>()//resultData.ToJson().JsonDeserialize<IEnumerable<BusinessRuleMapDto>>()
                        .Where(x => x.WebServiceAccess).ToList();
                    result = webServiceResult
                        .Select(a => new
                        {
                            RuleId = a.BrId,
                            TemplateId = a.BrtId,
                            a.Title,
                            TemplateTitle = a.BrtTitle,
                            //TemplateType = a.BrtRuleTypeText,
                            a.IsActive,
                            a.GeneralError,
                            a.ErrorStatusCode,
                        });
                    break;
                case MediatorConsts.AddBusinessRule:
                    result = resultData;
                    break;
                case MediatorConsts.EditBusinessRule:
                    result = GetBoolResult(resultData);
                    break;
                case MediatorConsts.DeleteBusinessRule:
                    result = GetBoolResult(resultData);
                    break;
                case MediatorConsts.GetBusinessRuleItems:
                    var resultStr = resultData.ToJson();
                    var businessRuleDTO = ((JObject)resultData).ToObject<BusinessRuleDTO>(); //(BusinessRuleDTO)resultData; // resultStr.JsonDeserialize<BusinessRuleDTO>();
                    switch (businessRuleDTO.RuleType)
                    {
                        case MediatorConsts.Internal:
                            var businessRuleInternalDTO = ((JObject)resultData).ToObject<BusinessRuleInternalDTO>(); //(BusinessRuleInternalDTO)resultData; //resultStr.JsonDeserialize<BusinessRuleInternalDTO>();
                            result = new
                            {
                                RuleId = businessRuleInternalDTO.Guid,
                                businessRuleInternalDTO.Title,
                                //businessRuleInternalDTO.RuleType,
                                businessRuleInternalDTO.TemplateTitle,
                                businessRuleInternalDTO.IsActive,
                                Items = businessRuleInternalDTO.Items.Select(c => new
                                {
                                    Id = c.Guid,
                                    c.InputPlace,
                                    c.InputSelectorString,
                                    c.ExpectedValue,
                                    c.ErrorStatusCode,
                                    c.GeneralError,
                                    c.SpecificError,
                                    c.IsMandetory,
                                    c.IsActive,
                                    Operator = new
                                    {
                                        Id = c.Operator.Guid,
                                        c.Operator.TypeTitle,
                                        c.Operator.TypeName,
                                        c.Operator.Name,
                                        c.Operator.Title,
                                        c.Operator.InputType //
                                    }
                                }),
                                businessRuleInternalDTO.Inputs,
                                //businessRuleInternalDTO.OutPuts,
                                PropTypes = businessRuleInternalDTO.PropTypes.Select(a => new
                                {
                                    a.TypeName,
                                    a.TypeTitle,
                                    Operators = a.Operators.Select(b => new
                                    {
                                        Id = b.Guid,
                                        b.Name,
                                        b.Title,
                                        b.InputType
                                    })
                                }),
                            };
                            break;
                        case MediatorConsts.ServiceOriented:
                            result = ((JObject)resultData).ToObject<BusinessRuleServiceDTO>(); // (BusinessRuleServiceDTO)resultData;
                            break;
                        case MediatorConsts.OutPut:
                            result = ((JObject)resultData).ToObject<BusinessRuleOutputDto>();//(BusinessRuleOutputDto)resultData;
                            break;
                        case MediatorConsts.OutPutFilter:
                            result = ((JObject)resultData).ToObject<BusinessRuleOutputDto>();//(BusinessRuleInternalDTO)resultData;
                            break;
                        default:
                            throw new MediatorException("RuleType not found.", 3675, "RuleType Not Found :" + businessRuleDTO.RuleType);
                    }
                    break;
                case MediatorConsts.AddBusinessRuleItem:
                    result = resultData;
                    break;
                case MediatorConsts.EditBusinessRuleItem:
                    result = GetBoolResult(resultData);
                    break;
                case MediatorConsts.EditBusinessRuleItemMetaData:
                    result = GetBoolResult(resultData);
                    break;
                case MediatorConsts.DeleteBusinessRuleItem:
                    result = GetBoolResult(resultData);
                    break;

                default:
                    throw new MediatorException("Service Not Found", 3657, serviceName);
            }

            return result;

        }

        private object GetBoolResult(object resultData)
        {
            if (!(resultData is bool) || (bool)resultData)
                return null;
            return (bool)resultData;
        }

        private void ValidateRequest(DispatcherMessage dispatcherMessage, string accessToken)
        {
            if (string.IsNullOrEmpty(accessToken))
                throw new MediatorException("DashBoardApiToken Empty", 2155);
        }

        private async Task CreateRequestHeader(DispatcherMessage dispatcherMessage, ILogger logger, string accessToken)
        {
            var headerKeyValues = new Dictionary<string, string>
            {
                { "Authorization", $"Bearer {accessToken}" }
            };

            CommonHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);
        }

        #endregion
    }
}