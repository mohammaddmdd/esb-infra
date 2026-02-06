using Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize.Helpers;
using Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize.Models;
using Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize.Shares;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;

namespace Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.SaftehTokenV3Hovita);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("SaftehHovitaTokenIsNull", (int)RsCodeTypes.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeaders(dispatcherMessage, token, inputRequest.ClientInfo, dispatcherMessage.ApiOptions[MediatorConst.TerminalIdValue]);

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
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SaftehGuaranteeFinalizeResponseIsEmpty", (int)RsCodeTypes.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SaftehGuaranteeFinalizeIsNull", (int)RsCodeTypes.InvalidServerResponse);
                Message message;

                if (response.ResCode.HasValue && response.ResCode == (int)RsCodeTypes.SuccessResult)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                else
                {
                    var mappedUnsuccessRscodes = CommonHelper.GetApiOptionOrStaticVal(dispatcherMessage, MediatorConst.MappedUnsuccessRscodes, "20119:4866")?.SplitString(",").ToList();
                    var foundedResCode = mappedUnsuccessRscodes.FirstOrDefault(x => x.Contains(response.ResCode.ToString()));
                    if (!string.IsNullOrWhiteSpace(foundedResCode))
                        message = await requestManager.GetResultMessageByRsCode(foundedResCode.SplitString(":")[1].ToSafeInt());
                    else
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResCode.GetValueOrDefault((int)RsCodeTypes.InvalidServerResponse).ToSafeString());
                }
                if (message.RsCode == (int)RsCodeTypes.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.ResMessage))
                    message.FaMessage = response.ResMessage;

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
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        #region PrivateMethods

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string token, string clientInfo, string terminalId)
        {
            var headersKeyValues = new Dictionary<string, string>
                {
                    { MediatorConst.TerminalId, terminalId},
                    { MediatorConst.ClientInfo, clientInfo },
                    { MediatorConst.Token, $"{token}" },
                };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}