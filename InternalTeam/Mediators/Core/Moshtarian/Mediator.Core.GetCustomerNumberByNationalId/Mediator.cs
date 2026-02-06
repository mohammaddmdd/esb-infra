using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using System.Collections.Generic;

namespace Mediator.Core.GetCustomerNumberByNationalId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var nationalId = dispatcherMessage.GetExtraValue<string>("NationalId");
                if (string.IsNullOrEmpty(nationalId))
                {
                    var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                    nationalId = requestItem.NationalId;
                }

                GenerateXmlRequest(dispatcherMessage, nationalId);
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
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                var castModel = await endPointResponse.XmlDeserialize<GeneralVO>();
                var nationalId = dispatcherMessage.GetExtraValue<string>("NationalId");

                if (castModel.RsCode.ToLower() == "cu_01")
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);
                    var customerNumber = castModel.OtherValues.GetValue("customerNumber");
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, customerNumber);
                    dispatcherMessage.SetExtraValue("CustomerNumber", customerNumber);

                    if (dispatcherMessage.GetExtraValue<bool>("RepeatPrevStep"))
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorIndex - 1;
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);
                    if (!string.IsNullOrEmpty(castModel.ErrorMessage))
                        message.FaMessage = castModel.ErrorMessage;

                    if (string.IsNullOrEmpty(nationalId) || dispatcherMessage.MediatorNamespaces.Contains("Mediator.Shaparak.CardHolderAuthenticationStart") || dispatcherMessage.MediatorNamespaces.Contains("Mediator.Cms.CardHolderAuthenticationStart"))
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    else
                    {
                        var errorMessage = await requestManager.GetResultMessageByRsCode(1676);
                        message.RsCode = errorMessage.RsCode;
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                        if (!dispatcherMessage.MediatorNamespaces.Contains("Mediator.In.Core.GuaranteeFileListByCustomerNumber.Start"))
                            dispatcherMessage.FlowState = false;
                        dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    }
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("CustomerInformation", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private void GenerateXmlRequest(DispatcherMessage dispatcherMessage, string nationalId)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8"" ?>
                                                                <list>
                                                                  <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                                                  <usecase pattern=""get-customer-number-by-national-code.txt"" subsystem=""customer"" name=""get-customer-number-by-national-code"">
                                                                    <request no=""1"">
                                                                        <parameter key=""nationalCode"" value=""{nationalId}"" type=""constant""/>
                                                                    </request>
                                                                   </usecase>
                                                                   </usecases>
                                                                </list>";
        }
    }
}
