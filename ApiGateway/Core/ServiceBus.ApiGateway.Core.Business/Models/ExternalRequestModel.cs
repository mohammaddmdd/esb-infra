using Apache.NMS;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Models
{
    public class ExternalRequestModel
    {
        public string RequestId { get; set; }
        public bool IsDirectCall { get; set; }
        public bool WaitForResponse { get; set; }
        public string NMSCorrelationID { get; set; }
        public ITextMessage TextMessage { get; set; }
        public ProxyReqKind RequestKind { get; set; }
        public DispatcherMessageHttpReq HttpRequest { get; set; }
        public ExternalQueueRequestModel QueueRequest { get; set; }
        public DbRequestModel DbRequest { get; set; }
        public FtpRequestModel FtpRequest { get; set; }
        public MailRequestModel MailRequest { get; set; }
        public SftpRequestModel SftpRequest { get; set; }
        public KafkaRequestModel KafkaRequest { get; set; }

        public static ExternalRequestModel SetFromProxy(ITextMessage message, string requestId, bool waitForResponse)
        {
            ExternalRequestModel model = new ExternalRequestModel();
            model.TextMessage = message;
            model.RequestKind = (ProxyReqKind)message.NMSType.ToSafeInt();
            model.WaitForResponse = waitForResponse;
            model.RequestId = requestId;
            model.IsDirectCall = false;
            model.NMSCorrelationID = message.NMSCorrelationID;

            switch ((ProxyReqKind)message.NMSType.ToSafeInt())
            {
                case ProxyReqKind.HttpRequest:
                    {
                        model.HttpRequest = message.Text.JsonDeserialize<DispatcherMessageHttpReq>();
                        break;
                    }
                case ProxyReqKind.QueueRequest:
                    {
                        model.QueueRequest = message.Text.JsonDeserialize<ExternalQueueRequestModel>();
                        break;
                    }
                case ProxyReqKind.DbRequest:
                    {
                        model.DbRequest = message.Text.JsonDeserialize<DbRequestModel>();
                        break;
                    }
                case ProxyReqKind.FtpRequest:
                    {
                        model.FtpRequest = message.Text.JsonDeserialize<FtpRequestModel>();
                        break;
                    }
                case ProxyReqKind.MailRequest:
                    {
                        model.MailRequest = message.Text.JsonDeserialize<MailRequestModel>();
                        break;
                    }
                case ProxyReqKind.SftpRequest:
                    {
                        model.SftpRequest = message.Text.JsonDeserialize<SftpRequestModel>();
                        break;
                    }
                case ProxyReqKind.KafkaRequest:
                    {
                        model.KafkaRequest = message.Text.JsonDeserialize<KafkaRequestModel>();
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            return model;
        }

        public static ExternalRequestModel SetFromESB(DispatcherMessage dispatcherMessage, ProxyReqKind RequestKind)
        {
            ExternalRequestModel model = new ExternalRequestModel();
            model.RequestKind = RequestKind;
            model.NMSCorrelationID = dispatcherMessage.RequestId;
            model.IsDirectCall = true;
            model.RequestId = dispatcherMessage.RequestId;
            model.WaitForResponse = dispatcherMessage.IsSyncQueueRequest;

            switch (RequestKind)
            {
                case ProxyReqKind.HttpRequest:
                    {
                        model.HttpRequest = DispatcherMessageHttpReq.Set(dispatcherMessage);
                        break;
                    }
                case ProxyReqKind.QueueRequest:
                    {
                        model.QueueRequest = dispatcherMessage.QueueRequest;
                        break;
                    }
                case ProxyReqKind.DbRequest:
                    {
                        model.DbRequest = dispatcherMessage.DbRequest;
                        break;
                    }
                case ProxyReqKind.FtpRequest:
                    {
                        model.FtpRequest = dispatcherMessage.FtpRequest;
                        break;
                    }
                case ProxyReqKind.MailRequest:
                    {
                        model.MailRequest = dispatcherMessage.MailRequest;
                        break;
                    }
                case ProxyReqKind.SftpRequest:
                    {
                        model.SftpRequest = dispatcherMessage.SftpRequest;
                        break;
                    }
                case ProxyReqKind.KafkaRequest:
                    {
                        model.KafkaRequest = dispatcherMessage.KafkaRequest;
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            return model;
        }
        public static ExternalRequestModel SetFromBTM(ExternalQueueRequestModel externalQueueRequest, string requestId, bool isDirectCall = false)
        {
            ExternalRequestModel model = new ExternalRequestModel();
            model.RequestId = requestId;
            model.IsDirectCall = false;
            model.NMSCorrelationID = externalQueueRequest.RequestId;
            model.QueueRequest = externalQueueRequest;
            model.IsDirectCall = isDirectCall;

            return model;
        }
    }

    public class SmallExternalRequestModel
    {
        public bool UseDirectCall { get; set; }
        public bool EnableMultiWorkerProcess { get; set; }
    }
}
