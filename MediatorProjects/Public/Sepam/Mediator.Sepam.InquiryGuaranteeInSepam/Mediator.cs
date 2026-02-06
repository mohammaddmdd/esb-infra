using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Xml;

namespace Mediator.Sepam.InquiryGuaranteeInSepam
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            if (IsBadRequest(request))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                throw new MediatorException(message.FaMessage, message.RsCode, 0);
            }
            else
            {
                var options = await requestManager.GetMediatorServiceOptions();
                var userName = options["SepamWebServiceUserName"];
                var password = options["SepamWebServicePassword"];
                string requestMessage = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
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
<isc:REQBLGSMSV1>
<isc:LGNUMBER>{request.GuaranteeCode}</isc:LGNUMBER>
<isc:NATIONALID>{request.NationalId}</isc:NATIONALID>
</isc:REQBLGSMSV1>
</soapenv:Body>
</soapenv:Envelope>";
                dispatcherMessage.SecondaryBodyBytes = requestMessage.ConvertToBytes();
                dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Post;
                dispatcherMessage.ContentType = "text/xml";
            }

        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                var message = await requestManager.GetThirdPartyResultMessages("Sepam", response.Body.RESBLGSMSV1.RetCode);
                if (message.RsCode == 1)
                    endpointResponse = SetSuccessResult(response, message);
                else
                    endpointResponse = SetErrorResult(message);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("CastingExc", ex);
                throw new MediatorException("CastingErr", 1016);
            }
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.EndPointResponse = endpointResponse;
        }
        private bool IsBadRequest(RequestModel model)
        {
            return model.GuaranteeCode.Length != 16 || model.NationalId.Length > 11 || model.NationalId.Length < 9;
        }
        private string SetSuccessResult(Envelope model, Message message)
        {
            PaymentStatus status;
            switch (model.Body.RESBLGSMSV1.ISDEPTOR.ToLower())
            {
                case "y": status = PaymentStatus.Paid; break;
                case "n": status = PaymentStatus.NoPaid; break;
                case "t": status = PaymentStatus.Settlement; break;
                default: status = PaymentStatus.Settlement; break;

            };

            return new ResultModel
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = new ResultData
                {
                    TrackingCode = model.Body.RESBLGSMSV1.TRACKNO,
                    GuaranteeCode = model.Body.RESBLGSMSV1.LGNUMBER,
                    NationalId = model.Body.RESBLGSMSV1.NATIONALID,
                    GuaranteeInfo = model.Body.RESBLGSMSV1.LGInfo,
                    Status = Convert.ToInt32(model.Body.RESBLGSMSV1.LGSTATUS),
                    IsSusspend = model.Body.RESBLGSMSV1.ISSUSPENDED == "Y" ? true : false,
                    PaymentStatus = status,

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
