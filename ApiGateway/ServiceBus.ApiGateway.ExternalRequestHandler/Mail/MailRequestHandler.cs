using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Net;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Mail
{
    public class MailRequestHandler : IMailRequestHandler
    {
        private readonly ILogger<MailRequestHandler> _logger;
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly MailConnectionOptions _mailConnectionOptions;
        private readonly IMailRequestFactory _mailRequestFactory;

        public MailRequestHandler(ILogger<MailRequestHandler> logger, IActiveMqHandler activeMqHandler, MailConnectionOptions mailConnectionOptions, IMailRequestFactory mailRequestFactory)
        {
            _logger = logger;
            _activeMqHandler = activeMqHandler;
            _mailConnectionOptions = mailConnectionOptions;
            _mailRequestFactory = mailRequestFactory;
        }

        public async Task<ResponseMessage> ProcessMailRequest(ExternalRequestModel model)
        {
            _logger.LogDebug($@"Start Proc MailReq.");
            ResponseMessage responseMessage = null;
            Stopwatch proxyWatcher = new Stopwatch();
            proxyWatcher.Start();

            try
            {
                if (!model.IsDirectCall)
                {
                    var response = await SendMailRequestAsync(model.MailRequest);

                    if (model.MailRequest.ExtraInfo != null)
                        _logger.LogInformation($@"MailRequest IpAddress: {CurrentIp.Ip} , ProcessTime: {proxyWatcher.ElapsedMilliseconds}, MediatorName: {model?.MailRequest?.ExtraInfo?.MediatorName} , ModuleId : {model?.MailRequest?.ExtraInfo?.ModuleId}, ModuleName : {model?.MailRequest?.ExtraInfo?.ModuleName}, ModuleApiId : {model?.MailRequest?.ExtraInfo?.ModuleApiId}, ModuleApiName : {model?.MailRequest?.ExtraInfo?.ModuleApiName}, Zone : {model?.MailRequest?.ExtraInfo?.Zone}, RequestAddress : {model?.MailRequest?.ExtraInfo?.RequestAddress}, MediatorIndex : {model?.MailRequest?.ExtraInfo?.MediatorIndex}, EndPointAddress : {model?.MailRequest?.ExtraInfo?.EndPointUri}, State : {response.State}");

                    if (model.WaitForResponse)
                    {
                        model.TextMessage.NMSReplyTo = _activeMqHandler.GetDestinationReply(GetQueueNameByRefNumber(model.NMSCorrelationID));
                        var replyModel = ActiveMqProcessMessage.Create(model.RequestId, model.TextMessage, response.ToSafeJson());
                        var flagResponse = await _activeMqHandler.ReplyResponseToQueue(replyModel);

                        _logger.LogInformation(!flagResponse
                            ? $@"failed MailRes Reply Sender."
                            : $@"Success MailRes Reply Sender.");
                    }
                    else
                        _logger.LogInformation($@"Sender Set Config NoReply Res {response.ToSafeJson()}.");
                }
                else
                {
                    if (model.WaitForResponse)
                    {
                        var response = await SendMailRequestAsync(model.MailRequest);
                        responseMessage = ResponseMessage.Create(response);
                    }
                    else
                    {
                        _ = SendMailRequestAsync(model.MailRequest);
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

        private async Task<IQueueResponseModel> SendMailRequestAsync(MailRequestModel request)
        {
            IQueueResponseModel result;

            using (var cts = new CancellationTokenSource())
            {
                var watcher = new Stopwatch();
                try
                {
                    byte[] contentByte = Encoding.UTF8.GetBytes(request.Body);

                    using (var smtpClient =await _mailRequestFactory.Create(request))
                    {
                        var message = _mailRequestFactory.CreateMessage(request);

                        _logger.LogInformation($@"Start SendMailReqAsync -- path: {smtpClient.ProxyClient} -- TimeOut: {request.ConnectionTimeOut.GetValueOrDefault(_mailConnectionOptions.ReadWriteTimeout)}");

                        watcher.Start();
                        cts.CancelAfter(TimeSpan.FromMilliseconds(request.ConnectionTimeOut.GetValueOrDefault(_mailConnectionOptions.ReadWriteTimeout)));
                        
                        await smtpClient.SendAsync(message,cts.Token);

                        cts.Cancel();
                        watcher.Stop();
                        smtpClient.Disconnect(true);
                        smtpClient.Dispose();
                    }
                   // var isSuccess = response.StatusCode == SmtpStatusCode.Ok;
                    result = QueueResponseModel.CreateModel(true, QueueResponseState.Success, watcher.ElapsedMilliseconds, CurrentIp.Ip);
                    _logger.LogInformation($"Sending Mail StatusCode: {SmtpStatusCode.Ok} sendTime:{watcher.ElapsedMilliseconds}ms");
                }
                catch (TaskCanceledException tce)
                {
                    watcher.Stop();
                    result = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds, QueueResponseState.TimeOut, CurrentIp.Ip);
                    _logger.LogWarning(tce, $@"SendMailRequest TaskCanceledException ResTime: { watcher.ElapsedMilliseconds }ms -- {tce.Message}");
                }
                catch (Exception ex)
                {
                    watcher.Stop();
                    result = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds, QueueResponseState.Failed, CurrentIp.Ip);
                    _logger.LogError(ex, $@"SendMailRequest Exception ResTime: { watcher.ElapsedMilliseconds }ms -- {ex.Message}");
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
