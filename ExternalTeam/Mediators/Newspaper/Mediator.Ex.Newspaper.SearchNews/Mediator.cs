using Mediator.Ex.Newspaper.SearchNews.Helpers;
using Mediator.Ex.Newspaper.SearchNews.Models;
using Mediator.Ex.Newspaper.SearchNews.Models.SubModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Xml;
using System.Xml.Linq;

//ESBEX-3773
namespace Mediator.Ex.Newspaper.SearchNews
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {                
                var newsUsername = CommonHelper.GetConfig(dispatcherMessage, "NewsUsername");
                var newsPassword = CommonHelper.GetConfig(dispatcherMessage, "NewsPassword");
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<InputRequest>();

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
                                                <from>{requestItem.DateFrom}</from>
                                                <end>{requestItem.DateEnd}</end>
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
            try
            {
                if (dispatcherMessage.StaticValues.TryGetValue("useSimulation", out var useSimulation) && !string.IsNullOrEmpty(useSimulation) && useSimulation.ToSafeBool())
                {
                    var newsResponse = new NewsResponse
                    {
                        Code = "5",
                        NewsType = "خبر داخلی",
                        CompanyNationalID = "1234567890",
                        NewsTypeCode = "1",
                        NPPersianDate = "1404/05/05"
                    }
;

                    var message = await requestManager.GetResultMessageByRsCode(1);
                    var result = Result.Create(message, new List<NewsResponse> { newsResponse });

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("SearchNewsResponseIsNull", 0);

                    dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse.Replace("&lt;", "<").Replace("&gt;", ">");


                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
                    var body = xmlDoc.GetElementsByTagName("body");//("response");
                    var codeElement = xmlDoc.GetElementsByTagName("code");
                    var resultCode = "";
                    if (codeElement.Count > 0)
                        resultCode = codeElement.Item(0).InnerText;



                    var response = new List<NewsResponse>();
                    if (body.Count > 0)
                    {
                        var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse)));

                        var newsArrayXml = xmlElement.Descendants().Where(a => a.Name.LocalName.ToLower() == "news");

                        var newsArray = newsArrayXml.Select(r => new NewsResponse
                        {
                            Code = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "Code")?.Value,
                            NewsType = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsType")?.Value,
                            CompanyNationalID = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "CompanyNationalID")?.Value,
                            NPPersianDate = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NPPersianDate")?.Value,
                            NewsTypeCode = r.Descendants().FirstOrDefault(a => a.Name.LocalName == "NewsTypeCode")?.Value,
                        });
                        response.AddRange(newsArray.ToList());
                    }


                    var rsCode = resultCode == "ok" ? 1 : 0;
                    var message = await requestManager.GetResultMessageByRsCode(rsCode);

                    var result = Result.Create(message, response);

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = "application/json";
                }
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
    }
}

