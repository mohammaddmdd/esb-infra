using System;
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

namespace Mediator.Samat.GetEstelamAsli
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            await Task.Run(() =>
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<GetEstelamAsliRequest>();

                var sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
                                   xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
                                   xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <soap:Body>
                            <GetEstelamAsli xmlns=""http://tempuri.org/"">
                                <estlmId type=""string"">{requestItem.EstlmId}</estlmId>
                                <cstmrType type=""string"">{requestItem.CstmrType}</cstmrType>
                                <cstmrShenase type=""string"">{requestItem.CstmrShenase}</cstmrShenase>
                                <cstmrName type=""string"">{requestItem.CstmrName}</cstmrName>
                                <cstmrLName type=""string"">{requestItem.CstmrLName}</cstmrLName>
                            </GetEstelamAsli>
                        </soap:Body>
                    </soap:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            });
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

            if (isPure)
                result = response.Body.GetEstelamAsliResponse.GetEstelamAsliResult;
            else if (!response.Body.GetEstelamAsliResponse.GetEstelamAsliResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.GetEstelamAsliResponse.GetEstelamAsliResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.GetEstelamAsliResponse.GetEstelamAsliResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.GetEstelamAsliResponse.GetEstelamAsliResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.GetEstelamAsliResponse.GetEstelamAsliResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    resultMessage.RsCode,
                    ResultData = response.Body.GetEstelamAsliResponse.GetEstelamAsliResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}