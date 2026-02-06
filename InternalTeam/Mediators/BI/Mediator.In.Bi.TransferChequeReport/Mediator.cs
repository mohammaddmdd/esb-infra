using Mediator.In.Bi.TransferChequeReport.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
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

namespace Mediator.In.Bi.TransferChequeReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.EndPointModel.EndPointUri = string.Format(dispatcherMessage.EndPointModel.EndPointUri, dispatcherMessage.ApiOptions["TransferChequeReportKey"]);
                dispatcherMessage.EndPointModel.QueryStrings = GenerateQueryString(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    if (responseModel.Report.Any())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel.Report);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        #region Private Methods
        private Dictionary<string, string> GenerateQueryString(RequestModel requestModel)
        {
            var queryString = new Dictionary<string, string>
            {
                {"depositNumber_v", requestModel.DepositNumber}
            };

            if (!string.IsNullOrEmpty(requestModel.AmountFrom))
                queryString.Add("chequeAmountFrom_v", requestModel.AmountFrom);

            if (!string.IsNullOrEmpty(requestModel.AmountTo))
                queryString.Add("chequeAmountTo_v", requestModel.AmountTo);

            if (!string.IsNullOrEmpty(requestModel.ChequeDateFrom))
                queryString.Add("chequeDateFrom_v", requestModel.ChequeDateFrom);

            if (!string.IsNullOrEmpty(requestModel.ChequeDateTo))
                queryString.Add("chequeDateTo_v", requestModel.ChequeDateTo);

            if (!string.IsNullOrEmpty(requestModel.DepositDateFrom))
                queryString.Add("chequeDepositDateFrom_v", requestModel.DepositDateFrom);

            if (!string.IsNullOrEmpty(requestModel.DepositDateTo))
                queryString.Add("chequeDepositDateTo_v", requestModel.DepositDateTo);

            if (!string.IsNullOrEmpty(requestModel.SayadId))
                queryString.Add("sayadSerialNumber_v", requestModel.SayadId);

            if (!string.IsNullOrEmpty(requestModel.ChequeState))
                queryString.Add("chequeStateId_v", requestModel.ChequeState);

            if (!string.IsNullOrEmpty(requestModel.ChequeNumber))
                queryString.Add("chequeNumber_v", requestModel.ChequeNumber);

            if (!string.IsNullOrEmpty(requestModel.OwnerBankCode))
                queryString.Add("ownerBankCode_v", requestModel.OwnerBankCode);

            if (!string.IsNullOrEmpty(requestModel.OwnerBranchCode))
                queryString.Add("ownerBranchCode_v", requestModel.OwnerBranchCode);

            if (!string.IsNullOrEmpty(requestModel.SettlementDate))
                queryString.Add("settlement_Date_v", requestModel.SettlementDate);

            return queryString;
        }
        #endregion
    }
}
