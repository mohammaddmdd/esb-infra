using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Samat.EditTashilatNewAsli
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContents.JsonDeserialize<EditTashilatNewAsliRequest>();

            var sendingXml =
            $@"<?xml version=""1.0"" encoding=""utf-8""?>
                   <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                      <soapenv:Header/>
                      <soapenv:Body>
                          <tem:EditTashilatNewAsli>
                             <tem:bankCode>{requestItem.bankCode}</tem:bankCode>
                             <tem:shobeCode>{requestItem.shobeCode}</tem:shobeCode>
                             <tem:requestNum>{requestItem.requestNum}</tem:requestNum>
                             <tem:fieldName>{requestItem.fieldName}</tem:fieldName>
                             <tem:fieldNewValue1>{requestItem.fieldNewValue1}</tem:fieldNewValue1>
                             <tem:fieldNewValue2>{requestItem.fieldNewValue2}</tem:fieldNewValue2>
                             <tem:fieldNewValue3>{requestItem.fieldNewValue3}</tem:fieldNewValue3>
                          </tem:EditTashilatNewAsli>
                       </soapenv:Body>
                    </soapenv:Envelope>";

            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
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
                result = response.Body.EditTashilatNewAsliResponse.EditTashilatNewAsliResult;
            else if (!response.Body.EditTashilatNewAsliResponse.EditTashilatNewAsliResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.EditTashilatNewAsliResponse.EditTashilatNewAsliResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.EditTashilatNewAsliResponse.EditTashilatNewAsliResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.EditTashilatNewAsliResponse.EditTashilatNewAsliResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.EditTashilatNewAsliResponse.EditTashilatNewAsliResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    resultMessage.RsCode,
                    ResultData = response.Body.EditTashilatNewAsliResponse.EditTashilatNewAsliResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
