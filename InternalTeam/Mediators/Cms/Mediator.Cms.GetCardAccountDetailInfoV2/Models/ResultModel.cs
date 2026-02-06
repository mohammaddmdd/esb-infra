using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Cms.GetCardAccountDetailInfoV2.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, CardAccountDetailInfoResponseVo responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        public string CardPAN { get; set; }

        public string MacnaCode { get; set; }

        public string DepositNumber { get; set; }

        public string BranchCode { get; set; }

        public string CreditLimit { get; set; }

        public string OpenToBuy { get; set; }

        public string MainDebitAmt { get; set; }

        public string FeeDebitAmt { get; set; }

        public string InterestDebitAmt { get; set; }

        public string SuspendDebitAmt { get; set; }

        public string TotalDebitAmt { get; set; }

        public string ExpireDate { get; set; }

        public string UsedAmount { get; set; }

        public string CardState { get; set; }

        public string CardStateCaption { get; set; }

        public string CardAccountState { get; set; }

        public string CardAccountStateCaption { get; set; }

        public string MainFacilityAmt { get; set; }

        public string InterestFacilityAmt { get; set; }

        public string SurchargeFacilityAmt { get; set; }

        public string TotalFacilityAmt { get; set; }

        public string DiscountAmount { get; set; }

        public string TotalPayableAmount { get; set; }

        public string TotalPayableAmountWithoutDiscount { get; set; }

        public string LastStatementTotalDebitAndTotalInstallmentAmt { get; set; }

        public string NextStatementTotalDebitAndTotalInstallmentAmt { get; set; }

        public List<FacilityAccountDetailList> FacilityAccountDetailList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<CardAccountPaymentDetailServiceVO> CardAccountPaymentDetailService { get; set; }

        public static Result Set(CardAccountDetailInfoResponseVo responseModel)
        {
            return responseModel == null
                ? null
                : new Result
                {
                    CardPAN = responseModel.CardPAN,
                    MacnaCode = responseModel.MacnaCode,
                    DepositNumber = responseModel.DepositNumber,
                    BranchCode = responseModel.BranchCode,
                    CreditLimit = responseModel.CreditLimit,
                    OpenToBuy = responseModel.OpenToBuy,
                    MainDebitAmt = responseModel.MainDebitAmt,
                    FeeDebitAmt = responseModel.FeeDebitAmt,
                    InterestDebitAmt = responseModel.InterestDebitAmt,
                    SuspendDebitAmt = responseModel.SuspendDebitAmt,
                    TotalDebitAmt = responseModel.TotalDebitAmt,
                    ExpireDate = responseModel.ExpireDate,
                    MainFacilityAmt = responseModel.MainFacilityAmt,
                    InterestFacilityAmt = responseModel.InterestFacilityAmt,
                    SurchargeFacilityAmt = responseModel.SurchargeFacilityAmt,
                    TotalFacilityAmt = responseModel.TotalFacilityAmt,
                    DiscountAmount = responseModel.DiscountAmount,
                    TotalPayableAmount = responseModel.TotalPayableAmount,
                    TotalPayableAmountWithoutDiscount = responseModel.TotalPayableAmountWithoutDiscount,
                    LastStatementTotalDebitAndTotalInstallmentAmt = responseModel.LastStatementTotalDebitAndTotalInstallmentAmt,
                    NextStatementTotalDebitAndTotalInstallmentAmt = responseModel.NextStatementTotalDebitAndTotalInstallmentAmt,
                    UsedAmount = responseModel.UsedAmount,
                    CardState = responseModel.CardState,
                    CardAccountState = responseModel.CardAccountState,
                    CardAccountStateCaption = responseModel.CardAccountStateCaption,
                    FacilityAccountDetailList = responseModel.FacilityAccountDetailList,
                    CardStateCaption = responseModel.CardStateCaption,
                    CardAccountPaymentDetailService = responseModel.CardAccountPaymentDetailServiceVO.Any() ? responseModel.CardAccountPaymentDetailServiceVO : null
                };
        }
    }
}
