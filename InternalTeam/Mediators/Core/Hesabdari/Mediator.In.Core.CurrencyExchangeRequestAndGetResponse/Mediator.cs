using Mediator.In.Core.CurrencyExchangeRequestAndGetResponse.Helpers;
using Mediator.In.Core.CurrencyExchangeRequestAndGetResponse.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.CurrencyExchangeRequestAndGetResponse
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                string accessToken = null;
                if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                {
                    accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                    logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
                }

                

                var getTransactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequestModel.TransactionId);
                
                if (!getTransactionModel.IsSuccess)
                    throw new MediatorException("Check input TransactionId or BTS!", getTransactionModel.RsCode);
                

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage,
                    inputRequestModel,getTransactionModel.RequestTransactionId);
                
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                
                await TransactionHelper.AddTransactionAsync(dispatcherMessage, inputRequestModel,getTransactionModel.TransactionId,accessToken,dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"]);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowUnhadeledException", exception);
                throw new MediatorException("InFlowUnhadeledException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
       {
            try
            {
                var generalModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, generalModel);
                }
                else
                {
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
                TransactionHelper.CompeleteTransaction(dispatcherMessage, message, generalModel);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}