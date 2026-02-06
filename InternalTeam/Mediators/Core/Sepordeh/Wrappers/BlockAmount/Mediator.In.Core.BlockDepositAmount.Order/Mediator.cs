
using Mediator.In.Core.BlockDepositAmount.Order.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.BlockDepositAmount.Order
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var iban = dispatcherMessage.GetExtraValue<string>("Iban");
                var isPod = dispatcherMessage.GetExtraValue<bool>("IsPod");
                var isNewDepositBlockStructureEnable = dispatcherMessage.ApiOptions["InCoreIsNewDepositBlockStructureEnable"].ToSafeBool();
                if (isPod && inputRequestModel.BlockPort == Port.Siagh)
                {
                    logger.LogInformation("PodDgt/BlockAccount service called");
                    dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateDigitalRequestModel(inputRequestModel, iban);
                    dispatcherMessage.EndPointModel.EndPointUri += "PodDgt/BlockAccount";
                    dispatcherMessage.ContentType = "application/json";
                }
                else if (isNewDepositBlockStructureEnable)
                {
                    logger.LogInformation("Mediator.In.Core.BlockDepositAmountPhoenix called");
                    dispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.IN.CORE.BLOCKDEPOSITAMOUNTPHOENIX", OutputRequestModel.CreatePhoenixRequestModel(inputRequestModel, iban));

                    var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.BlockDepositAmount");
                    index.IsActive = false;

                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.BlockDepositAmountPhoenix");
                    dispatcherMessage.IsPreMediationStep = true;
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
                var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>()) ?? throw new MediatorException("Digital response is null", 0);
                if (response.ErrorList.AnyNotNull())
                {
                    response.ErrorList.ForEach(error =>
                    {
                        if (error.ParamName.ToLower() == "number")
                        {
                            error.ParamName = "LetterNumber";
                            error.ParamPath = "LetterNumber";
                        }
                        if (error.ParamName.ToLower() == "port")
                        {
                            error.ParamName = "BlockPort";
                            error.ParamPath = "BlockPort";
                        }
                    });
                }
                dispatcherMessage.EndPointResponse = ResultModel.Create(response);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.FlowState = false;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
