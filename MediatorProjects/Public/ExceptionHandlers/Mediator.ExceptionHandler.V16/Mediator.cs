using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.IO;
using System.Xml.Linq;
using System.Linq;

namespace Mediator.ExceptionHandler.V16
{
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            logger.LogInformation("Try to handle Exception V16");
            response.HttpStatusCode = HttpStatusCode.OK;
            response.ContentType = "text/xml;charset=UTF-8";
            try
            {
                var requestData = XElement.Load(new MemoryStream(requestResponse.RequestBodyBytes));
                var iban = requestData.GetXmlPropValue("IBAN");
                var refNum = requestData.GetXmlPropValue("ReferenceNumber");
                string endpoint = iban?.Substring(4, 8) == requestResponse.Module.RequestModuleApi?.ModuleApiAppSettings?.FirstOrDefault(f => f.Key == "PodIbanPattern")?.Value ? "ز" : "Core";
                switch (exception)
                {
                    case MediatorException _mediatorException:
                        logger?.LogWarning(_mediatorException, $"{_mediatorException.Message} RsCode:{_mediatorException.RsCode}");
                        logger.LogInformation($"{endpoint}Ex16IbanV1AccountStatus:06");
                        break;
                    default:
                        logger.LogError(exception, exception.Message);
                        break;
                }
                response.Body = GenerateMediatorException(iban, refNum);
            }
            catch (Exception ex)
            {
                response.Body = GenerateMediatorException(string.Empty, string.Empty);
                logger.LogError(ex, ex.Message);
            }
        }

        private string GenerateLogMessage(Message resultMessage, HttpStatusCode statusCode, ILogger logger)
        {
            var result = $@"<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
                        <soap:Header>
                           <soap12:Upgrade xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                              <soap12:SupportedEnvelope qname=""soap:Envelope""/>
                              <soap12:SupportedEnvelope qname=""soap12:Envelope""/>
                           </soap12:Upgrade>
                        </soap:Header>
                        <soap:Body>
                           <soap:Fault>
                              <faultcode>UnknownError</faultcode>
                              <faultstring>{resultMessage.FaMessage}</faultstring>
                              <detail/>
                           </soap:Fault>
                        </soap:Body>
                        </soap:Envelope>";
            logger?.LogWarning($"Res: {result}, StatusCode: {statusCode}");
            return result;
        }

        private string GenerateMediatorException(string iban, string refNum)
        {
            var result = $@"<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
                        <soap:Body>
                           <DepositIbanInquiryReceiveResponse xmlns=""https://ibank.bankpasargad.com"">
                              <DepositIbanInquiryReceiveResult>
{(!string.IsNullOrWhiteSpace(iban) ? $"<RequestedIBan>{iban}</RequestedIBan>" : "<RequestedIBan/>")}
{(!string.IsNullOrWhiteSpace(refNum) ? $"<ReferenceNumber>{refNum}</ReferenceNumber>" : "<ReferenceNumber/>")}
                                 <AccountNumber/>
                                 <AccountStatus>06</AccountStatus>
                                 <PaymentCode/>
                                 <PaymentCodeValid/>
                                 <AccountComment>به علت بروز مشکل عملیات انجام نشد</AccountComment>
                                 <AccountOwners>
                                    <AccountOwner>
                                       <FirstName/>
                                       <LastName/>
                                    </AccountOwner>
                                 </AccountOwners>
                              </DepositIbanInquiryReceiveResult>
                           </DepositIbanInquiryReceiveResponse>
                        </soap:Body>
                        </soap:Envelope>";
            return result;
        }
    }
}