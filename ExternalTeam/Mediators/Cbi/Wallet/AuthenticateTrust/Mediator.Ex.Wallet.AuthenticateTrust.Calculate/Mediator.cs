using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Wallet.AuthenticateTrust.Calculate.Models;
using Mediator.Ex.Wallet.AuthenticateTrust.Calculate.Shared;

namespace Mediator.Ex.Wallet.AuthenticateTrust.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customerDetails = dispatcherMessage.GetExtraValue<string>(MediatorConst.CustomerDetails);
                if (string.IsNullOrWhiteSpace(customerDetails))
                    throw new MediatorException("BodyResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var coreInputRequest = customerDetails.JsonDeserialize<CoreInputRequest>();

                if (coreInputRequest is null)
                    throw new MediatorException("CoreResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (!coreInputRequest.IsSuccess)
                    throw new MediatorException("NationalCodeIsUnsuccess", (int)RsCodeType.InvalidServerResponse);

                if (coreInputRequest.ResultData is null)
                    throw new MediatorException("CoreResultDataIsNull", (int)RsCodeType.InvalidServerResponse);

                var cellPhoneNumber = coreInputRequest.ResultData.CellPhoneNumber;

                if (string.IsNullOrWhiteSpace(cellPhoneNumber))
                    throw new MediatorException("CoreCellPhoneNumberIsNull", (int)RsCodeType.InvalidServerResponse);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var authOutputRequest = AuthenticationOutputRequest.Create(inputRequest, cellPhoneNumber);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.WalletAuthenticateTrust}", authOutputRequest.ToSafeJson());
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}