using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace SoapToRestSample
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            //throw new ServerException();

            logger.LogInformation("LogGIn");
            //var messages = requestManager.GetResultMessagesAsync();
            //var requestContents = Encoding.Default.GetString(dispatcherMessage.BodyBytes);

            //var xDoc = XDocument.Load(new StringReader(requestContents));

            //var request = XmlHelper.CreateInstanceFromXml<GetCardInformationByClientInfo>(xDoc);
            var request = XmlHelper.CreateInstanceFromXml<GetCardInformationByClientInfo>(dispatcherMessage.BodyBytes);
            dispatcherMessage.BodyBytes = Encoding.Default.GetBytes(JsonConvert.SerializeObject(request));
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            logger.LogInformation("asdadasd");
            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<GetCardInfoResponse>();

            dispatcherMessage.EndPointResponse = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                            "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
                            "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" " +
                            "xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
                            "<soap:Body>                                           " +
                            "<GetCardInformationByClientInfoResponse xmlns=\"http://gateway.fanap.co.ir/\"> " +
                            "<GetCardInformationByClientInfoResult>   " +
                            $"<IsSuccess>{response.IsSuccess}</IsSuccess> " +
                            $"<ResultData>{response.ResultData}</ResultData> " +
                            "<ObjArray> " +
                            "<anyType />  " +
                            "<anyType />  " +
                            "</ObjArray>  " +
                            $"<Message>{response.Message}</Message>  " +
                            $"<SeqNumber>{response.SeqNumber}</SeqNumber>  " +
                            $"<RefrenceNumber>{response.RefrenceNumber}</RefrenceNumber>    " +
                            $"<TransDate>{response.TransDate}</TransDate>  " +
                            $"<Result>{response.RsCode}</Result>  " +
                            "<ResultLists> " +
                            "<xsd:schema>schema</xsd:schema>xml</ResultLists>   " +
                            "</GetCardInformationByClientInfoResult>  " +
                            "</GetCardInformationByClientInfoResponse> " +
                            "</soap:Body>  " +
                            "</soap:Envelope>";
            dispatcherMessage.ContentType = "text/xml";
        }
    }
}
