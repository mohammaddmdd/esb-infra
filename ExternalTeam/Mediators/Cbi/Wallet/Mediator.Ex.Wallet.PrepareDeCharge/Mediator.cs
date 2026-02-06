using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Wallet.PrepareDeCharge.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Wallet.PrepareDeCharge.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Wallet.PrepareDeCharge.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Wallet.PrepareDeCharge
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var tokenWallet = dispatcherMessage.GetExtraValue<string>(WalletConst.TokenWallet);
                if (string.IsNullOrWhiteSpace(tokenWallet))
                    throw new MediatorException("TokenWalletIsNull", (int)RsCodeType.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{WalletConst.Request}-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var walletHostKey = dispatcherMessage.ApiOptions[WalletConst.HostKeyOption];
                inputRequest.Validate(walletHostKey);

                var outputRequest = OutputRequest.Create(inputRequest);

                var hostSignature = dispatcherMessage.ApiOptions[WalletConst.HostSignatureOption];
                var acceptVersion = dispatcherMessage.ApiOptions[WalletConst.AcceptVersionOption];

                CalculateHeaders(dispatcherMessage, tokenWallet, inputRequest.HostKey, hostSignature, acceptVersion);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = WalletConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("WalletResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response?.Message?.Result == null)
                    throw new MediatorException("WalletResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(
                    WalletConst.SourceName,
                    response.Message.Result.ErrorCode.ToString(),
                    (int)RsCodeType.InvalidServerResponse,
                    (int)RsCodeType.UnknownError
                    );

                if (dispatcherMessage.IsSuccessStatusCode && message.RsCode == (int)RsCodeType.SuccessResult && (response.Message.Data?.ResultSet?.Output is null || string.IsNullOrWhiteSpace(response.Message.Data.ResultSet.Output.RequestNo)))
                    throw new MediatorException("WalletOutputIsNull", (int)RsCodeType.InvalidServerResponse);

                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrEmpty(response.Message.Result.ErrorDesc))
                    message.FaMessage = response.Message.Result.ErrorDesc;

                var result = Result.Create(message, response);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = WalletConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{WalletConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS       

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string tokenWallet, string hostKey, string hostSignature, string acceptVersion)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { WalletConst.ContentType, WalletConst.JsonContentType },
                { WalletConst.AcceptVersion, acceptVersion },
                { WalletConst.HostKey, hostKey },
                { WalletConst.Authorization, tokenWallet },
                { WalletConst.HostSignature, hostSignature },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}
