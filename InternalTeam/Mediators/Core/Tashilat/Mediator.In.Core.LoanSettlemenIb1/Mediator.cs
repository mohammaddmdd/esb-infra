using Mediator.In.Core.LoanSettlemenIb1.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Mediator.In.Core.LoanSettlemenIb1.Helpers;

namespace Mediator.In.Core.LoanSettlemenIb1
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var checkTransResponse = await dispatcherMessage.GetTransactionIdVer02();
                if (!checkTransResponse.IsSuccess)
                {
                    throw new MediatorException("Check input TrxId or BTS", checkTransResponse.RsCode);
                }
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel, checkTransResponse.RequestTransactionId);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CommonHelper.AddTranaction(dispatcherMessage, inputRequestModel, logger);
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
                dynamic deserializeResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

                if (deserializeResponse is List responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.SearchLoanFileVO?.rsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        CommonHelper.SetTransactionObject(true, responseModel.SearchLoanFileVO?.errorMessage, message.RsCode.ToString(), message, dispatcherMessage, responseModel.SearchLoanFileVO?.transactionCode);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(responseModel?.SearchLoanFileVO?.errorMessage))
                        {
                            message.FaMessage = responseModel?.SearchLoanFileVO?.errorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        CommonHelper.SetTransactionObject(false, responseModel?.SearchLoanFileVO?.errorMessage, responseModel?.SearchLoanFileVO?.rsCode, message, dispatcherMessage);
                    }
                }
                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    CommonHelper.SetTransactionObject(false, deserializeResponse.errorMessage, deserializeResponse.rsCode, message, dispatcherMessage);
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
