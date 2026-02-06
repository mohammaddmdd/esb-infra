using Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Models;
using Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Helpers;
using System.Collections.Generic;
using System.Text.Json;
using Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Models.ExtraInfoModels;
using System.Web;
using System.Text;

namespace Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque;

/// <summary>
/// ESBDGT-735 ESBDGT-849 ,ESBDGT-914
/// ایجاد زیرساخت برای نقدشوندگی (وصول) چک‌های دیجیتال
/// </summary>
public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();


            var HasExtraInfoHeader = dispatcherMessage.RequestHeaders.TryGetValue(ConstVariables.RequestExtraInfoHeader, out var ExtraInfoHeader);
            var clientId = dispatcherMessage.ApiOptions[Settings.ClientId];
            var clientName = dispatcherMessage.ApiOptions[Settings.ClientName];

            Dictionary<string, string> extraInfosValues = new Dictionary<string, string>();
            if (HasExtraInfoHeader)
            {
                extraInfosValues = JsonSerializer.Deserialize<Dictionary<string, string>>(ExtraInfoHeader?.FirstOrDefault());
                extraInfosValues.AddOnNotNullWithStringComparison(ConstVariables.ClientId, clientId , StringComparison.OrdinalIgnoreCase);
                extraInfosValues.AddOnNotNullWithStringComparison(ConstVariables.ClientName, clientName, StringComparison.OrdinalIgnoreCase);
                var extraInfoJson = CreateExtraInfoHeader(extraInfosValues);
                logger.LogInformation($"**EXTRA INFO HEADER: {extraInfoJson}");
                var requestHeaders = new Dictionary<string, string>
                     {
                          { ConstVariables.ExtraInfoHeader,HttpUtility.UrlEncode( extraInfoJson,Encoding.UTF8)}

                     };
                HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);

            }

            dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest,
                 dispatcherMessage.ApiOptions[Settings.Username],
                 dispatcherMessage.ApiOptions[Settings.Password],
                 dispatcherMessage.ApiOptions[Settings.IP],
                 dispatcherMessage.ApiOptions[Settings.CurrentBranch],
                 logger);

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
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
            dynamic deserializeResponse = null;
            CoreMessage coreMessage = null;
            Response response = null;

            await Policy<dynamic>
            .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())
            .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>());

            if (deserializeResponse is Response)
            {
                response = deserializeResponse;
                coreMessage = CoreMessage.Create(response.RsCode, response.ErrorMessage);
            }
            else
            {
                var generalVO = deserializeResponse as GeneralVO;
                coreMessage = CoreMessage.Create(generalVO.rsCode, generalVO.errorMessage);

            }

            var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSourceName, coreMessage.RsCode.ToSafeString());
            if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                message.FaMessage = string.IsNullOrEmpty(coreMessage?.ErrorMessage) ? message.FaMessage : coreMessage.ErrorMessage;


            dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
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

    private string CreateExtraInfoHeader(Dictionary<string, string> extraInfosValue)
    {

        var extraInfoList = new List<ExtraInfo>();

        extraInfoList = extraInfosValue.Select(kv => new ExtraInfo
        {
            ExtraInfoKey = kv.Key.ToSafeString(),
            ExtraInfoValue = kv.Value.ToSafeString()

        }).ToList();

        return extraInfoList.ToSafeJson();
    }

}