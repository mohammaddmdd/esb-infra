using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.Core.Business.Interfaces.FtpRequest;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Ftp
{
    public class FtpRequestHandler : IFtpRequestHandler
    {
        private readonly ILogger<FtpRequestHandler> _logger;
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly FtpConnectionOptions _ftpConnectionOptions;
        private readonly IFtpWebRequestFactory _ftpWebRequestFactory;

        public FtpRequestHandler(ILogger<FtpRequestHandler> logger, IActiveMqHandler activeMqHandler, FtpConnectionOptions ftpConnectionOptions, IFtpWebRequestFactory ftpWebRequestFactory)
        {
            _logger = logger;
            _activeMqHandler = activeMqHandler;
            _ftpConnectionOptions = ftpConnectionOptions;
            _ftpWebRequestFactory = ftpWebRequestFactory;
        }

        public async Task<ResponseMessage> ProcessFtpRequest(ExternalRequestModel model)
        {
            _logger.LogDebug($@"Start Proc FtpReq.");
            Stopwatch proxyWatcher = new Stopwatch();
            proxyWatcher.Start();

            ResponseMessage responseMessage = null;

            try
            {
                if (!model.IsDirectCall)
                {
                    IQueueResponseModel response = await FtpRequest(model);
                    if (model.FtpRequest.ExtraInfo != null)
                        _logger.LogInformation($@"FtpRequest IpAddress: {CurrentIp.Ip} , ProcessTime: {proxyWatcher.ElapsedMilliseconds}, MediatorName: {model?.FtpRequest?.ExtraInfo?.MediatorName} , ModuleId : {model?.FtpRequest?.ExtraInfo?.ModuleId}, ModuleName : {model?.FtpRequest?.ExtraInfo?.ModuleName}, ModuleApiId : {model?.FtpRequest?.ExtraInfo?.ModuleApiId}, ModuleApiName : {model?.FtpRequest?.ExtraInfo?.ModuleApiName}, Zone : {model?.FtpRequest?.ExtraInfo?.Zone}, RequestAddress : {model?.FtpRequest?.ExtraInfo?.RequestAddress}, MediatorIndex : {model?.FtpRequest?.ExtraInfo?.MediatorIndex}, EndPointAddress : {model?.FtpRequest?.ExtraInfo?.EndPointUri}, State : {response.State}");

                    if (model.WaitForResponse)
                    {
                        model.TextMessage.NMSReplyTo = _activeMqHandler.GetDestinationReply(GetQueueNameByRefNumber(model.NMSCorrelationID));
                        var replyModel = ActiveMqProcessMessage.Create(model.RequestId, model.TextMessage, response.ToSafeJson());
                        var flagResponse = await _activeMqHandler.ReplyResponseToQueue(replyModel);

                        _logger.LogInformation(!flagResponse
                            ? $@"failed FtpRes Reply Sender."
                            : $@"Success FtpRes Reply Sender.");
                    }
                    else
                        _logger.LogInformation($@"Sender Set Config NoReply Res {response.ToSafeJson()}.");
                }
                else
                {
                    if(model.WaitForResponse)
                    {
                        IQueueResponseModel response = await FtpRequest(model);
                        responseMessage = ResponseMessage.Create(response);
                    }
                    else
                    {
                        _ = FtpRequest(model);
                        responseMessage = new ResponseMessage
                        {
                            IsSuccessStatusCode = true,
                            HttpStatusCode = (int)HttpStatusCode.OK
                        };
                    }
                }

                return responseMessage;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return responseMessage;
            }
            finally
            {
                proxyWatcher.Stop();
            }

        }

        #region PrivateMethods

        private async Task<IQueueResponseModel> FtpRequest(ExternalRequestModel model)
        {
            IQueueResponseModel response;
            if (!string.IsNullOrEmpty(model.FtpRequest.Method) && model.FtpRequest.Method?.ToUpper() == "DeleteAndUpload".ToUpper())
                response = await SendFtpDeleteAndUploadRequestAsync(model.FtpRequest);
            else
                response = await SendFtpUploadRequestAsync(model.FtpRequest);

            return response;
        }

        private async Task<IQueueResponseModel> SendFtpUploadRequestAsync(FtpRequestModel request)
        {
            IQueueResponseModel result;

            using (var cts = new CancellationTokenSource())
            {
                var watcher = new Stopwatch();
                try
                {

                    byte[] contentByte;
                    if (request.ByteObject != null && request.ByteObject.Length > 0)
                        contentByte = request.ByteObject;
                    else
                        contentByte = Encoding.UTF8.GetBytes(request.Content);

                    var ftpWebRequest = _ftpWebRequestFactory.Create(request, contentByte.Length);

                    _logger.LogInformation($@"Start SendFtpRequestAsync -- path: {ftpWebRequest.RequestUri.GetLeftPart(UriPartial.Authority)} -- TimeOut: {request.ReadWriteTimeout.GetValueOrDefault(_ftpConnectionOptions.ReadWriteTimeout)}");

                    cts.CancelAfter(TimeSpan.FromMilliseconds(request.ReadWriteTimeout.GetValueOrDefault(_ftpConnectionOptions.ReadWriteTimeout)));
                    using (var requestStream = await ftpWebRequest.GetRequestStreamAsync())
                        await requestStream.WriteAsync(contentByte, 0, contentByte.Length, cts.Token);

                    using (var response = (FtpWebResponse)await ftpWebRequest.GetResponseAsync())
                    {
                        cts.Cancel();
                        watcher.Stop();
                        var isSuccess = response.StatusCode == FtpStatusCode.ClosingData;
                        result = QueueResponseModel.CreateModel(isSuccess, isSuccess ? QueueResponseState.Success : QueueResponseState.Failed, watcher.ElapsedMilliseconds, CurrentIp.Ip);
                        _logger.LogInformation($"Ftp Upload StatusCode: {response.StatusCode} StatusDesc: {response.StatusDescription} uploadTime:{watcher.ElapsedMilliseconds}ms");
                    }
                }
                catch (TaskCanceledException tce)
                {
                    watcher.Stop();
                    result = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds, QueueResponseState.TimeOut, CurrentIp.Ip);
                    _logger.LogWarning(tce, $@"SendFtpRequest TaskCanceledException ResTime: {watcher.ElapsedMilliseconds}ms -- {tce.Message}");
                }
                catch (Exception ex)
                {
                    watcher.Stop();
                    result = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds, QueueResponseState.Failed, CurrentIp.Ip);
                    _logger.LogError(ex, $@"SendFtpRequest Exception ResTime: {watcher.ElapsedMilliseconds}ms -- {ex.Message}");
                }
            }
            return result;
        }

        private async Task<IQueueResponseModel> SendFtpDeleteAndUploadRequestAsync(FtpRequestModel request)
        {
            IQueueResponseModel result;

            using (var cts = new CancellationTokenSource())
            {
                var watcher = new Stopwatch();
                try
                {
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    byte[] contentByte;
                    if (request.ByteObject != null && request.ByteObject.Length > 0)
                        contentByte = request.ByteObject;
                    else
                        contentByte = Encoding.UTF8.GetBytes(request.Content);

                    var ftpWebRequest = _ftpWebRequestFactory.Create(request, contentByte.Length);

                    _logger.LogInformation($@"Start SendFtpDeleteAndUploadRequestAsync -- path: {ftpWebRequest.RequestUri.GetLeftPart(UriPartial.Authority)} -- TimeOut: {request.ReadWriteTimeout.GetValueOrDefault(_ftpConnectionOptions.ReadWriteTimeout)}");

                    _logger.LogInformation($@"FtpRequestModel -- Host: {request.Host} -- Path: {request.Path} -- Method: {request.Method}");

                    cts.CancelAfter(TimeSpan.FromMilliseconds(request.ReadWriteTimeout.GetValueOrDefault(_ftpConnectionOptions.ReadWriteTimeout)));

                    if (!CheckIfDirectoryExistsOnServer(request))
                    {
                        MakeDirectory(request);
                    }

                    if (CheckIfFileExistsOnServer(request))
                    {
                        DeleteFile(request);
                    }

                    using (var requestStream = await ftpWebRequest.GetRequestStreamAsync())
                        await requestStream.WriteAsync(contentByte, 0, contentByte.Length, cts.Token);

                    using (var response = (FtpWebResponse)await ftpWebRequest.GetResponseAsync())
                    {
                        cts.Cancel();
                        watcher.Stop();
                        var isSuccess = response.StatusCode == FtpStatusCode.ClosingData;
                        result = QueueResponseModel.CreateModel(isSuccess, isSuccess ? QueueResponseState.Success : QueueResponseState.Failed, watcher.ElapsedMilliseconds, CurrentIp.Ip);
                        _logger.LogInformation($"Ftp Upload StatusCode: {response.StatusCode} StatusDesc: {response.StatusDescription} uploadTime:{watcher.ElapsedMilliseconds}ms");
                    }
                }
                catch (TaskCanceledException tce)
                {
                    watcher.Stop();
                    result = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds, QueueResponseState.TimeOut, CurrentIp.Ip);
                    _logger.LogWarning(tce, $@"SendFtpDeleteAndUploadRequestAsync TaskCanceledException ResTime: {watcher.ElapsedMilliseconds}ms -- {tce.Message}");
                }
                catch (Exception ex)
                {
                    watcher.Stop();
                    result = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds, QueueResponseState.Failed, CurrentIp.Ip);
                    _logger.LogError(ex, $@"SendFtpRequest Exception ResTime: {watcher.ElapsedMilliseconds}ms -- {ex.Message}");
                }
            }
            return result;
        }


        private bool CheckIfDirectoryExistsOnServer(FtpRequestModel request)
        {
            try
            {
                _logger.LogInformation("Start CheckIfDirectoryExistsOnServer.");
                var requestListDirectory = new FtpRequestModel
                {
                    ConnectionName = request.ConnectionName,
                    Method = WebRequestMethods.Ftp.ListDirectory,
                    Path = Path.GetDirectoryName(request.Path) + "\\"
                };
                _logger.LogInformation($"FtpRequestModel: {requestListDirectory.ToJson()}");
                var ftpWebRequest = _ftpWebRequestFactory.Create(requestListDirectory, 0);
                var ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
                _logger.LogInformation("Directory Exist.");
                return true;
            }
            catch (WebException ex)
            {
                var ftpWebResponse = (FtpWebResponse)ex.Response;
                if (ftpWebResponse.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                {
                    _logger.LogInformation($"Ftp StatusCode: {ftpWebResponse.StatusCode} StatusDesc: {ftpWebResponse.StatusDescription}");
                    _logger.LogInformation("Directory Not Exist.");
                    return false;
                }
                _logger.LogError($"CheckIfDirectoryExistsOnServer.With Response: {ftpWebResponse.ToJson()}", ex);
            }
            return false;
        }

        private bool CheckIfFileExistsOnServer(FtpRequestModel request)
        {
            try
            {
                _logger.LogInformation("Start CheckIfFileExistsOnServer.");
                var requestGetFileSize = new FtpRequestModel
                {
                    ConnectionName = request.ConnectionName,
                    Method = WebRequestMethods.Ftp.GetFileSize,
                    Path = request.Path
                };
                _logger.LogInformation($"FtpRequestModel: {requestGetFileSize.ToJson()}");
                var ftpWebRequest = _ftpWebRequestFactory.Create(requestGetFileSize, 0);
                var ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
                _logger.LogInformation("File Exist.");
                return true;
            }
            catch (WebException ex)
            {
                var ftpWebResponse = (FtpWebResponse)ex.Response;
                if (ftpWebResponse.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                {
                    _logger.LogInformation($"Ftp StatusCode: {ftpWebResponse.StatusCode} StatusDesc: {ftpWebResponse.StatusDescription}");
                    _logger.LogInformation("File Not Exist.");
                    return false;
                }
                _logger.LogError($"CheckFileExistExcpetion. With Response: {ftpWebResponse.ToJson()}", ex);
            }
            return false;
        }

        private void MakeDirectory(FtpRequestModel request)
        {
            try
            {
                _logger.LogInformation("Start MakeDirectory.");
                var requestMakeDirectory = new FtpRequestModel
                {
                    ConnectionName = request.ConnectionName,
                    Method = WebRequestMethods.Ftp.MakeDirectory,
                    Path = Path.GetDirectoryName(request.Path) + "\\"
                };
                _logger.LogInformation($"FtpRequestModel: {requestMakeDirectory.ToJson()}");
                var ftpWebRequest = _ftpWebRequestFactory.Create(requestMakeDirectory, 0);
                using var ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                var ftpWebResponse = (FtpWebResponse)ex.Response;
                _logger.LogInformation($"Ftp StatusCode: {ftpWebResponse.StatusCode} StatusDesc: {ftpWebResponse.StatusDescription}");
                _logger.LogError($"MakeDirectoryExcpetion. With Response: {ftpWebResponse.ToJson()}", ex);
            }
        }

        private void DeleteFile(FtpRequestModel request)
        {
            try
            {
                _logger.LogInformation("Start DeleteFile.");
                var requestDeleteFile = new FtpRequestModel
                {
                    ConnectionName = request.ConnectionName,
                    Method = WebRequestMethods.Ftp.DeleteFile,
                    Path = request.Path
                };
                _logger.LogInformation($"FtpRequestModel: {requestDeleteFile.ToJson()}");
                var ftpWebRequest = _ftpWebRequestFactory.Create(requestDeleteFile, 0);
                using var ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                var ftpWebResponse = (FtpWebResponse)ex.Response;
                _logger.LogInformation($"Ftp StatusCode: {ftpWebResponse.StatusCode} StatusDesc: {ftpWebResponse.StatusDescription}");
                _logger.LogError($"DeleteFileExcpetion. With Response: {ftpWebResponse.ToJson()}", ex);
            }
        }

        private string GetQueueNameByRefNumber(string coRelationId)
        {
            return coRelationId.SplitString(":").FirstOrDefault();
        }

        #endregion
    }
}
