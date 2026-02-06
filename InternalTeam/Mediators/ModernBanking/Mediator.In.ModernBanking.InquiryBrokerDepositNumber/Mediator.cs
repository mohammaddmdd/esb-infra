using Mediator.In.ModernBanking.InquiryBrokerDepositNumber.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.InquiryBrokerDepositNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                (string depositNumber, int brokerId) = CheckIsPure(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = GenerateRequestModel(depositNumber, brokerId);
                dispatcherMessage.ContentType = "text/xml";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>())?.Body?.GetBrokerAssignmentWithoutAuthenticationResponse?.GetBrokerAssignmentWithoutAuthenticationResult?.JsonDeserialize<ResponseModel>();
                    if (response.IsSuccess)
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, response.Data);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages("ModernBanking", response.ErrorCode);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
        #region Private Methods
        private byte[] GenerateRequestModel(string depositNumber, int brokerId)
        {
            var request = $@"""BrokerId"":""{brokerId}"",""depositNumber"":""{depositNumber}""";
            var requestXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
  <soap:Body>
    <GetBrokerAssignmentWithoutAuthentication xmlns=""http://tempuri.org/"">
      <request>{{{request}}}</request>
    </GetBrokerAssignmentWithoutAuthentication>
  </soap:Body>
</soap:Envelope>";
            return Encoding.UTF8.GetBytes(requestXml);
        }
        private static (string depositNumber, int brokerId) CheckIsPure(DispatcherMessage dispatcherMessage)
        {
            int brokerId;
            var depositNumber = dispatcherMessage.GetExtraValue<string>("DepositNumber");
            if (!string.IsNullOrEmpty(depositNumber))
            {
                brokerId = dispatcherMessage.GetExtraValue<int>("BrokerId");
            }
            else
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                depositNumber = requestModel.DepositNumber;
                brokerId = requestModel.BrokerId;
            }
            return (depositNumber, brokerId);
        }
        #endregion
    }
}