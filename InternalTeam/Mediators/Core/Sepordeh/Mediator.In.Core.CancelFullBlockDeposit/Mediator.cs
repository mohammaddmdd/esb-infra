using Mediator.In.Core.CancelFullBlockDeposit.Helpers;
using Mediator.In.Core.CancelFullBlockDeposit.Models;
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

namespace Mediator.In.Core.CancelFullBlockDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var extraValue = dispatcherMessage.GetExtraValue<string>($"Request-{dispatcherMessage.GetMediatorName()}"?.ToUpper());

                var inputRequestModel = string.IsNullOrWhiteSpace(extraValue)
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>()
                    : extraValue.JsonDeserialize<InputRequestModel>();

                var isPod = dispatcherMessage.GetExtraValue<bool>($"IsPod");
                if (isPod)
                {
                    dispatcherMessage.ModuleApiSteps.First(step => step.NameSpace.ToUpper() == dispatcherMessage.GetMediatorName()).MediatorStepKind = MediatorStepKind.SelfCallEsb;
                    dispatcherMessage.EndPointModel.EndPointUri = "http://localhost:12000/PodDgt/UnblockCustomerAccount";
                    var unblockCustomerAccountInputRequestModel = new UnblockCustomerAccountRequestModel(inputRequestModel);
                    dispatcherMessage.SecondaryBodyBytes = unblockCustomerAccountInputRequestModel.ToSafeJson().ConvertToBytes();
                    logger.LogDebug("Call Digital service.");
                }
                else
                {
                    var getTransactionModel = await CommonHelper.AddTransaction(dispatcherMessage, inputRequestModel);

                    dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel, getTransactionModel.RequestTransactionId);
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    logger.LogDebug("Call Core service.");
                }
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
                var isPod = dispatcherMessage.GetExtraValue<bool>($"IsPod");
                if (isPod)
                {
                    if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    {
                        throw new MediatorException("Digital response is null.", 0);
                    }
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResultModel>();
                    dispatcherMessage.EndPointResponse = responseModel.ToSafeJson();
                }
                else
                {
                    var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.rsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(responseModel.errorMessage))
                        {
                            message.FaMessage = responseModel.errorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                    CommonHelper.UpdateTransaction(dispatcherMessage, responseModel, message);
                }
                dispatcherMessage.ContentType = "application/json";

                dispatcherMessage.SetExtraValue($"Response-{dispatcherMessage.GetMediatorName()}".ToUpper(), dispatcherMessage.EndPointResponse);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
