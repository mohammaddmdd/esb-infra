using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Samat.SendGovernmentTazminNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            await Task.Run(() =>
            {
                SendGovernmentTazminNumberRequest inputRequest = null;
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (!string.IsNullOrWhiteSpace(body))
                    inputRequest = body.JsonDeserialize<SendGovernmentTazminNumberRequest>();

                var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;

                var sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                        <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                        <soapenv:Header/>
                        <soapenv:Body>
                            <tem:SendGovernmentTazminNumber>
                               {(jsonObject == null ? string.Empty :
                             $@"{(jsonObject.ContainsKey("bankcode") ? $@"<tem:bankCode>{inputRequest.bankCode}</tem:bankCode>" : string.Empty)}
                                {(jsonObject.ContainsKey("shobecode") ? $@"<tem:shobeCode>{inputRequest.shobeCode}</tem:shobeCode>" : string.Empty)}
                                {(jsonObject.ContainsKey("requestnum") ? $@"<tem:requestNum>{inputRequest.requestNum}</tem:requestNum>" : string.Empty)}                                
                                {(jsonObject.ContainsKey("tazminnum") ? $@"<tem:tazminNum>{inputRequest.tazminNum}</tem:tazminNum>" : string.Empty)}")}   
                            </tem:SendGovernmentTazminNumber>
                        </soapenv:Body>
                    </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";

                var authHeader = "Basic YnBpXzM0OTI6RFlVQS0zMDU3";
                if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "Authorization"))
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { authHeader };
                else
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { authHeader });
            });
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            object result = new object();
            XmlSerializer serializer = new XmlSerializer(typeof(Envelope));
            Envelope response;
            using (TextReader reader = new StringReader(dispatcherMessage.EndPointResponse))
            {
                response = (Envelope)serializer.Deserialize(reader);
            }
            bool isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();

            if (isPure)
            {
                result = response.Body.SendGovernmentTazminNumberResponse.SendGovernmentTazminNumberResult;
            }
            else
            if (!response.Body.SendGovernmentTazminNumberResponse.SendGovernmentTazminNumberResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.SendGovernmentTazminNumberResponse.SendGovernmentTazminNumberResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.SendGovernmentTazminNumberResponse.SendGovernmentTazminNumberResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.SendGovernmentTazminNumberResponse.SendGovernmentTazminNumberResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.SendGovernmentTazminNumberResponse.SendGovernmentTazminNumberResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    RsCode = resultMessage.RsCode,
                    ResultData = response.Body.SendGovernmentTazminNumberResponse.SendGovernmentTazminNumberResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
