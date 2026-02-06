using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Mediator.Ex.Sftp.FileUpload.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Sftp.FileUpload.Shared;
using System.Collections.Generic;
using Mediator.Ex.Sftp.FileUpload.Helpers;
using System.Linq;

namespace Mediator.Ex.Sftp.FileUpload
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var reqBody = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                InputRequest requestInput = !string.IsNullOrEmpty(reqBody) ? reqBody.JsonDeserialize<InputRequest>() : InputRequest.SetAndValidate(dispatcherMessage.MultipartContents, dispatcherMessage.ApiOptions["TotalSizeAttachmentsMb"].ToSafeInt());

                if (requestInput == null)
                    throw new MediatorException("CheckInput", (int)RsCodeType.UnknownError);

                dispatcherMessage.SetExtraValue("UploadPath", requestInput.Path);
                dispatcherMessage.SetExtraValue("UploadFileNames", CommonHelper.GenerateFileNames(requestInput.FileName, requestInput.Attachments));

                dispatcherMessage.RequestMode = ProxyReqKind.SftpRequest;
                dispatcherMessage.SftpRequest = SftpRequestModel.Create(
                    requestInput.Host,
                    requestInput.UserName,
                    requestInput.Password,
                    requestInput.Port,
                    requestInput.ConnectionName.TrimEnd('/'),
                    requestInput.Path,
                    requestInput.FileName,
                    requestInput.Content,
                    requestInput.KeepAlive,
                    requestInput.ConnectionLimit,
                    requestInput.ReadWriteTimeout,
                    requestInput.Attachments
                    );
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
                var message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.IsSuccessStatusCode ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError);
                var uploadFileNames = dispatcherMessage.GetExtraValue<string>("UploadFileNames").Split(',').ToList();

                dispatcherMessage.EndPointResponse = message.RsCode == (int)RsCodeType.SuccessResult
                    ? SuccessfulResult.Set(message, dispatcherMessage.GetExtraValue<string>("UploadPath"), uploadFileNames).ToJson()
                    : Result.Set(message).ToJson();

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
