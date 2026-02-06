using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Models;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Models.SubModels;
using System.Dynamic;
using StackExchange.Redis;

//ESBEX-4078
namespace Mediator.Ex.Cms.Sahand.SendActivationCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>(SendActivationCodeConst.DecryptedRequest);
                logger.LogInformation($"*** DecryptedRequest Get ExtraValue : {body}");
                body = !string.IsNullOrEmpty(body)
                    ? body
                    : dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body?.JsonDeserialize<InputRequest>();
                logger.LogInformation($"*** InputRequest Is : {inputRequest.ToSafeJson()}");

                var deviceInfo = inputRequest.EncDeviceInfo?.JsonDeserialize<DeviceInfoInputRequest>();
                logger.LogInformation($"*** EncDeviceInfo Is : {deviceInfo.ToSafeJson()}");
                deviceInfo.Validate();

                var activationMethod = inputRequest.EncActivationMethod?.JsonDeserialize<ActivationMethodInputRequest>();
                logger.LogInformation($"*** EncActivationMethod Is : {activationMethod.ToSafeJson()}");

                var outputRequest = OutputRequest.Create(
                    inputRequest,
                    deviceInfo,
                    activationMethod,
                    SendActivationCodeConst.CmsServiceName,
                    dispatcherMessage.ApiOptions[SendActivationCodeConst.CmsUsername],
                    dispatcherMessage.ApiOptions[SendActivationCodeConst.CmsPassword]
                    );

                logger.LogInformation($"*** OutputRequest Is : {outputRequest.ToSafeJson()}");

                var bankName = CommonHelper.GetConfig(dispatcherMessage, "BankName");
                if (bankName.Equals("pasargad", StringComparison.OrdinalIgnoreCase))
                {
                    var redisKey = $"IdvPod:{inputRequest.TokenUniqueReference}";
                    var cacheResult = await cacheService.GetKey<string>(redisKey);

                    logger.LogInformation($"GetFromCache key: {redisKey}");
                    if (!string.IsNullOrWhiteSpace(cacheResult))
                    {
                        logger.LogInformation($"SendToPodCms TimeDiff:{DateTime.Now - Convert.ToDateTime(cacheResult)}");
                        dispatcherMessage.EndPointModel.EndPointUri = CommonHelper.GetConfig(dispatcherMessage, "PodCmsUrl");
                    }
                }
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.ContentType = SendActivationCodeConst.PlainText;
                dispatcherMessage.SetExtraValue(SendActivationCodeConst.InputRequest, inputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue(SendActivationCodeConst.DeviceInfo, inputRequest.EncDeviceInfo);
            }
            catch (MediatorException exception)
            {
                logger.MediatorInFlowCatch($"*** MediatorException In SendActivationCode : {exception.Message}");
                logger.LogWarning(exception.Message);
                dispatcherMessage.EndPointResponse = UnSuccessResult.CreateException(exception).ToSafeJson();
                dispatcherMessage.ContentType = SendActivationCodeConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"*** Exception In SendActivationCode : {ex.Message}");
                logger.MediatorInFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = UnSuccessResult.CreateException().ToSafeJson();
                dispatcherMessage.ContentType = SendActivationCodeConst.JsonContentType;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>();

                    if (response == null)
                        throw new BusinessExceptionHandler(SahandStatusType.InternalServerError, 0, ErrorCode.MISMATCH_DATA, "EndPointResponse Null");

                    var message = await requestManager.GetThirdPartyResultMessages(SendActivationCodeConst.SourceName, $"{response.RsCode}-{response.InputData}"?.Trim('-'));

                    dispatcherMessage.EndPointResponse = message.RsCode == (int)RsCodeType.Success
                        ? SuccessResult.Create(response, await requestManager.GetResultMessageByRsCode((int)RsCodeType.Success)).ToJson()
                        : GenerateUnSuccess(dispatcherMessage, message, response).ToJson();
                }
                else if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.RequestTimeout)
                    throw new BusinessExceptionHandler(SahandStatusType.Timeout, 804, ErrorCode.REQUEST_EXPIRED, $"ResponseStatus:{dispatcherMessage.StatusCode}");
                else
                    throw new BusinessExceptionHandler(SahandStatusType.InternalServerError, 0, ErrorCode.MISMATCH_DATA, $"ResponseStatus:{dispatcherMessage.StatusCode}");

            }
            catch (BusinessExceptionHandler ex)
            {
                logger.LogWarning(ex.Message);
                var message = (await requestManager.GetResultMessageByRsCode(ex.RsCode)).FaMessage;
                dispatcherMessage.EndPointResponse = UnSuccessResult.CreateFailed((int)ex.Status, message, new List<UnSuccessResultData>() { UnSuccessResultData.Set(ex.ErrorCode.ToString(), string.Empty, string.Empty) }).ToJson();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = (await requestManager.GetResultMessageByRsCode(0)).FaMessage;
                dispatcherMessage.EndPointResponse = UnSuccessResult.CreateFailed((int)SahandStatusType.InternalServerError, message, new List<UnSuccessResultData>() { UnSuccessResultData.Set(ErrorCode.MISMATCH_DATA.ToString(), string.Empty, string.Empty) }).ToJson();
            }

            dispatcherMessage.ContentType = SendActivationCodeConst.JsonContentType;
        }

        #region PrivateMethods

        private IResult GenerateUnSuccess(DispatcherMessage dispatcherMessage, Message message, Response response)
        {
            var code = ErrorCode.MISMATCH_DATA.ToString();
            var status = (int)SahandStatusType.BusinessException;
            var propertyName = string.Empty;
            object propertyValue = null;
            var errorList = new List<UnSuccessResultData>();

            if (message.RsCode != (int)RsCodeType.UnknownError)
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>(SendActivationCodeConst.InputRequest)?.JsonDeserialize<InputRequest>();
                var deviceInfo = dispatcherMessage.GetExtraValue<string>(SendActivationCodeConst.DeviceInfo)?.JsonDeserialize<DeviceInfoInputRequest>();
                var mappedProperty = PropertyMapHelper.Map(inputRequest, deviceInfo).FirstOrDefault(p => string.Equals(p.Key, response.InputData, StringComparison.OrdinalIgnoreCase)).Value;

                if (mappedProperty != null)
                {
                    propertyName = mappedProperty.Value.Key;
                    propertyValue = mappedProperty.Value.Value;
                }

                var msgPatrs = message.Title.Split(SendActivationCodeConst.SahandSplitter);
                code = msgPatrs.FirstOrDefault();
                status = msgPatrs.LastOrDefault().ToSafeInt();
            }

            message.FaMessage = !string.IsNullOrWhiteSpace(response.Message)
                ? response.Message
                : message.FaMessage;

            errorList.Add(UnSuccessResultData.Set(code, message.FaMessage, propertyName, propertyValue));
            return UnSuccessResult.CreateFailed(status, message.FaMessage, errorList);
        }

        #endregion
    }
}
