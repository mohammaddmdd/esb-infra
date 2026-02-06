using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Mediator.News.GetNews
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

            if (string.IsNullOrEmpty(requestItem.NationalID) && string.IsNullOrEmpty(requestItem.Code))
            {
                throw new MediatorException("Input is invalid", 1038);
            }


            var requestData = $@"<userid>{newsUsername}</userid>
                                    <password>{newsPassword}</password>
                                    <action>GetNews</action>
                                    <body>
                                        <nid>{requestItem.NationalID}</nid>
                                        <code>{requestItem.Code}</code>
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
            var g = new
            {
                code = "1*****5731428",
                referenceNumber = "000108*********317769166",
                indicatorNumber = "14003041####9591000004",
                newsType = "ŲŖŲŗŪŪŲ±",
                newsStatus = "Ų§Ł†ŲŖŲ´Ų§Ų± ŪŲ§ŁŲŖŁ‡ Ų§Ł…Ų¶Ų§ Ų´ŲÆŁ‡",
                newspaperNumber = "22147",
                newsRegistrationDate = "2021-03-28t00:00:00",
                isSigned = "1",
                pdfFile = "22147/22147-000108317769166.pdf",
                newspaperDate = "2021-04-03t00:00:00",
                newspaperPersianDate = "1400/01/14",
                companyRegistrationNumber = "3407",
                companyNationalId = "14006***********905390",
                pageNumber = "82",
                recievedDate = "2021-03-28t14:11:04.273",
                cityType = "Ų´Ł‡Ų±Ų³ŲŖŲ§Ł†",
                companyCode = "164*****6053",
                newsTitle = "",
                companyName = "ŁŁŁ‡",
                footer = "",
                recievedPersianDate = "1400/01/08",
                isInvalid = "0",
                refNumberType = "Ų´",
                isColorful = "0",
                newsText = "",
                cityName = "Ų¬ŪŲ±ŁŲŖ",
                cityCode = "294",
                newsTypeCode = "2"
            };

            var res = new
            {
                IsSuccess = true,
                Message = "عملیات با موفقیت انجام شد.",
                RsCode = 1,
                ResultData = new { News = new[] { g } }
            };

            dispatcherMessage.EndPointResponse = res.ToJson();
            dispatcherMessage.FlowState = false;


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
                    ReferenceNumber = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "ReferenceNumber")?.Value,
                    IndikatorNumber = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "IndikatorNumber")?.Value,
                    NewsType = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsType")?.Value,
                    City = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "City")?.Value,
                    CityCode = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CityCode")?.Value,
                    NewsStatus = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsStatus")?.Value,
                    NewsPaperNo = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsPaperNo")?.Value,
                    PersianNDate = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "PersianNDate")?.Value,
                    NewsDate = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsDate")?.Value,
                    Signed = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "Signed")?.Value,
                    PicFile = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "PicFile")?.Value,
                    NPDate = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NPDate")?.Value,
                    CompanySabtNumber = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CompanySabtNumber")?.Value,
                    CompanyNationalID = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CompanyNationalID")?.Value,
                    NPPersianDate = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NPPersianDate")?.Value,
                    PageNumber = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "PageNumber")?.Value,
                    CreateDate = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CreateDate")?.Value,
                    CityType = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CityType")?.Value,
                    CompanyCode = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CompanyCode")?.Value,
                    NewsTitle = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsTitle")?.Value,
                    CompanyName = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CompanyName")?.Value,
                    CDate = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CDate")?.Value,
                    Batel = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "Batel")?.Value,
                    RefNumberType = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "RefNumberType")?.Value,
                    CityName = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CityName")?.Value,
                    NewsText = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsText")?.Value,
                    NewsTypeCode = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsTypeCode")?.Value,
                });
                response = new { News = newsArray };
            }

            bool isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();
            if (isPure)
                result = response?.ToJson();
            else
            {
                int rsCode = (resultCode == "ok" ? 1 : 0);
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                var res1 = new
                {
                    IsSuccess = (rsCode == 1),
                    Message = message?.FaMessage,
                    RsCode = rsCode,
                    ResultData = response
                };

                result = res1.ToJson();
            }
            dispatcherMessage.EndPointResponse = result;
        }
    }

}

