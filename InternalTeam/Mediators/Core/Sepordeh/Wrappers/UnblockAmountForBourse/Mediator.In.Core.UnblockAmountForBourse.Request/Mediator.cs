using Mediator.In.Core.UnblockAmountForBourse.Request.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnblockAmountForBourse.Request
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.SetExtraValue("REQUEST-Mediator.UnblockDepositAmount".ToUpper(), inputRequestModel.ToJson());
                dispatcherMessage.IsPreMediationStep = true;

                if (!string.IsNullOrWhiteSpace(inputRequestModel.PlanUniqueNumber))
                {
                   
                    //dispatcherMessage.MediatorNamespaces.RemoveAt(index);
                    //dispatcherMessage.MediadtorEndPoints.RemoveAt(index);
                    var moduleApiStep = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps
                      .FirstOrDefault(m => m.NameSpace == "Mediator.In.ModernBanking.InquiryBrokerDepositNumber");
                    moduleApiStep.IsActive = false;
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.ModernBanking.InquiryAttorneryDeposit");
                }
                else if (inputRequestModel.BrokerId is not null)
                {
                   
                    var moduleApiStep = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps
                     .FirstOrDefault(m => m.NameSpace == "Mediator.In.ModernBanking.InquiryAttorneryDeposit");
                    moduleApiStep.IsActive = false;
                    //dispatcherMessage.MediatorNamespaces.RemoveAt(index);
                    //dispatcherMessage.MediadtorEndPoints.RemoveAt(index);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.ModernBanking.InquiryBrokerDepositNumber");
                    dispatcherMessage.SetExtraValue("DepositNumber", inputRequestModel.DepositNumber);
                    dispatcherMessage.SetExtraValue("BrokerId", inputRequestModel.BrokerId);
                }
                else
                {
                    int code = inputRequestModel.PlanUniqueNumber is null ? 1038 : 3064;
                    var errorList = new List<ErrorItem>
                    {
                        new ErrorItem { Code = 1038, ParamName = nameof(inputRequestModel.BrokerId) },
                        new ErrorItem { Code = code, ParamName = nameof(inputRequestModel.PlanUniqueNumber) }
                    };
                    throw new MediatorException("InFlowException", 1038, errorList);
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
    }
}