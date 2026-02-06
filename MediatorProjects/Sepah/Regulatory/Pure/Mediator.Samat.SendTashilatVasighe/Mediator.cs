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

namespace Mediator.Samat.SendTashilatVasighe
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            await Task.Run(() =>
            {
                string requestContents = Encoding.ASCII.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<SendTashilatVasigheRequest>();

                var sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                   <soapenv:Envelope 
                        xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/""
                        xmlns:tem=""http://tempuri.org/""
                        xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                   <soapenv:Header/>
                   <soapenv:Body>
                      <tem:SendTashilatVasighe>
                         <tem:vasighe>
                            <sam:Amount>{requestItem.sendTashilatVasighe.vasighe.Amount}</sam:Amount>
                            <sam:Priority>{requestItem.sendTashilatVasighe.vasighe.Priority}</sam:Priority>
                            <sam:RequestNum>{requestItem.sendTashilatVasighe.vasighe.RequestNum}</sam:RequestNum>
                            <sam:Type>{requestItem.sendTashilatVasighe.vasighe.Type}</sam:Type>
                         </tem:vasighe>
                      </tem:SendTashilatVasighe>
                    </soapenv:Body>
                    </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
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
                result = response.Body.SendTashilatVasigheResponse.SendTashilatVasigheResult;
            }
            else
            if (!response.Body.SendTashilatVasigheResponse.SendTashilatVasigheResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.SendTashilatVasigheResponse.SendTashilatVasigheResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.SendTashilatVasigheResponse.SendTashilatVasigheResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.SendTashilatVasigheResponse.SendTashilatVasigheResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.SendTashilatVasigheResponse.SendTashilatVasigheResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    RsCode = resultMessage.RsCode,
                    ResultData = response.Body.SendTashilatVasigheResponse.SendTashilatVasigheResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
