using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Pol.PolDebtorTransactionReport.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Pol.PolDebtorTransactionReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.ValidateRequest(dispatcherMessage.ApiOptions["PolDebtorMaxCountTrxReportRecord"].ToSafeInt());

                var outputRequest = OutputRequest.Create(
                    "polDebtorTransactionsReport",
                    dispatcherMessage.ApiOptions["CMSHttpUsername"],
                    dispatcherMessage.ApiOptions["CMSHttpPassword"],
                    inputRequest);

                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException me)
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
                var response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull", 1651);

                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

                var trxList = response?.Transactions?.PolDebtorTransactionReportServiceVO;

                if (message.RsCode == 1 && trxList != null)
                    dispatcherMessage.EndPointResponse = trxList.Any()
                                                        ? Result.CreateSuccess(message, trxList).ToJson()
                                                        : Result.CreateFailed(await requestManager.GetResultMessageByRsCode(1122)).ToJson();
                else
                {
                    message.FaMessage = !string.IsNullOrWhiteSpace(response.Message) ? response.Message : message.FaMessage;
                    dispatcherMessage.EndPointResponse = Result.CreateFailed(message).ToJson();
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
