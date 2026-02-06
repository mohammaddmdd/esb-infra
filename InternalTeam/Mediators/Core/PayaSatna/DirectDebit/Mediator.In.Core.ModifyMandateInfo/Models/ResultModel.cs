using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Core.ModifyMandateInfo.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModels = null )
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels),
            }.ToJson();
        }
    }
    public class Result
    {
        public string MandateRequestId { get; set; }
        public string OldMandateRequestId { get; set; }
        public string ReferredDocNo { get; set; }
        public string ReferredDocDate { get; set; }
        public string IsDebtor { get; set; }
        public string CustomerNumber { get; set; }
        public string DebtorIban { get; set; }
        public string CreditorIban { get; set; }
        public string DebtorNationalCode { get; set; }
        public string CreditorNationalCode { get; set; }
        public string DebtorPostalCode { get; set; }
        public string CreditorPostalCode { get; set; }
        public string DebtorEmailAddress { get; set; }
        public string CreditorEmailAddress { get; set; }
        public string DebtorNationality { get; set; }
        public string DebtorRegistrationNo { get; set; }
        public string CreditorRegistrationNo { get; set; }
        public string DebtorAddress { get; set; }
        public string CreditorAddress { get; set; }
        public string DebtorBankName { get; set; }
        public string CreditorBankName { get; set; }
        public string DebtorName { get; set; }
        public string CreditorName { get; set; }
        public string CreditorMobileNumber { get; set; }
        public string DebtorMobileNumber { get; set; }
        public string CreditorBranchCode { get; set; }
        public string DebtorBranchCode { get; set; }
        public string RemainingAmountDepositNumber { get; set; }
        public string MaxAmount { get; set; }
        public string PeriodValue { get; set; }
        public string ReferredDocTypeValue { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string StateValue { get; set; }
        public string CreditorId { get; set; }
        public string CreditorNationality { get; set; }
        public string DebtorNationalityName { get; set; } 
        public string DebtorId { get; set; } 
        public string CreditorNationalityName { get; set; }
      

        public static Result Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new Result
            {
                MandateRequestId = responseModel?.MandateRequestId,
                OldMandateRequestId = responseModel?.OldMandateRequestId,
                ReferredDocNo = responseModel?.ReferredDocNo,
                ReferredDocDate = responseModel?.ReferredDocDate,
                IsDebtor = responseModel?.IsDebtor,
                CustomerNumber = responseModel?.CustomerNumber,
                DebtorIban = responseModel?.DebtorIban,
                CreditorIban = responseModel?.CreditorIban,
                DebtorNationalCode = responseModel?.DebtorNationalCode,
                CreditorNationalCode = responseModel?.CreditorNationalCode,
                DebtorPostalCode = responseModel?.DebtorPostalCode,
                CreditorPostalCode = responseModel?.CreditorPostalCode,
                DebtorEmailAddress = responseModel?.DebtorEmailAddress,
                CreditorEmailAddress = responseModel?.CreditorEmailAddress,
                DebtorNationality = responseModel?.DebtorNationality,
                DebtorRegistrationNo = responseModel?.DebtorRegistrationNo,
                CreditorRegistrationNo = responseModel?.CreditorRegistrationNo,
                DebtorAddress = responseModel?.DebtorAddress,
                CreditorAddress = responseModel?.CreditorAddress,
                DebtorBankName = responseModel?.DebtorBankName,
                CreditorBankName = responseModel?.CreditorBankName,
                DebtorName = responseModel?.DebtorName,
                CreditorName = responseModel?.CreditorName,
                CreditorMobileNumber = responseModel?.CreditorMobileNumber,
                DebtorMobileNumber = responseModel?.DebtorMobileNumber,
                CreditorBranchCode = responseModel?.CreditorBranchCode,
                DebtorBranchCode = responseModel?.DebtorBranchCode,
                RemainingAmountDepositNumber = responseModel?.RemainingAmountDepositNumber,
                MaxAmount = responseModel?.MaxAmount,
                PeriodValue = responseModel?.PeriodValue,
                ReferredDocTypeValue = responseModel?.ReferredDocTypeValue,
                FromDate = responseModel?.FromDate,
                ToDate = responseModel?.ToDate,
                StateValue = responseModel?.StateValue,
                CreditorId = responseModel?.CreditorId,
                CreditorNationality = responseModel?.CreditorNationality,
                DebtorNationalityName = responseModel?.DebtorNationalityName,
                DebtorId = responseModel?.DebtorId,
                CreditorNationalityName = responseModel?.CreditorNationalityName,
               
            };
        }
    }
}