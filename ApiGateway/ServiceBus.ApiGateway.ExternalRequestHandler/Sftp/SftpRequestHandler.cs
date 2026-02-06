using Microsoft.Extensions.Logging;
using Renci.SshNet;
using Renci.SshNet.Async;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Net;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Sftp
{
    public class SftpRequestHandler : ISftpRequestHandler
    {
        private readonly ILogger<SftpRequestHandler> _logger;
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly SftpConnectionOptions _sftpConnectionOptions;
        private readonly ISftpRequestFactory _sftpRequestFactory;

        public SftpRequestHandler(ILogger<SftpRequestHandler> logger, IActiveMqHandler activeMqHandler, SftpConnectionOptions sftpConnectionOptions, ISftpRequestFactory sftpRequestFactory)
        {
            _logger = logger;
            _activeMqHandler = activeMqHandler;
            _sftpConnectionOptions = sftpConnectionOptions;
            _sftpRequestFactory = sftpRequestFactory;
        }

        public async Task<ResponseMessage> ProcessSftpRequest(ExternalRequestModel model)
        {
            _logger.LogDebug($@"Start Proc SftpReq.");
            Stopwatch proxyWatcher = new Stopwatch();
            proxyWatcher.Start();

            ResponseMessage responseMessage = null;

            try
            {
                if (!model.IsDirectCall)
                {
                    var response = await SendSftpUploadRequestAsync(model.SftpRequest);
                    if (model.SftpRequest.ExtraInfo != null)
                        _logger.LogInformation($@"SftpRequest IpAddress: {CurrentIp.Ip} , ProcessTime: {proxyWatcher.ElapsedMilliseconds}, MediatorName: {model?.SftpRequest?.ExtraInfo?.MediatorName} , ModuleId : {model?.SftpRequest?.ExtraInfo?.ModuleId}, ModuleName : {model?.SftpRequest?.ExtraInfo?.ModuleName}, ModuleApiId : {model?.SftpRequest?.ExtraInfo?.ModuleApiId}, ModuleApiName : {model?.SftpRequest?.ExtraInfo?.ModuleApiName}, Zone : {model?.SftpRequest?.ExtraInfo?.Zone}, RequestAddress : {model?.SftpRequest?.ExtraInfo?.RequestAddress}, MediatorIndex : {model?.SftpRequest?.ExtraInfo?.MediatorIndex}, EndPointAddress : {model?.SftpRequest?.ExtraInfo?.EndPointUri}, State : {response.State}");

                    if (model.WaitForResponse)
                    {
                        model.TextMessage.NMSReplyTo = _activeMqHandler.GetDestinationReply(GetQueueNameByRefNumber(model.NMSCorrelationID));
                        var replyModel = ActiveMqProcessMessage.Create(model.RequestId, model.TextMessage, response.ToSafeJson());
                        var flagResponse = await _activeMqHandler.ReplyResponseToQueue(replyModel);

                        _logger.LogInformation(!flagResponse
                            ? $@"failed SftpRes Reply Sender."
                            : $@"Success SftpRes Reply Sender.");
                    }
                    else
                        _logger.LogInformation($@"Sender Set Config NoReply Res {response.ToSafeJson()}.");
                }
                else
                {
                    if (model.WaitForResponse)
                    {
                        var response = await SendSftpUploadRequestAsync(model.SftpRequest);
                        responseMessage = ResponseMessage.Create(response);
                    }
                    else
                    {
                        _ = SendSftpUploadRequestAsync(model.SftpRequest);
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

        private async Task<IQueueResponseModel> SendSftpUploadRequestAsync(SftpRequestModel request)
        {
            IQueueResponseModel result;
            SftpClient sftpClient = null;
            using (var cts = new CancellationTokenSource())
            {
                var watcher = new Stopwatch();
                try
                {
                    sftpClient = _sftpRequestFactory.Create(request);

                    _logger.LogInformation($@"Start SendSftpRequestAsync -- path: {sftpClient.ListDirectory(".")} -- TimeOut: {request.ReadWriteTimeout.GetValueOrDefault(_sftpConnectionOptions.ReadWriteTimeout)}");
                    watcher.Start();
                    cts.CancelAfter(TimeSpan.FromMilliseconds(request.ReadWriteTimeout.GetValueOrDefault(_sftpConnectionOptions.ReadWriteTimeout)));

                    var path = $"{sftpClient.WorkingDirectory}/{request.Path}";
                    if (!string.IsNullOrEmpty(request.Content))
                    {
                        path += $"/{request.FileName}";
                        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(request.Content));
                        await sftpClient.UploadAsync(stream, path, true);
                    }
                    else
                    {
                        if (request.Attachments != null && request.Attachments.Any())
                        {
                            var newPath = "";
                            foreach (var item in request.Attachments)
                            {
                                newPath = $"{path}/{item.Key}";
                                using var source = new MemoryStream(item.Value);
                                await sftpClient.UploadAsync(source, newPath, true);
                            }
                            path = newPath;
                        }
                    }
                    cts.Cancel();
                    watcher.Stop();

                    var isSuccess = sftpClient.Exists(path);
                    result = QueueResponseModel.CreateModel(isSuccess, isSuccess ? QueueResponseState.Success : QueueResponseState.Failed, watcher.ElapsedMilliseconds, CurrentIp.Ip);
                    _logger.LogInformation($"Sftp File Upload StatusCode: {sftpClient.GetStatus(path)} uploadTime:{watcher.ElapsedMilliseconds}ms");
                }
                catch (TaskCanceledException tce)
                {
                    watcher.Stop();
                    result = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds, QueueResponseState.TimeOut, CurrentIp.Ip);
                    _logger.LogWarning(tce, $@"SendSftpRequest TaskCanceledException ResTime: {watcher.ElapsedMilliseconds}ms -- {tce.Message}");
                }
                catch (Exception ex)
                {
                    watcher.Stop();
                    result = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds, QueueResponseState.Failed, CurrentIp.Ip);
                    _logger.LogError(ex, $@"SendSftpRequest Exception ResTime: {watcher.ElapsedMilliseconds}ms -- {ex.Message}");
                }
                finally
                {
                    if (sftpClient != null)
                        sftpClient.Dispose();
                }
            }
            return result;
        }

        private string GetQueueNameByRefNumber(string coRelationId)
        {
            return coRelationId.SplitString(":").FirstOrDefault();
        }

        #endregion
    }
}