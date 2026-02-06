using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Samat.GetTraceCD.Result.Shares;
using Mediator.Ex.Samat.GetTraceCD.Result.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Samat.GetTraceCD.Result.Models.SubModels;
using ESBResult = Mediator.Ex.Samat.GetTraceCD.Result.Models.Result;

namespace Mediator.Ex.Samat.GetTraceCD.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isPure = false;
                Message message;
                var getTraceCdResult = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.GetTraceCdMediatorName}");

                if (dispatcherMessage.RequestHeaders.Any(a => a.Key == MediatorConst.IsPure))
                    isPure = dispatcherMessage.RequestHeaders[MediatorConst.IsPure].First().ToSafeBool();

                if (isPure)
                {
                    var inputRequest = getTraceCdResult.JsonDeserialize<PureInputRequest>();
                    var result = inputRequest.ToSafeJson();
                    dispatcherMessage.EndPointResponse = result;
                }
                else
                {
                    var inputRequest = (getTraceCdResult?.JsonDeserialize<InputRequest>()) ?? throw new MediatorException("GetTraceCdResultIsNull", (int)RsCodeType.InvalidInvalidServerResponse);

                    var providerError = false;
                    var providerErrorKey = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(MediatorConst.ProviderError, StringComparison.OrdinalIgnoreCase));
                    if (!string.IsNullOrWhiteSpace(providerErrorKey))
                        providerError = dispatcherMessage.RequestHeaders[providerErrorKey].First().ToSafeBool();

                    var errors = await GenerateErrors(requestManager, inputRequest.EndPointResponse);

                    var rsCode = 0;
                    if (inputRequest.IsSuccess)
                        rsCode = (int)RsCodeType.SuccessResult;
                    else
                    {
                        var samatErrorCode = GetSamatErrorCode(requestManager, inputRequest.EndPointResponse);
                        if (!string.IsNullOrEmpty(samatErrorCode))
                            rsCode = (await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("ExSamat", samatErrorCode)).RsCode;
                        else
                            rsCode = (int)RsCodeType.InvalidInvalidServerResponse;
                    }

                    message = await requestManager.GetResultMessageByRsCode(rsCode);
                    var result = ESBResult.Create(message, inputRequest.ResultData, errors, providerError ? inputRequest.EndPointResponse : null);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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

        private async Task<List<ErrorItem>> GenerateErrors(IRequestManager requestManager, ThirdPartyResult thirdPartyResult)
        {
            if (thirdPartyResult is null || (thirdPartyResult.HasError.HasValue && !thirdPartyResult.HasError.Value) || thirdPartyResult.Errors is null || thirdPartyResult.Errors.Error is null || !thirdPartyResult.Errors.Error.Any())
                return null;

            var errors = new List<ErrorItem>();
            foreach (var errorItem in thirdPartyResult.Errors.Error)
            {
                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, errorItem.ErrorCd, (int)RsCodeType.InvalidInvalidServerResponse, (int)RsCodeType.UnknownError);
                errors.Add(new ErrorItem()
                {
                    Code = message.RsCode,
                    Desc = $"{message.FaMessage} - Cd: {errorItem.ErrorCd} - Dsc: {errorItem.ErrorDsc}"
                });
            }
            return errors;
        }

        private string GetSamatErrorCode(IRequestManager requestManager, ThirdPartyResult thirdPartyResult)
        {
            if (thirdPartyResult is null || (thirdPartyResult.HasError.HasValue && !thirdPartyResult.HasError.Value) || thirdPartyResult.Errors is null || thirdPartyResult.Errors.Error is null || !thirdPartyResult.Errors.Error.Any())
                return null;

            var errors = new List<ErrorItem>();
            return thirdPartyResult.Errors.Error.FirstOrDefault()?.ErrorCd;
        }
    }
}
