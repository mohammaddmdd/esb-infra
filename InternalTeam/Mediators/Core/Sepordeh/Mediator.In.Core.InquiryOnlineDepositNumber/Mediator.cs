using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using Mediator.In.Core.InquiryOnlineDepositNumber.Models;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.In.Core.InquiryOnlineDepositNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                RequestModel requestModel = new RequestModel();
                var customerInformationResult = dispatcherMessage.GetExtraValue<string>("CustomerInformation");
                if (!string.IsNullOrEmpty(customerInformationResult))
                {
                    var customerInfo = customerInformationResult.JsonDeserialize<CustomerInformationResultModel>();
                    if (customerInfo.IsSuccess)
                        requestModel.CustomerNumber = customerInfo.CustomerNumber;

                    else
                    {
                        dispatcherMessage.EndPointResponse = customerInformationResult;
                        dispatcherMessage.FlowState = false;
                        return;
                    }
                }
                else
                {
                    requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                }

                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(dispatcherMessage, requestModel);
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
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomersDepositsInfoResultVO>());
                if (serializeResult is CustomersDepositsInfoResultVO customerDepositsInfoVo)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", customerDepositsInfoVo.RsCode);
                    dispatcherMessage.EndPointResponse = message.RsCode == 1
                        ? ResultModel.Set(true, message.FaMessage, message.RsCode, customerDepositsInfoVo)
                        : ResultModel.Set(false, string.IsNullOrEmpty(customerDepositsInfoVo.ErrorMessage) ? message.FaMessage : customerDepositsInfoVo.ErrorMessage, message.RsCode);
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, string.IsNullOrEmpty(model?.errorMessage) ? message.FaMessage : model.errorMessage, message.RsCode);
                }
                dispatcherMessage.SetExtraValue("InquiryOnlineDepositNumberResponse", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
        private string GenerateXmlRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                       <list version=""2"">
                       <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                           <usecase name=""send-account-opening-documents"">
                               <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                           </usecase>
                       </usecases>
                       </list>";
        }
    }
}