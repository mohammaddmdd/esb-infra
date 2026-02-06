using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Shares;
using Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models;
using Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Helpers;
using Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models.SubModels;

// ESBEX-3005
namespace Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry;

public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            var outputRequest = OutputRequest.Create(inputRequest);
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();

            var tokenInfo = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TokenInfoValue);
            var packageId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageId);
            var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);

            CalculateHeaders(dispatcherMessage, tokenInfo, packageId, apiKey);

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                throw new MediatorException("SitaadResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadResponseIsNull", (int)RsCodeType.InvalidServerResponse);

            if (response.Status?.StatusCode is null)
                throw new MediatorException("SitaadResponseStatusIsNull", (int)RsCodeType.InvalidServerResponse);

            Message message;
            ApiGatewayDataResponse apiGatewayDataResponse = null;

            if (response.Status.StatusCode != (long)SitaadTaxStatusCode.OK && response.Status.StatusCode != (long)SitaadTaxStatusCode.Accepted)
                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Status.StatusCode.ToSafeString());
            else
            {
                if (response.Result is null)
                    throw new MediatorException("SitaadResponseResultIsNull", (int)RsCodeType.InvalidServerResponse);

                var statusCode = (response.Result.Status?.StatusCode) ?? throw new MediatorException("SitaadResponseResultStatusCodeIsNull", (int)RsCodeType.InvalidServerResponse);
                if (statusCode == (long)SitaadTaxStatusCode.OK || statusCode == (long)SitaadTaxStatusCode.Accepted)
                {
                    if (response.Result.Data?.ApiGatewayData is null)
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NotFoundInformation);
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        apiGatewayDataResponse = response.Result.Data.ApiGatewayData;
                    }
                }
                else
                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, statusCode.ToSafeString());
            }

            var result = Result.Create(message, apiGatewayDataResponse);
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


    #region Private Methods

    private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string tokenInfo, string packageId, string apikey)
    {
        var headersKeyValues = new Dictionary<string, string>
        {
            { MediatorConst.ApiKey,apikey},
            { MediatorConst.TokenInfo,tokenInfo},
            { MediatorConst.ContentType,MediatorConst.JsonContentType},
            { MediatorConst.PackageIdHeader,packageId}
        };

        HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
    }

    #endregion
}
