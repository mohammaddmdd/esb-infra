using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Mediator.In.Core.UnBlockDepositAmount.Order.Models;
using System.Linq;

namespace Mediator.In.Core.UnBlockDepositAmount.Order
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
                if (isPod && inputRequestModel.UnblockPort == Port.Siagh)
                {
                    logger.LogInformation("PodDgt/UnblockCustomerAccount service called");
                    dispatcherMessage.SecondaryBodyBytes = DigitalRequestModel.CreateRequestModel(inputRequestModel, iban).ConvertToBytes();
                    dispatcherMessage.EndPointModel.EndPointUri += "PodDgt/UnblockCustomerAccount";
                    dispatcherMessage.ContentType = "application/json";
                }
                else if (isNewDepositBlockStructureEnable)
                {
                    logger.LogInformation("UnBlockDepositAmountPhoenix Mediator called");
                    dispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.IN.CORE.UNBLOCKDEPOSITAMOUNTPHOENIX", UnBlockDepositAmountPhoenixRequestModel.CreateRequestModel(inputRequestModel, iban));

                    var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.UnblockDepositAmount");
                    index.IsActive = false;
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.UnBlockDepositAmountPhoenix");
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
                        if (error.ParamName.ToLower() == "port")
                        {
                            error.ParamName = "UnblockPort";
                            error.ParamPath = "UnblockPort";
                        }
                    });
                }
                dispatcherMessage.EndPointResponse = ResultModel.Set(response);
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


