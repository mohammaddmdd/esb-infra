using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Linq; 

namespace Mediator.SabteAhval.DeathInquiryUpload
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();


            var request = $@"<Envelope xmlns='http://schemas.xmlsoap.org/soap/envelope/'>
                    <Body>
                    <upload xmlns='http://web'>
                    <string>{dispatcherMessage.ApiOptions["SabteAhvalDeathUserName"]}</string>
                    <string0>{dispatcherMessage.ApiOptions["SabteAhvalDeathPassword"]}</string0>
                    <transferInfo>
                    <filename>{requestModel.FileName}</filename>
                    <index>{requestModel.index}</index>
                    <data>{requestModel.Data}</data>
                    <errMsg/>
                    </transferInfo>
                    </upload>
                    </Body>
                    </Envelope>";

            var hasAuthorization = dispatcherMessage.RequestHeaders.Any(q => q.Key == "Authorization"); 
            if (!hasAuthorization)
            {
                var authUsername = dispatcherMessage.ApiOptions["SabteAhvalDeathAuthUserName"];
                var authPassword = dispatcherMessage.ApiOptions["SabteAhvalDeathAuthPassword"];
                var auth = $"{authUsername}:{authPassword}";
                var authHeader = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(auth));
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { authHeader });
            }


            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(request);
            dispatcherMessage.ContentType = "text/xml";
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {


                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                if (string.IsNullOrEmpty(response.Body.uploadResponse.result))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = new ResultResponse
                    {
                        Issuccess = true,
                        RsCode = message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = new ResultResponse
                    {
                        Issuccess = false,
                        RsCode = message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                    dispatcherMessage.ContentType = "application/json";
                }
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = new ResultResponse
                {
                    Issuccess = false,
                    RsCode = message.RsCode,
                    Message = message.FaMessage
                }.ToJson();


            }

        }
    }
}
