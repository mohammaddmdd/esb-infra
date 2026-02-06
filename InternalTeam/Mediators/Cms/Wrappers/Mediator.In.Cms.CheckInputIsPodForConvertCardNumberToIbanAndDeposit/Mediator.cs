using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.In.Cms.CheckInputIsPodForConvertCardNumberToIbanAndDeposit.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.CheckInputIsPodForConvertCardNumberToIbanAndDeposit
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                CheckBankNameAndSendRequest(dispatcherMessage, requestManager, requestModel, logger);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }

        internal static void CheckBankNameAndSendRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager, RequestModel requestModel, ILogger logger)
        {
            dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);

            if (string.IsNullOrEmpty(bankName))
                logger.LogWarning($"ApiOptions don't have key: BankName");

            CheckIsPod(dispatcherMessage, requestModel, bankName);
        }
        private static void CheckIsPod(DispatcherMessage dispatcherMessage, RequestModel requestModel, string bankName)
        {
            if (bankName.ToLower() == "pasargad" && CheckInputIsPod(dispatcherMessage, requestModel))
            {
                dispatcherMessage.MediatorIndex += 1;
                dispatcherMessage.SetExtraValue("IsPod", "true");
                dispatcherMessage.CallBackMediator = "Mediator.Cms.ConvertCardNumberToIbanAndDeposit".ToUpper();
            }
            else
            {
                dispatcherMessage.MediatorIndex += 2;
                dispatcherMessage.SetExtraValue("IsPod", "false");
            }
        }

        private static void PodValidation(RequestModel requestModel)
        {
            if (!string.IsNullOrEmpty(requestModel.CardNumber) && (requestModel.CardNumber.Length != 16 && requestModel.CardNumber.Length != 19))
                throw new MediatorException("RequestModelValidation", 1675);
        }

        private static bool CheckInputIsPod(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            PodValidation(requestModel);
            return dispatcherMessage.ApiOptions["PodProductList"].Split(',').Any(item => item.Equals(requestModel.CardNumber.Substring(6, 2)));
        }
    }
}