using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace Mediator.News.Request
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            var newsUsername = mediatorOptions["NewsUsername"];
            var newsPassword = mediatorOptions["NewsPassword"];
            var stream = new MemoryStream(dispatcherMessage.BodyBytes);
            var xmlElement = XElement.Load(stream);
            xmlElement.SetElementValue("userid", newsUsername);
            xmlElement.SetElementValue("password", newsPassword);
            var requestData = xmlElement.InnerXML();
            //var newStream = new MemoryStream();
            //xmlElement.Save(newStream);                               
            //var requestData0 = Encoding.UTF8.GetString(newStream.ToArray());
            //var requestData3 = Convert.ToString(newStream.ToArray());                
            //requestData = requestData.Replace($@"<?xml version=""1.0"" encoding=""utf-8""?>", "").Replace("<request>", "").Replace("</request>", "");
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
        }
    }
    public static class XElementExtension
    {
        public static string InnerXML(this XElement el)
        {
            var reader = el.CreateReader();
            reader.MoveToContent();
            return reader.ReadInnerXml();
        }
    }
}
