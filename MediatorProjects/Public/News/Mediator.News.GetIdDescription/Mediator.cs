using System.IO;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;


namespace Mediator.News.GetIdDescription
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            var newsUsername = mediatorOptions["NewsUsername"];
            var newsPassword = mediatorOptions["NewsPassword"];
            var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContents.JsonDeserialize<Request>();
            var requestData = $@"<userid>{newsUsername}</userid>
                                     <password>{newsPassword}</password>
                                     <action>GetIdDescription</action>
                                     <body>
                                        <id>{requestItem.Id}</id>
                                     </body>";

            var xmlBody = $@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:tem=""http://tempuri.org/"">
                             <soap:Header/>
                             <soap:Body>
                                 <tem:XmsRequest>
                                     <tem:requestData>
                                         <![CDATA[<request version=""1.0"">{requestData}</request>]]>
                                     </tem:requestData>
                                 </tem:XmsRequest>
                             </soap:Body>
                         </soap:Envelope>";
            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(xmlBody);
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = dispatcherMessage.EndPointResponse;
            dispatcherMessage.EndPointResponse = result.Replace("&lt;", "<").Replace("&gt;", ">");
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
            var body = xmlDoc.GetElementsByTagName("body");//("response");
            var codeElement = xmlDoc.GetElementsByTagName("code");
            var resultCode = "";
            if (codeElement.Count > 0)
                resultCode = codeElement.Item(0).InnerText;

            object response = body;
            if (body.Count > 0)
            {
                var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse)));
                var newsArrayXml = xmlElement.Descendants().Where(a => a.Name.LocalName.ToLower() == "r");

                var newsArray = newsArrayXml.Select(r => new
                {
                    id = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "id")?.Value,
                    fn = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "fn")?.Value,
                });
                response = new { Descriptions = newsArray };
            }


            bool isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();
            if (isPure)
            {
                result = response?.ToJson();
            }
            else
            {
                //string jsonText01 = JsonConvert.SerializeXmlNode(xmlDoc);
                //string jsonText02 = JsonConvert.SerializeXmlNode(result1.Item(0));
                string jsonText = response.ToSafeJson();

                //var stream = new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse));
                //var xmlElement = XElement.Load(stream);
                //var response0 = xmlElement.GetXmlPropValue("XmsRequestResult");

                int rsCode = (resultCode == "ok" ? 1 : 0);
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                var res = new
                {
                    IsSuccess = (rsCode == 1),
                    Message = message?.FaMessage,
                    RsCode = rsCode,
                    ResultData = jsonText
                };
                result = res.ToJson();
            }
            dispatcherMessage.EndPointResponse = result;
        }
    }
}

