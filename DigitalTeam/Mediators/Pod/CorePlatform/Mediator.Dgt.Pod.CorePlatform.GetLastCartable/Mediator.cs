using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Helpers;
using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models;
using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable;

/// <summary>
/// ESBDGT-857
/// دریافت اطلاعات آخرین تغییرات حساب کارتابل
/// Successful Conditions : HasError = false
/// </summary>
public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {

            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            if (string.IsNullOrWhiteSpace(inputRequest.UserId) && string.IsNullOrWhiteSpace(inputRequest.DepositNumber))
            {
                var errorList = new List<ErrorItem>() {
                    new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.UserId), ParamPath = nameof(inputRequest.UserId), Values = null },
                    new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.DepositNumber), ParamPath = nameof(inputRequest.DepositNumber), Values = null }
                };

                throw new MediatorException("AllInputRequestPropertiesAreNullOrWhiteSpace", (int)RsCodeTypes.OnePrarameterIsMandatory, errorList);

            }

            var requestHeaders = new Dictionary<string, string>
            {
                { ConstVariables.Token , dispatcherMessage.ApiOptions[Settings.PodToken] },
                { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
            };

            string wallet = dispatcherMessage.ApiOptions[Settings.Wallet];

            HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

            dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, wallet);
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            dispatcherMessage.HttpMethod = HttpMethodType.Get;

        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
            if (response == null)
                throw new MediatorException("GetLastCartableResponseIsNull", (int)RsCodeTypes.UnknownError);


            var message = !response.HasError.GetValueOrDefault(true)
                          ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                          : await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());



            var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                message.FaMessage = response.Message.ToSafeString();

            if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                message.FaMessage = response.Message;



            dispatcherMessage.EndPointResponse = Result.Create(message, response, logger).ToSafeJson();
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;


        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }

}
