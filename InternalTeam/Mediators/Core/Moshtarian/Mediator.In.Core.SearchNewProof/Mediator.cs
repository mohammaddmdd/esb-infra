using Mediator.In.Core.SearchNewProof.Models;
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
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.SearchNewProof
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var inquiryOnlineDepositNumberResult = dispatcherMessage.GetExtraValue<string>("InquiryOnlineDepositNumberResponse");
                if (!string.IsNullOrEmpty(inquiryOnlineDepositNumberResult))
                {
                    var onlineDepositInfo = inquiryOnlineDepositNumberResult.JsonDeserialize<CustomersOnlineDepositsInfoResultModel>();
                    if (onlineDepositInfo.IsSuccess && onlineDepositInfo.RsCode == 1 && onlineDepositInfo.ResultData.Any())
                    {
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
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = inquiryOnlineDepositNumberResult;
                        dispatcherMessage.FlowState = false;
                        return;
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = new
                    {
                        ErrorCode = message.RsCode,
                        ErrorMessage = message.FaMessage
                    }.ToJson();
                    logger.LogInformation("InquiryOnlineDepositNumberResponse is Null");
                    dispatcherMessage.FlowState = false;
                    return;
                }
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
                   .FallbackAsync(async (cancellationToken) =>
                       await Policy<dynamic>
                           .Handle<InvalidOperationException>()
                           .FallbackAsync(async (secondCancellationToken) => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchEsbNewProofResultFanap>())
                           .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>()))
                   .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchEsbNewProofResultDotin>());

                if (serializeResult is SearchEsbNewProofResultDotin responseModelDotin)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModelDotin.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.SetDotinResultData(true, message.FaMessage, message.RsCode, responseModelDotin);
                        dispatcherMessage.SetExtraValue("SearchNewProofResponse", dispatcherMessage.EndPointResponse);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.SetDotinResultData(false, string.IsNullOrEmpty(responseModelDotin.ErrorMessage) ? message.FaMessage : responseModelDotin.ErrorMessage, message.RsCode);
                        dispatcherMessage.FlowState = false;
                    }
                }
                else if (serializeResult is SearchEsbNewProofResultFanap responseModelFanap)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModelFanap.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.SetFanapResultData(true, message.FaMessage, message.RsCode, responseModelFanap);
                        dispatcherMessage.SetExtraValue("SearchNewProofResponse", dispatcherMessage.EndPointResponse);
                    }

                    else
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.SetFanapResultData(false, string.IsNullOrEmpty(responseModelFanap.ErrorMessage) ? message.FaMessage : responseModelFanap.ErrorMessage, message.RsCode);
                        dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.SetFanapResultData(false, string.IsNullOrEmpty(model?.errorMessage) ? message.FaMessage : model.errorMessage, message.RsCode);
                    dispatcherMessage.FlowState = false;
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
                                                <usecase pattern=""search-new-proof-for-esb-service.txt"" subsystem=""newproof"" name=""search-new-proof-for-esb-service"">
                                                    <request no=""1"">
                                                        <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                                                        <parameter key=""newProofTypeCode"" value=""{requestModel.NewProofTypeCode}"" type=""constant""/>
                                                    </request>
                                                </usecase>
                                            </usecases>
                                        </list>";
        }


    }
}
