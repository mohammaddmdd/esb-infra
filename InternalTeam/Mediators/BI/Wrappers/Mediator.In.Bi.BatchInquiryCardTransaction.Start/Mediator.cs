using Mediator.In.Bi.BatchInquiryCardTransaction.Start.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Bi.BatchInquiryCardTransaction.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var getCustomerCardsListResponse = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}").JsonDeserialize<ResponseModel>();

                if (getCustomerCardsListResponse == null || getCustomerCardsListResponse.ResultData == null || !getCustomerCardsListResponse.ResultData.Any() || !getCustomerCardsListResponse.ResultData.Any(item => item.CardType == "4"))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.DeadCustomerDepositInfo.End");
                }
                else
                {
                    dynamic globalInputBody = JObject.Parse(dispatcherMessage.GlobalInputBody);
                    var outputRequestModel = getCustomerCardsListResponse.ResultData
                        .Where(item => item.CardType == "4")
                        .ToList()
                        .Select(item => new OutputRequestModel
                        {
                            FromDate = globalInputBody.Date,
                            ToDate = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd"),
                            CardNumber = item.CardNumber
                        })
                        .ToList();

                    dispatcherMessage.SecondaryBodyBytes = outputRequestModel.ToJson().ConvertToBytes();
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.CORE.DEADCUSTOMERDEPOSITINFO.END", dispatcherMessage.EndPointResponse);
        }
    }
}
