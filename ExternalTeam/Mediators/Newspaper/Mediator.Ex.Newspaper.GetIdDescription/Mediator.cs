using Mediator.Ex.Newspaper.GetIdDescription.Models;
using Mediator.Ex.Newspaper.GetIdDescription.Models.SubModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using EsbResult = Mediator.Ex.Newspaper.GetIdDescription.Models.Result;


namespace Mediator.Ex.Newspaper.GetIdDescription
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var newsUsername = mediatorOptions["NewsUsername"];
            var newsPassword = mediatorOptions["NewsPassword"];

            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            var requestData = $@"<userid>{newsUsername}</userid>
                                     <password>{newsPassword}</password>
                                     <action>GetIdDescription</action>
                                     <body>
                                        <id>{inputRequest.Id}</id>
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
            dispatcherMessage.SecondaryBodyBytes = xmlBody.ConvertToBytes();
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse.Replace("&lt;", "<").Replace("&gt;", ">");
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
            var body = xmlDoc.GetElementsByTagName("body");
            var codeElement = xmlDoc.GetElementsByTagName("code");
            var resultCode = "";
            if (codeElement.Count > 0)
                resultCode = codeElement.Item(0).InnerText;

            var response = new List<DescriptionResponse>();
            if (body.Count > 0)
            {
                var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse)));
                var newsArrayXml = xmlElement.Descendants().Where(a => a.Name.LocalName.ToLower() == "r");

                var newsArray = newsArrayXml.Select(r => new DescriptionResponse
                {
                    Id = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "id")?.Value,
                    Fn = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "fn")?.Value,
                }).ToList();
                response = newsArray;
            }

            var rsCode = resultCode == "ok" ? 1 : 0;
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            var result = EsbResult.Create(message, response);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
        }
    }
}

