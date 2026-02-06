using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Nix.TosanSabteAhval.DeathInquiryUpload.Models;
using Mediator.Ex.Nix.TosanSabteAhval.DeathInquiryUpload.Helpers;

namespace Mediator.Ex.Nix.TosanSabteAhval.DeathInquiryUpload
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            var sabteAhvalDeathUserName = CommonHelper.GetConfig(dispatcherMessage, "SabteAhvalDeathUserName");
            var sabteAhvalDeathPassword = CommonHelper.GetConfig(dispatcherMessage, "SabteAhvalDeathPassword");

            var outputRequest = OutputRequest.Create(inputRequest, sabteAhvalDeathUserName, sabteAhvalDeathPassword);

            var hasAuthorization = dispatcherMessage.RequestHeaders.Any(q => q.Key == "Authorization");
            if (!hasAuthorization)
            {
                var authUsername = CommonHelper.GetConfig(dispatcherMessage, "SabteAhvalDeathAuthUserName");
                var authPassword = CommonHelper.GetConfig(dispatcherMessage, "SabteAhvalDeathAuthPassword");
                var auth = $"{authUsername}:{authPassword}";
                var authHeader = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(auth));
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { authHeader });
            }

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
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
