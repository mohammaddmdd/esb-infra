using Mediator.Dgt.PodDgt.GetBlockInfo.Models;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.InputRequests;
using Mediator.Dgt.PodDgt.GetBlockInfo.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Dgt.PodDgt.GetBlockInfo.Helpers.HeaderHelper;

namespace Mediator.Dgt.PodDgt.GetBlockInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestFromSteps = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                var inputRequest = string.IsNullOrWhiteSpace(inputRequestFromSteps) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    inputRequestFromSteps.JsonDeserialize<InputRequest>();

                inputRequest.SetOutPutFromDate(logger);
                inputRequest.SetOutPutToDate(logger);
                inputRequest.SetOutputIban(logger);
                inputRequest.Wallet = dispatcherMessage.ApiOptions[ConstVariables.PodlandWalletValue];

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.KeyToken, dispatcherMessage.ApiOptions[ConstVariables.ValueToken] },
                    { ConstVariables.KeyTokenIssuer, dispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] }
                };

                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest);
                dispatcherMessage.ContentType = ConstVariables.ContetTypePlainText;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException(ConstVariables.MediatorExceptionMessage, (int)RsCodeTypes.UnknownError);

                Message message;
                if (!response.HasError.GetValueOrDefault(true))
                {

                    if (!response.Result.Any())
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFound);
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSiaghSource, response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.KeyGetBlockInfoDuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, logger, (message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFound)).ToSafeJson();
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = ConstVariables.ContetTypeApplicationJson;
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
    }
}
