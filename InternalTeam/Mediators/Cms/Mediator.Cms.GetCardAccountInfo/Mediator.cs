using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;


namespace Mediator.Cms.GetCardAccountInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CMSHttpUsername"];
            var password = mediatorOptions["CMSHttpPassword"];

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                {"serviceName","getCardAccountDetailInfo"},
                {"userName", username},
                {"password",password},
                {"cardPAN", request.CardNumber},
            };

            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "application/json";

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string responseResult;
            try
            {
                var cmsResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();

                var message = await requestManager.GetMessageWithCmsResponse(cmsResponse.RsCode, cmsResponse.InputData);

                if (message.RsCode == 1)
                {
                    responseResult = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new ResultData
                        {
                            CreditLimit = double.Parse(cmsResponse.CreditLimit, CultureInfo.InvariantCulture),
                            CreditBalance = double.Parse(cmsResponse.OpenToBuy, CultureInfo.InvariantCulture),
                            ExpireDate = cmsResponse.ExpireDate,
                            MainDebitAmt = double.Parse(cmsResponse.MainDebitAmt, CultureInfo.InvariantCulture),
                            Wage = double.Parse(cmsResponse.FeeDebitAmt, CultureInfo.InvariantCulture),
                            InterestDebitAmt = double.Parse(cmsResponse.InterestDebitAmt, CultureInfo.InvariantCulture),
                            SuspendDebitAmt = double.Parse(cmsResponse.SuspendDebitAmt, CultureInfo.InvariantCulture),
                            TotalDebitAmt = double.Parse(cmsResponse.TotalDebitAmt, CultureInfo.InvariantCulture),
                            MainFacilityAmt = string.IsNullOrEmpty(cmsResponse.MainFacilityAmt) ? (double?)null : double.Parse(cmsResponse.MainFacilityAmt, CultureInfo.InvariantCulture),
                            InterestFacilityAmt = string.IsNullOrEmpty(cmsResponse.InterestFacilityAmt) ? (double?)null : double.Parse(cmsResponse.InterestFacilityAmt, CultureInfo.InvariantCulture),
                            SurchargeFacilityAmt = string.IsNullOrEmpty(cmsResponse.SurchargeFacilityAmt) ? (double?)null : double.Parse(cmsResponse.SurchargeFacilityAmt, CultureInfo.InvariantCulture),
                            TotalFacilityAmt = string.IsNullOrEmpty(cmsResponse.TotalFacilityAmt) ? (double?)null : double.Parse(cmsResponse.TotalFacilityAmt, CultureInfo.InvariantCulture),
                            DiscountAmount = string.IsNullOrEmpty(cmsResponse.DiscountAmount) ? (double?)null : double.Parse(cmsResponse.DiscountAmount, CultureInfo.InvariantCulture),
                            TotalPayableAmt = string.IsNullOrEmpty(cmsResponse.TotalPayableAmount) ? (double?)null : double.Parse(cmsResponse.TotalPayableAmount, CultureInfo.InvariantCulture),
                            TotalPayableAmtWithoutDiscount = string.IsNullOrEmpty(cmsResponse.TotalPayableAmountWithoutDiscount) ? (double?)null : double.Parse(cmsResponse.TotalPayableAmountWithoutDiscount, CultureInfo.InvariantCulture),
                            OverdueDebts = string.IsNullOrEmpty(cmsResponse.LastStatementTotalDebitAndTotalInstallmentAmt) ? (double?)null : double.Parse(cmsResponse.LastStatementTotalDebitAndTotalInstallmentAmt, CultureInfo.InvariantCulture),
                            OverdueDebtsUntilFutureBill = string.IsNullOrEmpty(cmsResponse.NextStatementTotalDebitAndTotalInstallmentAmt) ? (double?)null : double.Parse(cmsResponse.NextStatementTotalDebitAndTotalInstallmentAmt, CultureInfo.InvariantCulture)
                        }
                    }.ToJson();

                }
                else if (message.RsCode == 1773)
                {
                    responseResult = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        cmsResponse.Message,
                    }.ToJson();
                }
                else
                {
                    responseResult = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage,
                    }.ToJson();
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                responseResult = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage,
                }.ToJson();
            }
            dispatcherMessage.EndPointResponse = responseResult;
            dispatcherMessage.ContentType = "application/json";

        }
    }
}
