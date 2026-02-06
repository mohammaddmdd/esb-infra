using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Xml;

namespace Mediator.Sepam.InquiryEtebarAsnadeiInSepam
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            if (IsBadRequest(requestItem))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                throw new MediatorException(message.FaMessage, message.RsCode, 0);
            }
            var options = await requestManager.GetMediatorServiceOptions();
            var userName = options["SepamWebServiceUserName"];
            var password = options["SepamWebServicePassword"];
            string request = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:isc=""http://isc.co.ir"">
<soapenv:Header>
<wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
<wsse:UsernameToken>
<wsse:Username xmlns:wsu=""http://docs.oasisopen.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">{userName}</wsse:Username>
<wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText"">{password}</wsse:Password>
</wsse:UsernameToken>
</wsse:Security>
</soapenv:Header>
<soapenv:Body>
<isc:REQBLCSMSV1>
<isc:LCNUMBER>{requestItem.EtebarAsnadeiCode}</isc:LCNUMBER>
<isc:NATIONALID>{requestItem.NationalId}</isc:NATIONALID>
</isc:REQBLCSMSV1>
</soapenv:Body>
</soapenv:Envelope>";
            dispatcherMessage.SecondaryBodyBytes = request.ConvertToBytes();
            dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Post;
            dispatcherMessage.ContentType = "text/xml";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                var message = await requestManager.GetThirdPartyResultMessages("Sepam", response.Body.RESBLCSMSV1.RetCode);
                if (message.RsCode == 1)
                    endpointResponse = SetSuccessResult(message, response);
                else
                    endpointResponse = SetErrorResult(message);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("CastingExc", ex);
                throw new MediatorException("CastingErr",1016);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";

        }

        private bool IsBadRequest(RequestModel model)
        {
            return model.EtebarAsnadeiCode.Length != 16 || model.NationalId.ToString().Length > 11;
        }

        private string SetSuccessResult(Message message, Envelope model)
        {
            return new ResultModel
            {
                IsSuceess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = new ResultData
                {
                    TrackingCode = model.Body.RESBLCSMSV1.TRACKNO,
                    EtebarAsnadeiCode = model.Body.RESBLCSMSV1.LCNUMBER,
                    NationalId = model.Body.RESBLCSMSV1.NATIONALID,
                    EtebarAsnadeiInfo = model.Body.RESBLCSMSV1.LCInfo,
                    Status = Convert.ToInt32(model.Body.RESBLCSMSV1.LCSTATUS),
                }
            }.ToJson();
        }
        private string SetErrorResult(Message message)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }
    }
}
