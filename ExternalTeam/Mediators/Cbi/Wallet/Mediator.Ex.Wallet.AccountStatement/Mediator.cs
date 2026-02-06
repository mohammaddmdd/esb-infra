using System;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Wallet.AccountStatement.Shared;
using Mediator.Ex.Wallet.AccountStatement.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Wallet.AccountStatement.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Wallet.AccountStatement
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

                var walletHostKey = dispatcherMessage.ApiOptions[WalletConst.WalletHostKey];
                inputRequest.Validate(walletHostKey);

                var hostSignature = dispatcherMessage.ApiOptions[WalletConst.WalletHostSignature];
                var acceptVersion = dispatcherMessage.ApiOptions[WalletConst.WalletAcceptVersion];
                
                CalculateHeaders(dispatcherMessage, tokenWallet, inputRequest.HostKey, hostSignature, acceptVersion);

                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;                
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
                    throw new MediatorException("WalletResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response?.Message?.Result == null)
                    throw new MediatorException("WalletResultIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = dispatcherMessage.StatusCode == HttpStatusCode.OK && response.Message.Result != null && response.Message?.Result?.ErrorCode.ToSafeInt() == (int)WalletRsCodeType.SuccessResult
                 ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                 : await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(WalletConst.SourceName, response.Message?.Result?.ErrorCode.ToSafeString(), (int)RsCodeType.InvalidServerResponse, (int)RsCodeType.UnknownError);

                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrEmpty(response?.Message?.Result?.ErrorDesc))
                    message.FaMessage = response.Message.Result.ErrorDesc;

                var result = Result.Create(message, response);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = WalletConst.JsonContentType;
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
