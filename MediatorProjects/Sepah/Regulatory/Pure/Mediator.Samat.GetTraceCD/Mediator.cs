using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Samat.GetTraceCD.Models;
using Mediator.Samat.GetTraceCD.Shared;
using Mediator.Samat.GetTraceCD.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Samat.GetTraceCD.Helpers.HeaderHelper;

namespace Mediator.Samat.GetTraceCD;

public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            var apiVersion = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt();
            var outputRequest = string.Empty;

            outputRequest = apiVersion == (int)SamatVersion.V3 ? OutputRequest.CreateV3(inputRequest) : OutputRequest.CreateV2(inputRequest);

            CalculateHeaderOutputRequest(dispatcherMessage);

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
            dispatcherMessage.ContentType = MediatorConst.XmlContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                throw new MediatorException("SamatResponseIsEmpty", (int)RsCodeType.UnknownError);

            var apiVersion = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt();

            var isPure = false;

            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == MediatorConst.IsPure))
                isPure = dispatcherMessage.RequestHeaders[MediatorConst.IsPure].First().ToSafeBool();

            var result = apiVersion == (int)SamatVersion.V3
                ? await GenerateResultV3(dispatcherMessage.EndPointResponse, requestManager, isPure)
                : await GenerateResultV2(dispatcherMessage.EndPointResponse, requestManager, isPure);

            if (string.IsNullOrWhiteSpace(result))
                throw new MediatorException("Result Is Null", (int)RsCodeType.UnknownError);

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", result);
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

    #region PrivateMethods

    private static void CalculateHeaderOutputRequest(DispatcherMessage dispatcherMessage)
    {
        var headers = new Dictionary<string, string>
        {
            { MediatorConst.SoapAction , dispatcherMessage.StaticValues[MediatorConst.SoapActionValue]  }
        };
        var samatUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SamatUsername);
        var samatPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SamatPassword);

        if (string.IsNullOrWhiteSpace(samatUsername))
            samatUsername = SystemSettings.RequestManagerOptions.MediatorOptions[MediatorConst.SamatUsername];
        if (string.IsNullOrWhiteSpace(samatPassword))
            samatPassword = SystemSettings.RequestManagerOptions.MediatorOptions[MediatorConst.SamatPassword];

        var authBasic = $"{MediatorConst.Basic} {Convert.ToBase64String($"{samatUsername}:{samatPassword}".ConvertToBytes())}";
        headers.Add(MediatorConst.Authorization, authBasic);
        HeaderHelper.AddHeaders(dispatcherMessage, headers);
    }

    private static async Task<string> GenerateResultV3(string endPointResponse, IRequestManager requestManager, bool isPure)
    {
        var response = ((await endPointResponse.XmlDeserialize<ResponseV3>())?.Body?.GetTashilatTraceCDResponse?.GetTashilatTraceCDResult) ?? throw new MediatorException("SamatResponseV3IsNull.", (int)RsCodeType.UnknownError);
        
        if (isPure)
            return response.ToSafeJson();
        else
        {
            Message message = !response.HasError.GetValueOrDefault(true) ?
                           await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult) :
                           await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, response.Errors?.Error[0]?.ErrorCd);

            var result = ResultV3.Create(response, message);
            return result.ToSafeJson();
        }
    }

    private static async Task<string> GenerateResultV2(string endPointResponse, IRequestManager requestManager, bool isPure)
    {
        var response = ((await endPointResponse.XmlDeserialize<ResponseV2>())?.Body?.GetTraceCDResponse?.GetTraceCDResult) ?? throw new MediatorException("SamatResponseV2IsNull", (int)RsCodeType.UnknownError);
        
        if (isPure)
            return response.ToSafeJson();
        else
        {
            Message message = !response.HasError.GetValueOrDefault(true) ?
                           await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult) :
                           await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, response.Errors?.Error[0]?.ErrorCd);
            var result = ResultV2.Create(response, message);
            return result.ToSafeJson();
        }
    }

    #endregion
}
