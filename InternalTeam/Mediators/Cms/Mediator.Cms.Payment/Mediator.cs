using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json.Linq;
using System.Linq;

namespace Mediator.Cms.Payment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString();
                var model = request.JsonDeserialize<Request>();
                var mediatorOptions = dispatcherMessage.ApiOptions;

                int _rsCode;
                if (IsBadRequest(model, request, out _rsCode))
                {
                    var message = await requestManager.GetResultMessageByRsCode(_rsCode);
                    throw new MediatorException(message.FaMessage, message.RsCode);
                }

                if (string.IsNullOrEmpty(model.RefNumber))
                {
                    dispatcherMessage.EndPointResponse = SetResponse(0, "شماره مرجع معتبر نیست", null);
                    return;
                }

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                       {"serviceName","paymentV2"},
                       {"userName", mediatorOptions["CMSHttpUsername"]},
                       {"password",mediatorOptions["CMSHttpPassword"]},
                       {"cardPAN", model.CardPAN},
                       {"amount", model.Amount.ToSafeString()},
                       {"depositNumber", model.DepositNumber},
                       {"refNumber", model.RefNumber}
                };

                if(!string.IsNullOrEmpty(model.EffectiveDate))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("effectiveDate", model.EffectiveDate);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardAccountDetailInfoResponseVO>();
                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);

                var showCMSMessage = ((responseModel.RsCode == "InvalidInputData") &&
                                      (responseModel.InputData == "GreatAmount" || responseModel.InputData == "ReferenceNumber" || responseModel.InputData == "General"))
                                      ||
                                      (responseModel.RsCode == "BusinessException" && responseModel.InputData == "General");
                if ((message.RsCode == 0) || showCMSMessage)
                {
                    message.FaMessage = !string.IsNullOrEmpty(responseModel.Message) ? responseModel.Message : message.FaMessage;
                    message.RsCode = showCMSMessage ? 0 : message.RsCode;
                }

                dispatcherMessage.EndPointResponse = SetResponse(message.RsCode, message.FaMessage, responseModel);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string SetResponse(int rsCode, string responseMessage, CardAccountDetailInfoResponseVO model)
        {

            if (rsCode == 1)
                return new
                {
                    IsSuccess = true,
                    RsCode = rsCode,
                    Message = responseMessage,
                    ResultData = new
                    {
                        CreditLimit = model.CreditLimit.DoubleToNonExponential(),
                        OpenToBuy = model.OpenToBuy.DoubleToNonExponential(),
                        model.ExpireDate,
                        MainDebitAmt = model.MainDebitAmt.DoubleToNonExponential(),
                        FeeDebitAmt = model.FeeDebitAmt.DoubleToNonExponential(),
                        InterestDebitAmt = model.InterestDebitAmt.DoubleToNonExponential(),
                        SuspendDebitAmt = model.SuspendDebitAmt.DoubleToNonExponential(),
                        TotalDebitAmt = model.TotalDebitAmt.DoubleToNonExponential(),
                        MainFacilityAmt = model.MainFacilityAmt.DoubleToNonExponential(),
                        InterestFacilityAmt = model.InterestFacilityAmt.DoubleToNonExponential(),
                        SurchargeFacilityAmt = model.SurchargeFacilityAmt.DoubleToNonExponential(),
                        TotalFacilityAmt = model.TotalFacilityAmt.DoubleToNonExponential(),
                        DiscountAmount = model.DiscountAmount.DoubleToNonExponential(),
                        TotalPayableAmount = model.TotalPayableAmount.DoubleToNonExponential(),
                        TotalPayableAmountWithoutDiscount = model.TotalPayableAmountWithoutDiscount.DoubleToNonExponential(),
                        LastStatementTotalDebitAndTotalInstallmentAmt = model.LastStatementTotalDebitAndTotalInstallmentAmt.DoubleToNonExponential(),
                        NextStatementTotalDebitAndTotalInstallmentAmt = model.NextStatementTotalDebitAndTotalInstallmentAmt.DoubleToNonExponential(),
                        UsedAmount = model.UsedAmount.DoubleToNonExponential(),
                        CardState = model.CardState,
                        CardStateCaption = model.CardStateCaption,
                        CardAccountState = model.CardAccountState,
                        CardAccountStateCaption = model.CardAccountStateCaption,
                        CardAccountPaymentDetailService = new {
                            PrevSurchargeAndLtInterest = model.CardAccountPaymentDetailService?.PrevSurchargeAndLtInterest?.DoubleToNonExponential(),
                            OldFee = model.CardAccountPaymentDetailService?.OldFee?.DoubleToNonExponential(),
                            OldInterest = model.CardAccountPaymentDetailService?.OldInterest?.DoubleToNonExponential(),
                            DueInterest = model.CardAccountPaymentDetailService?.DueInterest?.DoubleToNonExponential(),
                            OldCredit = model.CardAccountPaymentDetailService?.OldCredit?.DoubleToNonExponential(),
                            CurrentSurchargeAndLateInterest = model.CardAccountPaymentDetailService?.CurrentSurchargeAndLateInterest?.DoubleToNonExponential(),
                            CurrentFee = model.CardAccountPaymentDetailService?.CurrentFee?.DoubleToNonExponential(),
                            CurrentInterest = model.CardAccountPaymentDetailService?.CurrentInterest?.DoubleToNonExponential(),
                            CurrentCredit = model.CardAccountPaymentDetailService?.CurrentCredit?.DoubleToNonExponential(),
                            InstallmentAfterDueDate = model.CardAccountPaymentDetailService?.InstallmentAfterDueDate?.DoubleToNonExponential(),
                            InstallmentBeforeDueDate = model.CardAccountPaymentDetailService?.InstallmentBeforeDueDate?.DoubleToNonExponential(),
                            BeforeDueDateInterest = model.CardAccountPaymentDetailService?.BeforeDueDateInterest?.DoubleToNonExponential(),
                            MinimumPayment = model.CardAccountPaymentDetailService?.MinimumPayment?.DoubleToNonExponential(),
                        },
                        TotalPaymentAmt = model.TotalPaymentAmt?.DoubleToNonExponential(),
                        CreditMainDebitPaymentAmt = model.CreditMainDebitPaymentAmt?.DoubleToNonExponential(),
                        CreditInterestPaymentAmt = model.CreditInterestPaymentAmt?.DoubleToNonExponential(),
                        CreditFeePaymentAmt = model.CreditFeePaymentAmt?.DoubleToNonExponential(),
                        CreditLateInterestPaymentAmt = model.CreditLateInterestPaymentAmt?.DoubleToNonExponential(),
                        CreditSurchargePaymentAmt = model.CreditSurchargePaymentAmt?.DoubleToNonExponential(),
                        TotalFacilityPaymentAmt = model.TotalFacilityPaymentAmt?.DoubleToNonExponential(),
                        FacilityPaymentAmt = model.MainFacilityPaymentAmt?.DoubleToNonExponential(),
                        InterestFacilityPaymentAmt = model.InterestFacilityPaymentAmt?.DoubleToNonExponential(),
                        SurchargeFacilityPaymentAmt = model.SurchargeFacilityPaymentAmt?.DoubleToNonExponential(),
                        DiscountAmt = model.DiscountAmt?.DoubleToNonExponential(),
                        ExtraPaymentAmt = model.ExtraPaymentAmt?.DoubleToNonExponential(),

                    }
                }.ToJson();
            else
                return new
                {
                    IsSuccess = false,
                    RsCode = rsCode,
                    Message = responseMessage
                }.ToJson();
        }

        private bool IsBadRequest(Request model, string request, out int rsCode)
        {
            rsCode = 1038;
            var properties = JObject.Parse(request).Properties();
            if (properties.SingleOrDefault(x => x.Name == "Amount") == null)
            {
                rsCode = 1685;
                return true;
            }

            if (string.IsNullOrEmpty(model.DepositNumber))
            {
                rsCode = 1079;
                return true;
            }
            return false;

        }

    }
}
