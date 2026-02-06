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
using Mediator.Ex.WalletPersonal.CreateForBankCustomer.Result.Models;
using Mediator.Ex.WalletPersonal.CreateForBankCustomer.Result.Shared;

namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var coreResponse = dispatcherMessage.GetExtraValue<string>("CustomerDetails");
                if (string.IsNullOrWhiteSpace(coreResponse))
                    throw new MediatorException("BodyResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var coreResult = coreResponse.JsonDeserialize<Reponse>();

                if (!coreResult.IsSuccess)
                    throw new MediatorException("NationalCodeIsInvalid", (int)RsCodeType.InvalidServerResponse);

                var cellPhoneNumber = coreResult?.ResultData?.CellPhoneNumber;

                if (string.IsNullOrWhiteSpace(cellPhoneNumber))
                    throw new MediatorException("CellPhoneNumberIsNull", (int)RsCodeType.InvalidServerResponse);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var authOutputRequest = AuthenticationOutputRequest.Create(inputRequest, cellPhoneNumber).ToSafeJson();
                var personalWalletOutputRequest = PersonalWalletOutputRequest.Create(inputRequest, cellPhoneNumber).ToSafeJson();

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = WalletConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{WalletConst.Request}-{WalletConst.WalletAuthenticateTrust}", authOutputRequest);
                dispatcherMessage.SetExtraValue($"{WalletConst.Request}-{WalletConst.PersonalWalletCreateForBankCustomer}", personalWalletOutputRequest);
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
