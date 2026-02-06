using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.OldSamat.EstelamCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContents.JsonDeserialize<EstelamChequeRequest>();

            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            var username = mediatorOptions["ChequeStatusUsername"];
            var password = mediatorOptions["ChequeStatusPassword"];

            string sendingXml =
$@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:por=""http://portal.pbn.net"">
   <soapenv:Header>
      <por:IWebAuthendicationHeader>
         <por:PortalID>1</por:PortalID>
         <por:UserID>1</por:UserID>
         <por:Username>{username}</por:Username>
         <por:Password>{password}</por:Password>
         <por:Encrypted>False</por:Encrypted>
         <por:WebPageCall>0</por:WebPageCall>
         <por:ModuleId>0</por:ModuleId>
      </por:IWebAuthendicationHeader>
   </soapenv:Header>
   <soapenv:Body>
      <por:EstelamCheque>
         <por:CstmrTP>{requestItem.customerType}</por:CstmrTP>
         <por:IDNo>{requestItem.IdentificationNumber}</por:IDNo>
      </por:EstelamCheque>
   </soapenv:Body>
</soapenv:Envelope>";

            dispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(sendingXml);
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";

        }

        public class Error
        {
            public string ErrorCd { get; set; }
            public string ErrorDsc { get; set; }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            object result;
            var serializer = new XmlSerializer(typeof(Envelope));
            Envelope response;
            using (TextReader reader = new StringReader(dispatcherMessage.EndPointResponse))
            {
                response = (Envelope)serializer.Deserialize(reader);
            }

            var isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();
            List<Error> Errors;

            if (isPure)
                result = response.Body.EstelamChequeResponse.EstelamChequeResult;
            else if (!response.Body.EstelamChequeResponse.EstelamChequeResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.EstelamChequeResponse.EstelamChequeResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.EstelamChequeResponse.EstelamChequeResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.EstelamChequeResponse.EstelamChequeResult.ErrorCode);
                result = new
                {
                    EndPointResponse = response.Body.EstelamChequeResponse.EstelamChequeResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    resultMessage.RsCode,
                    ResultData = response.Body.EstelamChequeResponse.EstelamChequeResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }

    }
}