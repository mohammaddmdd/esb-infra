using Mediator.In.Core.InstallmentRepayment.Helpers;
using Mediator.In.Core.InstallmentRepayment.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.InstallmentRepayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                requestModel.TransactionId = await CommonHelper.AddTransactionAsync(dispatcherMessage, requestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, requestModel);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                Message message;
                dynamic deserializeResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (deserializeResponse is ResponseModel responseModel)
                {
                    if (responseModel?.SearchLoanFileVO == null || !responseModel.SearchLoanFileVO.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        await CommonHelper.CompeleteTransaction(dispatcherMessage, message);
                    }
                    else
                    {
                        var searchLoanFileItem = responseModel?.SearchLoanFileVO?.FirstOrDefault();
                        message = await requestManager.GetThirdPartyResultMessages("Core", searchLoanFileItem?.RsCode);
                        if (message.RsCode == 1)
                        {
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, searchLoanFileItem?.TransactionCode);
                            await CommonHelper.CompeleteTransaction(dispatcherMessage, message, searchLoanFileItem?.RsCode, searchLoanFileItem?.TransactionCode);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(searchLoanFileItem?.ErrorMessage))
                            {
                                message.FaMessage = searchLoanFileItem?.ErrorMessage;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                            await CommonHelper.CompeleteTransaction(dispatcherMessage, message, searchLoanFileItem?.RsCode);
                        }
                    }
                }
                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    await CommonHelper.CompeleteTransaction(dispatcherMessage, message, generalModel.rsCode);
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