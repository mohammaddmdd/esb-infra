using Mediator.In.Ach.SearchGroupPayaDetails.Start.Models;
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
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Ach.SearchGroupPayaDetails.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isNewPayaSystem = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewPayaSystem", out var value) && value.ToSafeBool();
                if (isNewPayaSystem)
                {
                    dispatcherMessage.ModuleApiSteps.First(step => step.NameSpace.ToUpper() == dispatcherMessage.GetMediatorName()).MediatorStepKind = MediatorStepKind.SelfCallEsb;
                    dispatcherMessage.EndPointModel.EndPointUri = "http://localhost:12000/Paya/SearchDetails";

                    var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                    dispatcherMessage.SecondaryBodyBytes = new
                    {
                        FromDate = inputRequestModel.FromTransactionDate,
                        ToDate = inputRequestModel.ToTransactionDate,
                        inputRequestModel.AsyncTrackerId

                    }.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    dispatcherMessage.IsPreMediationStep = true;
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (responseModel.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(responseModel);
                }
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