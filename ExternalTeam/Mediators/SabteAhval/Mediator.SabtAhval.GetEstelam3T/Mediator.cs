using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.SabteAhval.GetEstelam3T
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (!dispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"))
                    dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { $"http://est/EstelamPort/getEstelam3TRequest" });
                else
                    dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { $"http://est/EstelamPort/getEstelam3TRequest" };

                var requestAsXml =
                    $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:est=""http://est"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <est:getEstelam3T>                             
                             <arg0>{dispatcherMessage.ApiOptions["PublicSabteAhvalUserName"]}</arg0>                             
                             <arg1>{dispatcherMessage.ApiOptions["PublicSabteAhvalPassword"]}</arg1>                             
                             <arg2>{dispatcherMessage.ApiOptions["PublicSabteAhvalkeyhanUserId"]}</arg2>                             
                             <arg3>{dispatcherMessage.ApiOptions["PublicSabteAhvalkeyhanSerialKey"]}</arg3>                             
                             <arg4>                                
                                <birthDate>{requestModel.BirthDate}</birthDate>
                                <bookNo>{requestModel.BookNo}</bookNo>
                                <bookRow>{requestModel.BookRow}</bookRow>
                                <cardSerial>{requestModel.CardSerial}</cardSerial>
                                <dateHasPostfix>{requestModel.DateHasPostfix}</dateHasPostfix>
                                <family>{requestModel.Family}</family>
                                <familyHasPerfix>{requestModel.FamilyHasPerfix.ToSafeString()}</familyHasPerfix>
                                <familyHasPostfix>{requestModel.FamilyHasPostfix.ToSafeString()}</familyHasPostfix>
                                <fatherName>{requestModel.FatherName}</fatherName>
                                <gender>{requestModel.Gender}</gender>
                                <name>{requestModel.Name}</name>
                                <nameHasPerfix>{requestModel.NameHasPerfix.ToSafeString()}</nameHasPerfix>
                                <nameHasPostfix>{requestModel.NameHasPostfix.ToSafeString()}</nameHasPostfix>
                                <nin>{requestModel.NationalId}</nin>
                                <officeCode>{requestModel.OfficeCode}</officeCode>
                                <shenasnameIssueDate>{requestModel.ShenasnamehIssueDate}</shenasnameIssueDate>
                                <shenasnameNo>{requestModel.ShenasnameNo}</shenasnameNo>
                                <shenasnameSeri>{requestModel.ShenasnameSeri}</shenasnameSeri>
                                <shenasnameSerial>{requestModel.ShenasnameSerial}</shenasnameSerial>
                             </arg4>
                          </est:getEstelam3T>
                       </soapenv:Body>
                    </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = requestAsXml.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";

                if (!dispatcherMessage.RequestHeaders.Any(q => q.Key.Equals("Authorization",StringComparison.OrdinalIgnoreCase)))
                {
                    var authUsername = dispatcherMessage.ApiOptions["GsbServiceAuthUserName"];
                    var authPassword = dispatcherMessage.ApiOptions["GsbServiceAuthPassword"];
                    var auth = $"{authUsername}:{authPassword}";
                    var authHeader = "Basic " + Convert.ToBase64String(auth.ConvertToBytes());
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] {authHeader});
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message,ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                
                Message message;
                bool isSucceed;
                if (response.Body.getEstelam3TResponse.@return.estelam3TPersonInfoResult == null)
                {
                    message = await requestManager.GetResultMessageByRsCode(1122);
                    isSucceed = true;
                }
                else if (string.IsNullOrWhiteSpace(response.Body.getEstelam3TResponse.@return.estelam3TPersonInfoResult.message))
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    isSucceed = true;
                }
                else if (response.Body.getEstelam3TResponse.@return.estelam3TPersonInfoResult.message.ToUpper() == "IS.EXCEPTED")
                {
                    await SetEndpointResponseWithSuccessWithException(response, requestManager, dispatcherMessage);
                    return;
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages("SabteAhval", response.Body.getEstelam3TResponse.@return.estelam3TPersonInfoResult.message);
                    isSucceed = false;
                }

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.EndPointResponse = ResultModel.Set(message, response, isSucceed).ToJson();
            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }
        }

        private static async Task SetEndpointResponseWithSuccessWithException(Envelope response, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var exceptionObject = response?.Body?.getEstelam3TResponse?.@return?.estelam3TPersonInfoResult.exceptionMessage?.JsonDeserialize<ExceptionMessage>();
            var innerObject = exceptionObject?.Exceptions as JObject;
            var objectProperty = innerObject?.Properties().FirstOrDefault();
            var message = await requestManager.GetResultMessageByRsCode(MapExceptionTypeToEsb(objectProperty?.Name));
            dispatcherMessage.EndPointResponse = ResultModel
                .SetWithException(message, response, exceptionObject?.Exceptions ?? string.Empty)
                .ToJson();
        }

        private static int MapExceptionTypeToEsb(string exceptionType)
        {
            return exceptionType.ToLower() switch
            {
                "martyr" => 2313,
                "suspended" or "marked" => 2312,
                "cancellation" => 1676,
                "issue" => 2314,
                _ => 1,
            };
        }
    }
}
