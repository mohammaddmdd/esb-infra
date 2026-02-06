using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Samat.DeleteTashilatVasighe
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContents.JsonDeserialize<DeleteTashilatVasigheRequest>();

            var sendingXml =
            $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <tem:DeleteTashilatVasighe>
                             <tem:requestNum>{requestItem.requestNum}</tem:requestNum>
                             <tem:priority>{requestItem.priority}</tem:priority>
                          </tem:DeleteTashilatVasighe>
                       </soapenv:Body>
                    </soapenv:Envelope>";

            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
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
                result = response.Body.DeleteTashilatVasigheResponse.DeleteTashilatVasigheResult;
            }
            else
            if (!response.Body.DeleteTashilatVasigheResponse.DeleteTashilatVasigheResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.DeleteTashilatVasigheResponse.DeleteTashilatVasigheResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.DeleteTashilatVasigheResponse.DeleteTashilatVasigheResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.DeleteTashilatVasigheResponse.DeleteTashilatVasigheResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.DeleteTashilatVasigheResponse.DeleteTashilatVasigheResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    RsCode = resultMessage.RsCode,
                    ResultData = response.Body.DeleteTashilatVasigheResponse.DeleteTashilatVasigheResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
