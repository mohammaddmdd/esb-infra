using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Wallet.RegisterDeCharge.Models;
using Mediator.Ex.Wallet.RegisterDeCharge.Helpers;
using System.Linq;

namespace Mediator.Ex.Wallet.RegisterDeCharge
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var tokenWallet = dispatcherMessage.GetExtraValue<string>("TokenWallet");
                if (string.IsNullOrWhiteSpace(tokenWallet))
                    throw new MediatorException("TokenWalletIsNull", 0);

                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");

                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var walletHostKey = dispatcherMessage.ApiOptions["Ex-Wallet-HostKey"];
                inputRequest.Validate(walletHostKey);

                var outputRequest = OutputRequest.Set(inputRequest);

                var hostSignature = dispatcherMessage.ApiOptions["Ex-Wallet-HostSignature"];
                var acceptVersion = dispatcherMessage.ApiOptions["Ex-Wallet-AcceptVersion"];

                CalculateHeaders(dispatcherMessage, tokenWallet, inputRequest.HostKey, hostSignature, acceptVersion);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("WalletResponseIsEmpty", 4129);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response?.Message?.Result == null)
                    throw new MediatorException("WalletResultIsNull", 4129);

                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("Wallet", response.Message.Result.ErrorCode.ToString(), 4129, 0);

                if (message.RsCode == 4129 && !string.IsNullOrEmpty(response?.Message?.Result?.ErrorDesc))
                    message.FaMessage = response.Message.Result.ErrorDesc;

                if (dispatcherMessage.StaticValues.TryGetValue("Ex-Wallet-UseWalletErrorDesc", out var UseWalletErrorDesc) && UseWalletErrorDesc.ToSafeString().SplitString(",").Any(response.Message.Result.ErrorCode.ToSafeString().Contains))
                    message.FaMessage = response.Message.Result.ErrorDesc;

                var result = Result.Set(message);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PRIVATE METHODS       

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string tokenWallet, string hostKey, string hostSignature, string acceptVersion)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { "Content-Type", "Application/json" },
                { "Accept-Version", acceptVersion },
                { "HostKey", hostKey },
                { "Authorization", tokenWallet },
                { "HostSignature", hostSignature }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}