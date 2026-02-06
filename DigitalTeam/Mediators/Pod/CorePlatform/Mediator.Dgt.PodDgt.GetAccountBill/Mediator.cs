using Mediator.Dgt.PodDgt.GetAccountBill.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Dgt.PodDgt.GetAccountBill.Helpers;
using Mediator.Dgt.PodDgt.GetAccountBill.Models;

namespace Mediator.Dgt.PodDgt.GetAccountBill;

/// <summary>
/// ESBDGT-800
///یکپارچه‌سازی سرویس‌های صورتحساب و موجودی برای حساب سنتی و دیجیتال
///Successful Conditions : response.HasError = false
/// </summary>
public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            if (inputRequest.Size.IsExceded(dispatcherMessage.ApiOptions[Settings.MaxSize].ToSafeInt()))
                throw new MediatorException(ConstVariables.InvalidSizeError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.InvalidValue, ConstVariables.PropertySize, ConstVariables.PropertySize, null));


            var headers = new Dictionary<string, string>
            {
                { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.Token] },
                { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
            };
            HeaderHelpers.AddHeaders(dispatcherMessage, headers);


            dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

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
                throw new MediatorException("GetAccountBillResponseIsNull", (int)RsCodeTypes.UnknownError);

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