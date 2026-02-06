using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Core.ViewMandateInfo.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, MandateInfoServiceVO responseModels = null )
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
        public string RegisterDate { get; set; }
        public string ReferredDocNo { get; set; }
        public string IsDebtor { get; set; }
        public string CustomerNumber { get; set; }
        public string DebtorNationalityName { get; set; }
        public string DebtorRegistrationNo { get; set; }
        public string DebtorMobileNumber { get; set; }
        public string DebtorPostalCode { get; set; }
        public string DebtorAddress { get; set; }
        public string DebtorEmailAddress { get; set; }
        public string DebtorBankName { get; set; }
        public string DebtorIban { get; set; }
        public string DebtorBranchCode { get; set; }
        public string CreditorNationalityName { get; set; }
        public string CreditorName { get; set; }
        public string CreditorNationalCode { get; set; }
        public string CreditorRegistrationNo { get; set; }
        public string CreditorMobileNumber { get; set; }
        public string CreditorPostalCode { get; set; }
        public string CreditorAddress { get; set; }
        public string CreditorEmailAddress { get; set; }
        public string CreditorBankName { get; set; }
        public string CreditorIban { get; set; }
        public string CreditorBranchCode { get; set; }
        public string CreditorId { get; set; }
        public string MaxAmount { get; set; }
        public string PeriodValue { get; set; }
        public string FromDate { get; set; }
        public string RemainingAmountDepositNumber { get; set; }
        public string ReferredDocTypeValue { get; set; }
        public string ToDate { get; set; }
        public string StateValue { get; set; }
        public string ReferredDocDate { get; set; }
        public string DebtorId { get; set; }
        public string CountryCode { get; set; } 
        public string DebtorName { get; set; } 
        public string RegistrationNo { get; set; } 
        public string Nationality { get; set; }
        public string DebtorNationalCode { get; set; }  

        public static Result Set(MandateInfoServiceVO responseModel)
        {
            return responseModel == null ? null : new Result
            {
                MandateRequestId = responseModel?.MandateRequestId,
                RegisterDate = responseModel?.RegisterDate,
                ReferredDocNo = responseModel?.ReferredDocNo,
                IsDebtor = responseModel?.IsDebtor,
                CustomerNumber = responseModel?.CustomerNumber,
                DebtorNationalityName = responseModel?.DebtorNationalityName,
                DebtorRegistrationNo = responseModel?.DebtorRegistrationNo,
                DebtorMobileNumber = responseModel?.DebtorMobileNumber,
                DebtorPostalCode = responseModel?.DebtorPostalCode,
                DebtorAddress = responseModel?.DebtorAddress,
                DebtorEmailAddress = responseModel?.DebtorEmailAddress,
                DebtorBankName = responseModel?.DebtorBankName,
                DebtorIban = responseModel?.DebtorIban,
                DebtorBranchCode = responseModel?.DebtorBranchCode,
                CreditorNationalityName = responseModel?.CreditorNationalityName,
                CreditorName = responseModel?.CreditorName,
                CreditorNationalCode = responseModel?.CreditorNationalCode,
                CreditorRegistrationNo = responseModel?.CreditorRegistrationNo,
                CreditorMobileNumber = responseModel?.CreditorMobileNumber,
                CreditorPostalCode = responseModel?.CreditorPostalCode,
                CreditorAddress = responseModel?.CreditorAddress,
                CreditorEmailAddress = responseModel?.CreditorEmailAddress,
                CreditorBankName = responseModel?.CreditorBankName,
                CreditorIban = responseModel?.CreditorIban,
                CreditorBranchCode = responseModel?.CreditorBranchCode,
                CreditorId = responseModel?.CreditorId,
                MaxAmount = responseModel?.MaxAmount,
                PeriodValue = responseModel?.PeriodValue,
                FromDate = responseModel?.FromDate,
                RemainingAmountDepositNumber = responseModel?.RemainingAmountDepositNumber,
                ReferredDocTypeValue = responseModel?.ReferredDocTypeValue,
                ToDate = responseModel?.ToDate,
                StateValue = responseModel?.StateValue,
                ReferredDocDate = responseModel?.ReferredDocDate,
                DebtorId = responseModel?.DebtorId,
                CountryCode = responseModel?.CountryCode,
                DebtorName = responseModel?.DebtorName,
                RegistrationNo = responseModel?.RegistrationNo,
                Nationality = responseModel?.Nationality,
                DebtorNationalCode = responseModel?.DebtorNationalCode,
            };
        }
    }
}