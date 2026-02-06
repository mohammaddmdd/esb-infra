using Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Helpers;
using Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models;
using Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models.ResponseModels;
using Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Switch.Bcp.BillCompanyInquiry;

/// <summary>
/// ESBDGT-815
/// سرویس استعلام لحظه ای (تایید آنی) از قبض و شارژ
/// </summary>
public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            var requestHeaders = new Dictionary<string, string>
            {
                { ConstVariables.Authorization,  $"Bearer {dispatcherMessage.ApiOptions[Settings.SwitchToken]}" },
            };
            HeaderHelpers.AddOrUpdateRange(requestHeaders, dispatcherMessage);

            DateTime dateTime = DateTime.Now;
            string datePart = dateTime.ToString("yyyyMMddHHmmss");

            string guid = dispatcherMessage.ApiOptions[Settings.Guid] + datePart + Guid.NewGuid().ToString("N");
            string sender = dispatcherMessage.ApiOptions[Settings.Sender];

            dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(inputRequest, guid, sender, logger).ToSafeJson().ConvertToBytes();
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                throw new MediatorException("BillCompanyInquiryResponseIsNull", (int)RsCodeTypes.UnknownError);

            Message message = null;
            List<ResponseBill> responseBill = null;

            if (response.RsCode.GetValueOrDefault((int)ProviderRsCodeType.FailedResult) == (int)ProviderRsCodeType.SuccessResult)
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);

                try
                {
                    responseBill = JsonConvert.DeserializeObject<List<ResponseBill>>(response.Bills);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"{"ResponseBillsIsNotDeserializable"}{ex.Message}");
                }
            }
            else
            {
                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.SwitchSource, response.RsCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCode].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                if (duplicateCodes.Contains(response.RsCode.ToSafeString()))
                    message.FaMessage = response.Error.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Error))
                    message.FaMessage = response.Error;
            }

            dispatcherMessage.EndPointResponse = Result.Create(message, response, responseBill, logger).ToSafeJson();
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