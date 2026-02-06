using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Models;
using Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Shares;
using Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Helpers;
using HeaderHelper = Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Helpers.HeaderHelper;

namespace Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq;

public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
            var callbackUrl = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-ChequeIssue-CallBackUrl");
            var outputRequest = OutputRequest.Create(inputRequest, callbackUrl);

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            var requestHeaders = new Dictionary<string, string>
                {
                    { "accessToken", inputRequest.AccessToken}
                };
            HeaderHelper.AddHeaders(dispatcherMessage, requestHeaders);
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }
        catch (MediatorException ex)
        {
            logger.MediatorInFlowCatch($"MediatorException:{ex.Message}", ex);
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
                throw new MediatorException("DigitalSignatureReqResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
            if (response is null)
                throw new MediatorException("DigitalSignatureReqResponseIsNull", (int)RsCodeType.InvalidServerResponse);

            int rscode;

            if (response.IsSuccess && response.RsCode == (int)RsCodeType.SuccessResult)
                rscode = (int)RsCodeType.OperationInProgress;
            else
            {
                var digitalSignatureMapping = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-Chakad-DigitalSignatureReq-Mapping").SplitString(",").ToList();
                var mappedRscode = digitalSignatureMapping.FirstOrDefault(x => x.SplitString(":")[0].Equals(response.RsCode.ToString()))?.SplitString(":")[1];
                rscode = !string.IsNullOrWhiteSpace(mappedRscode) ? mappedRscode.ToSafeInt() : (int)RsCodeType.InvalidServerResponse;
            }

            var result = Result.Create(await requestManager.GetResultMessageByRsCode(rscode), response);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.ContentType = "application/json";
        }
        catch (MediatorException ex)
        {
            logger.MediatorInFlowCatch(ex.Message, ex);
            //result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError));
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch(ex.Message, ex);
            //result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError));
            throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
        }
    }

    #region PRIVATE METHODS

    //private static void GenerateQueueRequest(DispatcherMessage dispatcherMessage, Result result)
    //{
    //    dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
    //            requestId: dispatcherMessage.RequestId,
    //            connectionName: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-DigitalSignatureReqApp-ConnectionName"),
    //            connectionUriString: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-DigitalSignatureReqApp-ConnectionUri"),
    //            content: result.ToSafeJson(),
    //            writeQueue: null,//CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-DigitalSignatureReqApp-WriteQueue"),
    //            readQueue: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-DigitalSignatureReqApp-ReadQueue"),
    //            isAsync: true,
    //            requestTimeout: dispatcherMessage.GetRequestTimeout(),
    //            consumerListenerIsActive: true,
    //            readWriteMode: QueueRequestReadWrite.TextMessage,
    //            acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
    //            username: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-DigitalSignatureReqApp-QueueUsername"),
    //            password: CommonHelper.GetValStaticOrApiOption(dispatcherMessage, "Ex-DigitalSignatureReqApp-QueuePassword")
    //            );
    //}

    #endregion PRIVATE METHODS
}