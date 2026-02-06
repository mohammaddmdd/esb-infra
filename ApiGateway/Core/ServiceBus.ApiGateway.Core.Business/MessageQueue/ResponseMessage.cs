using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.MessageQueue
{
    [Serializable]
    public record ResponseMessage : IResponseMessage
    {
        public string RequestId { get; set; }
        public string Content { get; set; }
        public int HttpStatusCode { get; set; }
        public string ContentType { get; set; }
        public string RequestUrl { get; set; }
        public Dictionary<string, string[]> Headers { get; set; } = new Dictionary<string, string[]>();
        public List<Cookie> Cookies { get; set; } = new List<Cookie>();
        public bool IsSuccessStatusCode { get; set; }
        public long EsbResponseTime { get; set; }
        public long ProxyResponseTime { get; set; }
        public string ContentEncoding { get; set; }
        public string ProxyIP { get; set; }
        public string ProxyEndPointUrl { get; set; }
    

        public static string GetBase64(ResponseMessage model)
        {
            return model == null ? "" : Convert.ToBase64String(Encoding.UTF8.GetBytes(model.ToJson(true)));
        }

        public static ResponseMessage Create(IQueueResponseModel model)
        {
            var responseMessage = new ResponseMessage();
            responseMessage.ProxyResponseTime = model.ProxyResponseTime;
            responseMessage.ProxyIP = model.ProxyIP;

            switch (model?.State)
            {
                case QueueResponseState.Success when model.IsSuccess:
                    {
                        responseMessage.IsSuccessStatusCode = true;
                        responseMessage.HttpStatusCode = (int)System.Net.HttpStatusCode.OK;
                        responseMessage.Content = model?.Body;
                        break;
                    }
                case QueueResponseState.Success when !model.IsSuccess:
                    {
                        responseMessage.HttpStatusCode = (int)System.Net.HttpStatusCode.ServiceUnavailable;
                        break;
                    }
                case QueueResponseState.TimeOut:
                    {
                        responseMessage.HttpStatusCode = (int)System.Net.HttpStatusCode.RequestTimeout;
                        break;
                    }
                default:
                    {
                        responseMessage.HttpStatusCode = (int)System.Net.HttpStatusCode.InternalServerError;
                        break;
                    }
            }

            return responseMessage;
        }

        public static ResponseMessage CreateFailed(Message message, string contentType, HttpStatusCode statusCode = System.Net.HttpStatusCode.Unauthorized)
        {
            return new ResponseMessage()
            {
                Content = EsbResponseBasicModel.Set(message).ToSafeJson(),
                ContentType = contentType,
                HttpStatusCode = (int)statusCode
            };
        }

        public static ResponseMessage Create(Message message, object content, string contentType, HttpStatusCode statusCode = System.Net.HttpStatusCode.OK)
        {
            return new ResponseMessage()
            {
                Content = EsbResponseModel.Set(message, content).ToSafeJson(),
                ContentType = contentType,
                HttpStatusCode = (int)statusCode
            };
        }

        public static ResponseMessage Set(string content, string contentType, int httpStatusCode, Dictionary<string, string[]> headers)
        {
            return new ResponseMessage()
            {
                Content = content,
                ContentType = contentType,
                HttpStatusCode = httpStatusCode,
                Headers = headers ?? new Dictionary<string, string[]>(),
                IsSuccessStatusCode = httpStatusCode >= 200 && httpStatusCode <= 299 ? true : false
            };
        }
    }
}
