using Mediator.In.Core.UnBlockDepositAmount.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.UnBlockDepositAmount.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var isPod = dispatcherMessage.GetExtraValue<bool>("IsPod");
                var isNewDepositBlockStructureEnable = dispatcherMessage.ApiOptions["InCoreIsNewDepositBlockStructureEnable"].ToSafeBool();
                if ((isPod || isNewDepositBlockStructureEnable) && inputRequestModel.UnblockPort == Port.Siagh)
                {
                    dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                    dispatcherMessage.EndPointModel.EndPointUri += "Api/GetIbanByDepositNumber";
                }
                else
                {
                    logger.LogInformation("UnblockDepositAmount Mediator called");

                    List<string> mediatorNameSpacesToRemove = new List<string> {
                        "Mediator.In.Core.UnBlockDepositAmount.Order",
                        "Mediator.In.Core.UnBlockDepositAmountPhoenix",
                        "Mediator.In.Core.UnBlockDepositAmount.End" };

                    foreach (var mediatorNameSpace in mediatorNameSpacesToRemove)
                    {
                        if (dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.Any(s => s.NameSpace == mediatorNameSpace))
                        {
                            var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == mediatorNameSpace);
                            index.IsActive = false;
                        }
                    }

                    if (string.IsNullOrEmpty(inputRequestModel.NationalId))
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.UnblockDepositAmount");
                    else
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.DepositChangeStateNationalCodeMatching");



                    dispatcherMessage.IsPreMediationStep = true;
                }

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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (responseModel != null && responseModel.IsSuccess)
                    dispatcherMessage.SetExtraValue("Iban", responseModel.Iban);
                else
                {
                    logger.LogInformation("Could not get iban from GetIbanByDepositNumber");
                    dispatcherMessage.FlowState = false;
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