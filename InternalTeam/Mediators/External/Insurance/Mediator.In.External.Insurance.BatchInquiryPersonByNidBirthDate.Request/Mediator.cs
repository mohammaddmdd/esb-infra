using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.In.External.Insurance.BatchInquiryPersonByNidBirthDate.Request.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.In.External.Insurance.BatchInquiryPersonByNidBirthDate.Request
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var PersonByNidBirthDateList = new List<InquiryPersonByNidBirthDateRequestModel>();

                if (requestModel.Driver != null 
                    && !string.IsNullOrEmpty(requestModel.Driver.NationalCode)
                    && !string.IsNullOrEmpty(requestModel?.Driver.BirthDate))
                    PersonByNidBirthDateList.Add(new InquiryPersonByNidBirthDateRequestModel { NationalId = requestModel?.Driver?.NationalCode, BirthDate = requestModel?.Driver?.BirthDate?.Substring(0, 10)?.Replace("/", "") });
                
                if (requestModel.Contarct != null 
                    && !string.IsNullOrEmpty(requestModel.Contarct.NationalCode)
                    && !string.IsNullOrEmpty(requestModel?.Contarct.BirthDate))
                    PersonByNidBirthDateList.Add(new InquiryPersonByNidBirthDateRequestModel { NationalId = requestModel?.Contarct?.NationalCode, BirthDate = requestModel?.Contarct?.BirthDate?.Substring(0, 10)?.Replace("/", "") });

                dispatcherMessage.SecondaryBodyBytes = PersonByNidBirthDateList.ToJson().ConvertToBytes();
                if (dispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"))
                    dispatcherMessage.RequestHeaders.Remove("SOAPAction");

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                await SignRequest(dispatcherMessage, requestManager);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        private static async Task SignRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var apiKey = dispatcherMessage.ApiOptions["EsbProxyApiKey"];

            var headers = await requestManager.EsbSignRequest(
                new Uri(dispatcherMessage.GetEndPoint()),
                dispatcherMessage.SecondaryBodyBytes,
                apiKey
            );

            foreach (var header in headers)
            {
                if (!dispatcherMessage.RequestHeaders.ContainsKey(header.Key))
                    dispatcherMessage.RequestHeaders.Add(header.Key, header.Value);
                else
                    dispatcherMessage.RequestHeaders[header.Key] = header.Value;
            }

            if (!dispatcherMessage.RequestHeaders.ContainsKey("RequestGUID"))
                dispatcherMessage.RequestHeaders.Add("RequestGUID", new[] { dispatcherMessage.RequestId });
            else
                dispatcherMessage.RequestHeaders["RequestGUID"] = new[] { dispatcherMessage.RequestId };
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponceModel>();
                    if (serializeResult != null && serializeResult.IsSuccess && serializeResult.ResultData != null && serializeResult.ResultData.All(x => x.IsSuccess))
                    {
                        dispatcherMessage.SetExtraValue("BatchInquiryPersonByNidBirthDate", serializeResult.ToJson());
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.FlowState = false;
                    return;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}



