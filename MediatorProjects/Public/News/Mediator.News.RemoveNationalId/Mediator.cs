using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;


namespace Mediator.News.RemoveNationalId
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
            var idList = new StringBuilder();
            foreach (var item in requestItem.NationalIds)
                idList.Append($@"<nid>{item}</nid>");

            var requestData = $@"<userid>{newsUsername}</userid>
                                     <password>{newsPassword}</password>
                                     <action>RemoveNationalId</action>
                                     <body>
                                     {idList.ToString()}   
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
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
            var codeElement = xmlDoc.GetElementsByTagName("code");
            var resultCode = "";
            if (codeElement.Count > 0)
                resultCode = codeElement.Item(0).InnerText;

            var isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();
            if (isPure)
            {
                result = new
                {
                    Code = resultCode
                }.ToJson();
            }
            else
            {
                var rsCode = (resultCode == "ok" ? 1 : 0);
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                var res = new
                {
                    IsSuccess = rsCode == 1,
                    Message = message?.FaMessage,
                    RsCode = rsCode
                };
                result = res.ToJson();
            }
            dispatcherMessage.EndPointResponse = result;
        }
    }
}

