using System;
using System.Threading.Tasks;
using Mediator.In.Core.GetRealCustomerShahkarByNumber.Models;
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

namespace Mediator.In.Core.GetRealCustomerShahkarByNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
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
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<RealCustomerShahkarInquiryVO>());
                if (serializeResult is RealCustomerShahkarInquiryVO realCustomerShahkarInquiryVO)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", realCustomerShahkarInquiryVO.RsCode);
                    dispatcherMessage.EndPointResponse = message.RsCode == 1
                        ? ResultModel.Set(true, message.FaMessage, message.RsCode, realCustomerShahkarInquiryVO)
                        : ResultModel.Set(false, !string.IsNullOrEmpty(realCustomerShahkarInquiryVO.ErrorMessage) ? realCustomerShahkarInquiryVO.ErrorMessage : 
                        !string.IsNullOrEmpty(realCustomerShahkarInquiryVO.Message) ? realCustomerShahkarInquiryVO.Message:message.FaMessage, message.RsCode);
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, string.IsNullOrEmpty(model.errorMessage) ? message.FaMessage : model.errorMessage, message.RsCode);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }

        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list>
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                            <usecase pattern=""get-real-customer-shahkar-by-number-and-cellPhoneNumber.txt"" subsystem=""customer"" name=""get-real-customer-shahkar-by-number-and-cellPhoneNumber"">
                                <request no=""1"">
                                    <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                                    <parameter key=""cellPhoneNumber"" value=""{requestModel.CellPhoneNumber}"" type=""constant""/>
                                </request>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}
