using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Xml.Linq;
using System.IO;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Cms.CustomerInformationMatching
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

            if (string.IsNullOrEmpty(request.MobileNumber) && string.IsNullOrEmpty(request.NationalId) &&
                string.IsNullOrEmpty(request.DepositNumber))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                throw new MediatorException(message.FaMessage, message.RsCode);
            }


            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CMSHttpUsername"];
            var password = mediatorOptions["CMSHttpPassword"];
            //username = "99990010";
            //dispatcherMessage.EndPointModel.EndPointUri = "http://10.20.12.35:8080/CMS/services";
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
                {
                   {"serviceName","cardInfoConformanceCheck"},
                   {"userName", username},
                   {"password",password},
                   { "cardPAN", request.CardNumber },
                   { "nationalId", request.NationalId },
                   { "mobileNumber", request.MobileNumber },
                   { "depositNumber", request.DepositNumber },
                };


            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "text/plain";

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var response = dispatcherMessage.EndPointResponse;

            ResponseVO model = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>();

            if (model.RsCode.ToLower() == "success")
            {
                var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                }.ToJson();

            }
            else
            {
                Message message;
                if (model.RsCode.ToLower() == "InvalidInputData".ToLower())
                    message = await requestManager.GetResultMessageByRsCode(1066);
                else
                    if (model.RsCode.ToLower() == "CardInfoNotConfirmed".ToLower())
                    message = await requestManager.GetResultMessageByRsCode(1736);
                else
                    if (model.RsCode.ToLower() == "SecurityException".ToLower())
                    message = await requestManager.GetResultMessageByRsCode(1028);
                else
                    message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToJson();
            }

        }

    }
}
