
using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Wallet.AccountBalance.Models;
using Mediator.Ex.Wallet.AccountBalance.Shares;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Wallet.AccountBalance.Helpers.HeaderHelper;

namespace Mediator.Ex.Wallet.AccountBalance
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

                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var walletHostKeys = dispatcherMessage.ApiOptions[MediatorConst.WalletHostKey].SplitString(",").ToList();
                inputRequest.Validate(walletHostKeys);

                var outputRequest = OutputRequest.Create(inputRequest);

                var hostSignature = dispatcherMessage.ApiOptions[MediatorConst.WalletHostSignature];
                var acceptVersion = dispatcherMessage.ApiOptions[MediatorConst.WalletAcceptVersion];

                GenerateHeaders(dispatcherMessage, tokenWallet, inputRequest.HostKey, hostSignature, acceptVersion);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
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

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>()?.Message;
                if (response is null)
                    throw new MediatorException("WalletResponseIsNull", (int)RsCodeType.InvalidServerResponse);


                var message = dispatcherMessage.StatusCode == HttpStatusCode.OK && response.Result != null && response.Result.ErrorCode.ToSafeInt() == (int)WalletRsCodeType.SuccessResult
                 ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                 : await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result?.ErrorCode.ToString(), (int)RsCodeType.InvalidServerResponse, (int)RsCodeType.UnknownError);

                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response?.Result?.ErrorDesc))
                    message.FaMessage = response?.Result?.ErrorDesc;

                var result = Result.Create(message, response);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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

        private void GenerateHeaders(DispatcherMessage dispatcherMessage, string tokenWallet, string hostKey, string hostSignature, string acceptVersion)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.ContentType,MediatorConst.JsonContentType },
                { MediatorConst.AcceptVersion , acceptVersion },
                { MediatorConst.HostKey, hostKey },
                { MediatorConst.Authorization, tokenWallet },
                { MediatorConst.HostSignature, hostSignature },
            };
            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }
        #endregion
    }
}
