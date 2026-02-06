using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Core.GetMobileNumByCustomerNum
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try { 

            var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
            if (string.IsNullOrEmpty(customerNumber))
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();
                customerNumber = requestItem.CustomerNumber;
            }

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            dispatcherMessage.X_Www_Form_Urlencoded_Content =
                $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list>
                                <usecases  username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                    <usecase pattern=""get-customer-cellphoneNumber-and-verify-status-by-number.txt"" subsystem=""customer"" name=""get-customer-cellphoneNumber-and-verify-status-by-number"">
                                        <request no=""1"">
                                            <parameter key=""customerNumber"" value=""{customerNumber}"" type=""constant""/>
                                         </request>
                                    </usecase>
                                </usecases>
                            </list>";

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
            dynamic deserializedResult = null;

            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async cancellationToken => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchCustomerCellPhoneVO>());

            string endpointResponse;

            if (deserializedResult is SearchCustomerCellPhoneVO result)
            {
                if (result.RsCode.ToLower() == "cu_01")
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, result);
                    dispatcherMessage.SetExtraValue("RealMobileNumber", result.CellPhoneNumber);
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                    endpointResponse = SetUnsuccessfulResult(result.ErrorMessage, message.RsCode);
                    dispatcherMessage.FlowState = false;
                }
            }
            else
            {
                var generalModel = deserializedResult as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                endpointResponse = SetUnsuccessfulResult(generalModel.errorMessage, message.RsCode);
                dispatcherMessage.FlowState = false;

            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }

        private string SetSuccessfulResult(string message, int rsCode, SearchCustomerCellPhoneVO item)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ResultData = new 
                {
                    MobileNum = item.CellPhoneNumber,
                    VerifiedMobileNum = item.VerifiedCellPhoneNumber
                }
            }.ToJson();
        }
        private string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }
    }

}
