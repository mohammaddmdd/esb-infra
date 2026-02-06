using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Ftp.UploadFile.Models;
using Mediator.Ex.Ftp.UploadFile.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Ex.Ftp.UploadFile
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var reqBody = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");

                IRequest requestInput = !string.IsNullOrEmpty(reqBody) ? (IRequest)reqBody.JsonDeserialize<InternalRequest>() : (IRequest)dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (requestInput == null)
                    throw new MediatorException("CheckInput", 0);

                dispatcherMessage.SetExtraValue("uploadPath", requestInput.Path);
                dispatcherMessage.SetExtraValue("uploadFileName", requestInput.FileName);

                dispatcherMessage.RequestMode = ProxyReqKind.FtpRequest;

                dispatcherMessage.FtpRequest = FtpRequestModel.Create(
                    requestInput.Content,
                    requestInput.ConnectionName.TrimEnd('/'),
                    $"{requestInput.Path}/{requestInput.FileName}",
                    requestInput.ReadWriteTimeout,
                    requestInput.Host,
                    requestInput.UserName,
                    requestInput.Password,
                    requestInput.KeepAlive,
                    requestInput.ConnectionLimit
                    );
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.IsSuccessStatusCode ? 1 : 0);
                dispatcherMessage.EndPointResponse = message.RsCode == 1
                    ? SuccessResult.Create(message, dispatcherMessage.GetExtraValue<string>("uploadPath"), dispatcherMessage.GetExtraValue<string>("uploadFileName")).ToJson()
                    : Result.Create(message).ToJson();

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
