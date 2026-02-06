using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Polly;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.GetCardAccountDetailInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var mediatorOptions = dispatcherMessage.ApiOptions;
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    {"serviceName", "getCardAccountDetailInfo"},
                    {"userName", mediatorOptions["CMSHttpUsername"]},
                    {"password", mediatorOptions["CMSHttpPassword"]},
                    {"cardPAN", request.CardNumber}
                };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                IResponse response = null;

                await Policy<IResponse>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async (cancellationToken) => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponseModel>())
                 .ExecuteAsync(async () => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                if(response is ResponseModel responseModel)
                {
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            message.RsCode,
                            Message = message.FaMessage,
                            ResultData = new
                            {
                                responseModel.CreditLimit,
                                responseModel.OpenToBuy,
                                responseModel.MainDebitAmt,
                                responseModel.FeeDebitAmt,
                                responseModel.InterestDebitAmt,
                                responseModel.SuspendDebitAmt,
                                responseModel.TotalDebitAmt,
                                responseModel.ExpireDate,
                                responseModel.MainFacilityAmt,
                                responseModel.InterestFacilityAmt,
                                responseModel.SurchargeFacilityAmt,
                                responseModel.TotalFacilityAmt,
                                responseModel.DiscountAmount,
                                responseModel.TotalPayableAmount,
                                responseModel.TotalPayableAmountWithoutDiscount,
                                responseModel.LastStatementTotalDebitAndTotalInstallmentAmt,
                                responseModel.NextStatementTotalDebitAndTotalInstallmentAmt
                            }

                        }.ToJson();
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, responseModel.Message);
                    }
                }
                else
                {
                    var failedResult = response as FailedResponseModel;
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, failedResult?.Message);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        private string SetUnsuccessResponse(int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }
    }
}
