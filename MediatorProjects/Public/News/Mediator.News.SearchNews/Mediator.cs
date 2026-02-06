using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Mediator.News.SearchNews
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var newsUsername = mediatorOptions["NewsUsername"];
                var newsPassword = mediatorOptions["NewsPassword"];
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<Request>();

                if (string.IsNullOrEmpty(requestItem.CompanyNationalID) && string.IsNullOrEmpty(requestItem.CompanySabtNumber) &&
                    string.IsNullOrEmpty(requestItem.NationalID) && string.IsNullOrEmpty(requestItem.Zipcode))
                {
                    throw new MediatorException("Input is invalid", 1038);
                }


                var requestData = $@"<userid>{newsUsername}</userid>
                                    <password>{newsPassword}</password>
                                    <action>SearchNews</action>
                                    <body>
                                        <CompanyNationalID>{requestItem.CompanyNationalID}</CompanyNationalID>
                                        <CompanySabtNumber>{requestItem.CompanySabtNumber}</CompanySabtNumber>
                                        <NationalID>{requestItem.NationalID}</NationalID>
                                        <Zipcode>{requestItem.Zipcode}</Zipcode>
                                        <date>
                                                <from>{requestItem.Date.From}</from>
                                                <end>{requestItem.Date.End}</end>
                                        </date>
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
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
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



            object response = null;
            if (body.Count > 0)
            {
                var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse)));

                var newsArrayXml = xmlElement.Descendants().Where(a => a.Name.LocalName.ToLower() == "news");

                var newsArray = newsArrayXml.Select(r => new
                {
                    Code = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "Code")?.Value,
                    NewsType = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsType")?.Value,
                    CompanyNationalID = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CompanyNationalID")?.Value,
                    NPPersianDate = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NPPersianDate")?.Value,
                    NewsTypeCode = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsTypeCode")?.Value,
                });
                response = new { News = newsArray };
            }

            bool isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();
            if (isPure)
            {
                result = response.ToJson();
            }
            else
            {
                //string jsonText01 = JsonConvert.SerializeXmlNode(xmlDoc);
                //string jsonText02 = JsonConvert.SerializeXmlNode(result1.Item(0));
                // string jsonText = JsonConvert.SerializeObject(response);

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
                    ResultData = response
                };
                result = res.ToJson();
            }



            //XmlNodeList response = null;
            //if (body.Count > 0)
            //    response = body.Item(0).ChildNodes;


            //bool isPure = false;
            //if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
            //    isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();
            //if (isPure)
            //{
            //    result = response.ToJson();
            //}
            //else
            //{
            //    //string jsonText01 = JsonConvert.SerializeXmlNode(xmlDoc);
            //    //string jsonText02 = JsonConvert.SerializeXmlNode(result1.Item(0));
            //    string jsonText = JsonConvert.SerializeObject(response);

            //    //var stream = new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse));
            //    //var xmlElement = XElement.Load(stream);
            //    //var response0 = xmlElement.GetXmlPropValue("XmsRequestResult");

            //    int rsCode = (resultCode == "ok" ? 1 : 0);
            //    var message = await requestManager.GetResultMessageByRsCode(rsCode);
            //    var res = new
            //    {
            //        IsSuccess = (rsCode == 1),
            //        Message = message?.FaMessage,
            //        RsCode = rsCode,
            //        ResultData = jsonText
            //    };
            //    result = res.ToJson();
            //}


            dispatcherMessage.EndPointResponse = result;

        }
    }

}

