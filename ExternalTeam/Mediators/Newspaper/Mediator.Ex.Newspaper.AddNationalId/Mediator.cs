using Mediator.Ex.Newspaper.AddNationalId.Helpers;
using Mediator.Ex.Newspaper.AddNationalId.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Xml;

namespace Mediator.Ex.Newspaper.AddNationalId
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
                var inputRequest = requestContents.JsonDeserialize<InputRequest>();
                var idList = new StringBuilder();
                foreach (var item in inputRequest.NationalIds)
                    idList.Append($@"<nid>{item}</nid>");

                var requestData = $@"<userid>{newsUsername}</userid>
                                     <password>{newsPassword}</password>
                                     <action>AddNationalId</action>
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
                var result = dispatcherMessage.EndPointResponse;
                if (dispatcherMessage.StaticValues.TryGetValue("useSimulation", out var useSimulation) && !string.IsNullOrEmpty(useSimulation) && useSimulation.ToSafeBool())
                {
                    var res = new
                    {
                        IsSuccess = true,
                        Message = "عملیات با موفقیت انجام شد.",
                        RsCode = 1,
                    };
                    result = res.ToJson();

                    dispatcherMessage.EndPointResponse = result;
                    /*  result = @"<soap:Envelope xmlns:soap=""""http://www.w3.org/2003/05/soap-envelope"""" xmlns:tem=""""http://tempuri.org/"""">
      <soap:Body>
          <XmsRequestResponse xmlns=""http://tempuri.org/"""">
              <XmsRequestResult>&lt;response&gt;
  &lt;userid&gt;5&lt;/userid&gt;
  &lt;action&gt;AddNationalId&lt;/action&gt;
  &lt;code&gt;ok&lt;/code&gt;
  &lt;body&gt;&lt;/body&gt;
  &lt;response&gt;
  </XmsRequestResult>
          </XmsRequestResponse>
      </soap:Body>
  </soap:Envelope>";*/

                }
                else
                {
                    dispatcherMessage.EndPointResponse = result.Replace("&lt;", "<").Replace("&gt;", ">");
                    var xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
                    var codeElement = xmlDoc.GetElementsByTagName("code");
                    var resultCode = "";
                    if (codeElement.Count > 0)
                        resultCode = codeElement.Item(0).InnerText;


                    var rsCode = resultCode == "ok" ? 1 : 0;
                    var message = await requestManager.GetResultMessageByRsCode(rsCode);
                    var res = new
                    {
                        IsSuccess = rsCode == 1,
                        Message = message?.FaMessage,
                        RsCode = rsCode,
                    };
                    result = res.ToJson();

                    dispatcherMessage.EndPointResponse = result;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }

}

