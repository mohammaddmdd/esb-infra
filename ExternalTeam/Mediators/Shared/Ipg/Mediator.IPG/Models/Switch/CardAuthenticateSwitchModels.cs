using Mediator.IPG.Shareds;
using IPG.Gateway.SwitchMessages;
using Fanap.IPG.Common.Exceptions;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-4124
namespace Mediator.IPG.Models.Switch
{
    public class CardAuthenticateSwitch : SwitchActionStrategy
    {
        public CardAuthenticateSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService) { }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            try
            {
                var inputRequest = strInputRequest.JsonDeserialize<InputRequestCardAuthenticate>();
                await inputRequest.Validate(utilityManagments);
                
                var outputRequest = CardAuthenticateMessage.Create(dispatcherMessage, logger, inputRequest);

                if (!string.IsNullOrWhiteSpace(inputRequest.MerchantCode) && !string.IsNullOrWhiteSpace(inputRequest.TerminalCode) &&
                    inputRequest.MerchantCode != "0" && inputRequest.TerminalCode != "0"
                   )
                {
                    outputRequest.MerchantCode = inputRequest.MerchantCode;
                    outputRequest.TerminalCode = inputRequest.TerminalCode;
                }
                else
                {
                    outputRequest.MerchantCode = dispatcherMessage.ApiOptions[SettingConst.MyMerchantID];
                    outputRequest.TerminalCode = dispatcherMessage.ApiOptions[SettingConst.MyTerminalID];
                }

                dispatcherMessage.SetExtraValue("outputRequest", outputRequest);
                var outputRequestStr = outputRequest.ToXML(true);
                return outputRequestStr;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (LocalException ex)
            {
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
        }

        public override async Task<string> CreateResponse(string strResponse)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.NoResponse);
                var response = CardAuthenticateRM.FromXML(strResponse);

                var outputRequest = dispatcherMessage.GetExtraValue<CardAuthenticateMessage>("outputRequest");

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.Unknown);

                var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);
                var result = ResultCardAuthenticate.Create(message, outputRequest, response);
                return result.ToSafeJson();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (LocalException ex)
            {
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
        }
    }
}
