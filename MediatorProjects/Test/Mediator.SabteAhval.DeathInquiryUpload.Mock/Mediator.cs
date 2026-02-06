using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using System;

namespace Mediator.SabteAhval.DeathInquiryUpload.Mock
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            if (requestModel.index != 1 || requestModel.FileName  != "13981205" || requestModel.Data  != "MTM5ODEyMDUsMTM5ODEyMDU=")
            {
                var message = await requestManager.GetResultMessageByRsCode(0); 
                dispatcherMessage.EndPointResponse = new 
                {
                    Issuccess = false,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
               
            }else
            {
                dispatcherMessage.EndPointResponse = new
                {
                    Issuccess = true,
                    RsCode = 1,
                    Message = "عملیات با موفقیت انجام شد."
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;

            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            


        }
    }
}

