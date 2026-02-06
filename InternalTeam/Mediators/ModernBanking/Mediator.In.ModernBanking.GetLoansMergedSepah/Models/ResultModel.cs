using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.ModernBanking.GetLoansMergedSepah.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }
        public static string Set(Message message, ResponseModel responseModel = null, UnsuccessResponseModel unsuccessResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(responseModel),
                ErrorList = GenerateErrorListItem(unsuccessResponseModel)
            }.ToJson();
        }
        public static List<ErrorItem> GenerateErrorListItem(UnsuccessResponseModel unsuccessResponseModel)
        {
            if (unsuccessResponseModel == null || unsuccessResponseModel.Validations == null || !unsuccessResponseModel.Validations.Any())
            {
                return null;
            }
            var errorItems = new List<ErrorItem>();
            foreach (var validation in unsuccessResponseModel.Validations)
            {
                var paramPath = validation.Key.Split('.').Last();
                var errorItem = new ErrorItem { Desc = validation.Value.First(), Code = 1038, ParamName = "BankCode", ParamPath = paramPath };
                errorItems.Add(errorItem);
            }
            return errorItems;
        }
    }
    public class ResultData
    {
        public string BankExclusiveStatusCode { get; set; }
        public string BankExclusiveStatusName { get; set; }
        public string TransactionDate { get; set; }
        public List<Result> Result { get; set; }
        public static ResultData Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                BankExclusiveStatusCode = responseModel.BankExclusiveStatusCode,
                BankExclusiveStatusName = responseModel.BankExclusiveStatusName,
                TransactionDate = responseModel.transactionDate,
                Result = responseModel.Results?.Select(item => new Result
                {
                    FullName = item.FullName,
                    ContractNumber = item.ContractNumber,
                    FacilitiesProductType = item.FacilitiesProductType,
                    OriginalValueOfLoan = item.OriginalValueOfLoan,
                    Rate = item.Rate,
                    Interest = item.Interest,
                    BranchName = item.BranchName,
                    BranchCode = item.BranchCode,
                    ReceiveDate = item.ReceiveDate,
                    FinishDate = item.FinishDate,
                    InstallmentAmount = item.InstallmentAmount,
                    InstallmentsCount = item.InstallmentsCount.ToSafeString(),
                    InstallmentsGap = item.InstallmentsGap.ToSafeString(),
                    FirstInstallmentDate = item.FirstInstallmentDate,
                    AccountNumber = item.AccountNumber,
                    DebtBalance = item.DebtBalance,
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string FullName { get; set; }
        public string ContractNumber { get; set; }
        public string FacilitiesProductType { get; set; }
        public string OriginalValueOfLoan { get; set; }
        public string Rate { get; set; }
        public string Interest { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string ReceiveDate { get; set; }
        public string FinishDate { get; set; }
        public string InstallmentAmount { get; set; }
        public string InstallmentsCount { get; set; }
        public string InstallmentsGap { get; set; }
        public string FirstInstallmentDate { get; set; }
        public string AccountNumber { get; set; }
        public string DebtBalance { get; set; }
    }
}
