
using Mediator.In.Bi.ViewDepositTransaction.Models;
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
using System.Net;

namespace Mediator.In.Bi.ViewDepositTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                OutputRequestModel.Create(inputRequestModel, dispatcherMessage);
                dispatcherMessage.EndPointModel.EndPointUri += "key:" + dispatcherMessage.ApiOptions["In-BI-Apikey"];
                dispatcherMessage.EndPointModel.EndPointUri += "/" + dispatcherMessage.StaticValues["ReportGUID"];
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                Message message;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    if (responseModel != null && responseModel.Report.AnyNotNull())
                    {
                        var hasStatic = dispatcherMessage.StaticValues.TryGetValue("IsV2", out string isNewVersion);


                        message = await requestManager.GetResultMessageByRsCode(1);

                        if (hasStatic && isNewVersion.ToSafeBool())

                            dispatcherMessage.EndPointResponse = ResultModelV2.Create(message, responseModel);
                        else

                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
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
