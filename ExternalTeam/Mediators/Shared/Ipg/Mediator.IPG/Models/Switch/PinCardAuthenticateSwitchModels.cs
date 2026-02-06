using System;
using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using IPG.Gateway.SwitchMessages;
using Fanap.IPG.Common.Exceptions;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using Mediator.IPG.Gateway.SwitchMessages;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2672
namespace Mediator.IPG.Models.Switch
{
    public class PinCardAuthenticateSwitch : SwitchActionStrategy
    {
        public PinCardAuthenticateSwitch(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService) { }

        public override async Task<string> CreateRequest(string strInputRequest)
        {
            try
            {
                var inputRequest = strInputRequest.JsonDeserialize<InputRequestPinCardAuthenticate>();
                await inputRequest.Validate(utilityManagments);

                var switchKey = dispatcherMessage.ApiOptions[SettingConst.PinBlockKey];

                inputRequest.Pin1 = CommonHelpers.PinBlockDecrypting(inputRequest.Pin1, inputRequest.CardNumber, switchKey, logger);
                inputRequest.Track2 = CommonHelpers.DecryptData(inputRequest.Track2, switchKey, logger);

                var outputRequest = PinCardAuthenticateMessage.Create(dispatcherMessage, logger, inputRequest);

                if (!string.IsNullOrWhiteSpace(inputRequest.MerchantCode) && !string.IsNullOrWhiteSpace(inputRequest.TerminalCode) &&
                    inputRequest.MerchantCode != "0" && inputRequest.TerminalCode != "0"
                   )
                {
                    outputRequest.MerchantCode = inputRequest.MerchantCode;
                    outputRequest.TerminalCode = inputRequest.TerminalCode;
                }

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

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.Unknown);

                var message = await requestManager.GetResultMessageByRsCode((int)response.MainResult);
                var result = ResultPinCardAuthenticate.Create(message, response);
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
