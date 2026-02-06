using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mediator.In.Core.LoadLegalCustomerAllRelations.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.LoadLegalCustomerAllRelations
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                ValidateRequest(requestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializeResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchEsbRelationVO>());
                if (serializeResult is SearchEsbRelationVO customerBasicInfoResultVO)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", customerBasicInfoResultVO.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, customerBasicInfoResultVO);
                    }
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(customerBasicInfoResultVO.ErrorMessage) ? message.FaMessage : customerBasicInfoResultVO.ErrorMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(model.errorMessage) ? message.FaMessage : model.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
        #region Private Methods     
        private void ValidateRequest(RequestModel requestModel)
        {
            if (string.IsNullOrEmpty(requestModel.CustomerNumber) && string.IsNullOrEmpty(requestModel.NationalCode))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "CustomerNumber" }, new ErrorItem { Code = 2941, ParamName = "NationalCode" } });
        }
        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                        <usecase pattern=""load-legal-customer-all-relations-for-service.txt"" subsystem=""customer"" name=""load-legal-customer-all-relations-for-service"">
                        <request no=""1"">
                        <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                        <parameter key=""nationalCode"" value=""{requestModel.NationalCode}"" type=""constant""/>
                        </request>
                        </usecase>
                        </usecases>
                        </list>";
        }
        #endregion
    }
}
