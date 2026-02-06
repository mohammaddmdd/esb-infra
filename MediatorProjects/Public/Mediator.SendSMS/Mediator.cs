using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;
using System;
using System.Net.Sockets;
using System.Xml.Linq;
using System.IO;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.SendSMS;

namespace Mediator.SendSMS
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestString = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            string smsSenderAddress = mediatorOptions["SmsSenderAddress"];
            int smsSenderPort = int.Parse(mediatorOptions["SmsSenderPort"]);



            Request request;
            Message message;
            var sendSMSRequest = dispatcherMessage.GetExtraValue<string>("SendSMSRequest");

            if (!string.IsNullOrEmpty(sendSMSRequest))
            {
                request = sendSMSRequest.JsonDeserialize<Request>();
                dispatcherMessage.RequestHeaders.Clear();
                if (request.MobileNumber.StartsWith("989"))
                    request.MobileNumber = "09" + request.MobileNumber.Substring(3);
            }
            else
            {
                request = requestString.JsonDeserialize<Request>();
            }

            if (string.IsNullOrWhiteSpace(request.TextMessage))
            {
                message = await requestManager.GetResultMessageByRsCode(1766);
                dispatcherMessage.EndPointResponse = SendSMSResult(dispatcherMessage, message);
                return;
            }


            if (IsBadRequest(request))
            {
                message = await requestManager.GetResultMessageByRsCode(1038);
                dispatcherMessage.EndPointResponse = SendSMSResult(dispatcherMessage, message);
                return;
            }

            try
            {
                DoSendMessage(new SmsMessage
                {
                    TextMessage = request.TextMessage,
                    MobileNumber = request.MobileNumber
                }, smsSenderAddress, smsSenderPort);
                message = await requestManager.GetResultMessageByRsCode(1);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Mediator.SendSMS failed.", ex);
                message = await requestManager.GetResultMessageByRsCode(1718);
            }
            dispatcherMessage.EndPointResponse = SendSMSResult(dispatcherMessage, message);
            dispatcherMessage.ContentType = "application/json";


        }

        private void DoSendMessage(SmsMessage message, string smsSenderAddress, int smsSenderPort)
        {
            //_logger.LogInformation($"DoSendMessage function is started. Mobile: {message.Mobile}, Message: {message.Message}.");

            //For Mock 
            //return; //True Result
            //throw; //False Result
            //

            var sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            sender.Connect(smsSenderAddress, smsSenderPort);
            var xmlMsg = $@"<?xml version=""1.0"" encoding=""utf-16""?>
            <Message xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
              <Number>{message.MobileNumber}</Number>
              <Body>{message.TextMessage}</Body>
            </Message>";

            var encoder = new UTF8Encoding();
            sender.Send(encoder.GetBytes(xmlMsg));
            sender.Shutdown(SocketShutdown.Both);
            sender.Close();

            //_logger.LogInformation("Message sent successfully");
        }


        private string SendSMSResult(DispatcherMessage dispatcherMessage, Message message)
        {
            var result = new
            {
                message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            }.ToJson();
            if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("SendSMSRequest")))
            {
                dispatcherMessage.SetExtraValue("SendSMSResult", result);
                dispatcherMessage.IsPreMediationStep = true;
            }

            return result;
        }

        private bool IsBadRequest(Request request)
        {
            return string.IsNullOrWhiteSpace(request.MobileNumber)
                 || request.MobileNumber.Length != 11;
        }

    }
}
