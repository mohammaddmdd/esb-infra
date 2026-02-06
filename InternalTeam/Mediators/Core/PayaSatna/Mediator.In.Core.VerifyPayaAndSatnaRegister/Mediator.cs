using Mediator.In.Core.VerifyPayaAndSatnaRegister.Models;
using Microsoft.Extensions.Logging;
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
using System.Threading.Tasks;

namespace Mediator.In.Core.VerifyPayaAndSatnaRegister
{
    public class Meditor : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var hasExtraValue = !string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.IN.CORE.VERIFYPAYAANDSATNAREGISTER"));
                InputRequest requestModel;

                requestModel = hasExtraValue ? dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.IN.CORE.VERIFYPAYAANDSATNAREGISTER").JsonDeserialize<InputRequest>() :
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (requestModel.TransactionKind?.ToUpper() == "PAYA")
                {
                    dispatcherMessage.EndPointModel.EndPointUri += "TransferPublic/VerifyPaya";
                }
                else if (requestModel.TransactionKind?.ToUpper() == "SATNA")
                {

                    dispatcherMessage.EndPointModel.EndPointUri += "TransferPublic/VerifySatna";
                }
                else
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    var msg = await requestManager.GetResultMessageByRsCode(1418);
                    dispatcherMessage.EndPointResponse = ResultModel.CreateUnSuccess(msg).ToJson();
                }

                dispatcherMessage.SecondaryBodyBytes  = requestModel.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                dispatcherMessage.EndPointResponse = ResultModel.Create(serializeResult);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "OutFlowException");
                throw new MediatorException("OutFlowException", 0);
            }
        }

    }
}
