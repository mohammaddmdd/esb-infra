using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Wallet.TransferPrepare.Models;
using Mediator.Ex.Wallet.TransferPrepare.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Wallet.TransferPrepare.Helpers.HeaderHelper;

namespace Mediator.Ex.Wallet.TransferPrepare
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var tokenWallet = dispatcherMessage.GetExtraValue<string>(MediatorConst.TokenWallet);
                if (string.IsNullOrWhiteSpace(tokenWallet))
                    throw new MediatorException("TokenWalletIsNull", (int)RsCodeType.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");

                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var walletHostKey = dispatcherMessage.ApiOptions[MediatorConst.WalletHostKey];
                inputRequest.Validate(walletHostKey);

                var outputRequest = OutputRequest.Create(inputRequest);

                var hostSignature = dispatcherMessage.ApiOptions[MediatorConst.WalletHostSignature];
                var acceptVersion = dispatcherMessage.ApiOptions[MediatorConst.WalletAcceptVersion];

                CalculateHeaders(dispatcherMessage, tokenWallet, inputRequest.HostKey, hostSignature, acceptVersion);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>()?.Message;
                if (response?.Result == null)
                    throw new MediatorException("WalletResultIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(
                    MediatorConst.SourceName,
                    response.Result.ErrorCode.ToString(),
                    (int)RsCodeType.InvalidServerResponse,
                    (int)RsCodeType.UnknownError
                    );

                if (dispatcherMessage.IsSuccessStatusCode && message.RsCode == (int)RsCodeType.SuccessResult && (response.Data?.ResultSet?.Output is null || string.IsNullOrWhiteSpace(response.Data.ResultSet.Output.RequestNo)))
                    throw new MediatorException("WalletOutputIsNull", (int)RsCodeType.InvalidServerResponse);

                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrEmpty(response.Result.ErrorDesc))
                    message.FaMessage = response.Result.ErrorDesc;

                var result = Result.Create(message, response);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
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
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
                { MediatorConst.AcceptVersion, acceptVersion },
                { MediatorConst.HostKey, hostKey },
                { MediatorConst.Authorization, tokenWallet },
                { MediatorConst.HostSignature, hostSignature },
            };
            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}
