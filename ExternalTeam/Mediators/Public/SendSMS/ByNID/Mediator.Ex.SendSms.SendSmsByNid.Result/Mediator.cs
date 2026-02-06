using Mediator.Ex.SendSms.SendSmsByNid.Result.Models;
using Mediator.Ex.SendSms.SendSmsByNid.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Ex.SendSms.SendSmsByNid.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var failedRsCode = (int)RsCodes.FAILED;

                var queueResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB")?.JsonDeserialize<QueueResponse>();

                if (queueResponse == null)
                    throw new MediatorException("ResponseIsNull", failedRsCode);


                if (queueResponse.StatusCode != (int)HttpStatusCode.OK)
                    throw new MediatorException("QueueCallStatusIsFalied", failedRsCode);

                var responseBody = queueResponse.Body?.JsonDeserialize<SearchCustomerSuccessResponseBody>();

                if (!responseBody.IsSuccess)
                    throw new MediatorException("CustomerSearchIsFailed", failedRsCode);

                if (responseBody.ResultData == null || !responseBody.ResultData.Any())
                    throw new MediatorException("ResultDataIsNull", failedRsCode);

                var whiteList = new List<string>();
                var smsTypes = new List<string>();
                var mobileNumbers = new List<string>();
                var smsType = dispatcherMessage.GetExtraValue<string>(SendSMSByIdConst.OrderSmsTypeKey);
                foreach (var item in responseBody.ResultData)
                {
                    if (item.IsSuccess && item.RsCode == (int)RsCodes.SUCCESS)
                    {
                        var cellPhone = item.ResultData.CellPhoneNumber;
                        mobileNumbers.Add(cellPhone);
                        smsTypes.Add(smsType);
                        whiteList.Add(cellPhone);
                    }
                }

                if (mobileNumbers == null || !mobileNumbers.Any())
                    throw new MediatorException("MobileNumbersIsNull", failedRsCode);

                dispatcherMessage.ApiOptions.Add(SendSMSByIdConst.PodChatWhiteListIdentityKey, string.Join(',', whiteList));
                dispatcherMessage.ApiOptions.Add(SendSMSByIdConst.PodChatWhiteListSmsTypeKey, string.Join(',', smsTypes));
                var sendSmsByNidMessage = dispatcherMessage.GetExtraValue<string>(SendSMSByIdConst.OrderMessageKey);
                var sendSmsByQueueRequest = SendSmsByQueueRequest.Set(sendSmsByNidMessage, smsType, mobileNumbers);
                if (sendSmsByQueueRequest == null)
                    throw new MediatorException("SendSmsByQueueRequestIsNull", failedRsCode);

                dispatcherMessage.BodyBytes = sendSmsByQueueRequest.ToJson().ConvertToBytes();
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodes.FAILED);
            }
        }
    }
}
