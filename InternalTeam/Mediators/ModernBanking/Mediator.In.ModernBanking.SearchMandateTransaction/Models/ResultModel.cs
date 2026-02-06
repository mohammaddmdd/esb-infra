using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.SearchMandateTransaction.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, List<ResponseModel> responseModel = null, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel),
                ErrorList = (errorResponseModel != null && errorResponseModel?.Errors != null) ?
                             Result.GenerateErrorListItem(errorResponseModel?.Errors) : null
            }.ToJson();
        }
    }

    public class Result
    {
        public string UniqueNumber { get; set; }
        public string CampaignUniqueNumber { get; set; }
        public string CampaignName { get; set; }
        public string MandateUniqueNumber { get; set; }
        public string MandateDepositNumber { get; set; }
        public string DestDepositNumber { get; set; }
        public string BillId { get; set; }
        public string NationalCode { get; set; }
        public string CustomerNumber { get; set; }
        public string MobileNumber { get; set; }
        public string OrganizationUniqueNumber { get; set; }
        public string OrganizationName { get; set; }
        public string Amount { get; set; }
        public string CommissionAmount { get; set; }
        public string TransactionCode { get; set; }
        public string TransactionDate { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionStatus { get; set; }

        public static List<Result> Set(List<ResponseModel> responseModel)
        {
            return responseModel?.Select(x => new Result
            {
                UniqueNumber = x.UniqueNumber,
                CampaignUniqueNumber = x.CampaignUniqueNumber,
                CampaignName = x.CampaignName,
                MandateUniqueNumber = x.MandateUniqueNumber,
                MandateDepositNumber = x.MandateDepositNumber,
                DestDepositNumber = x.DestinationDepositNumber,
                BillId = x.TransferBillNumber,
                NationalCode = x.CustomerIdentificationNumber,
                CustomerNumber = x.CustomerNumber,
                MobileNumber = x.CustomerMobileNumber,
                OrganizationUniqueNumber = x.OrganizationUniqueNumber,
                OrganizationName = x.OrganizationName,
                Amount = x.Amount,
                CommissionAmount = x.CommissionAmount,
                TransactionCode = x.TransactionCode,
                TransactionDate = x.TransactionDate,
                DocumentNumber = x.DocumentNumber,
                TransactionStatus = x.TransactionStatus
            }).ToList();
        }

        public static List<ErrorItem> GenerateErrorListItem(Errors errors)
        {
            var errorListItem = new List<ErrorItem>();
            if (errors.MandateUniqueNumber != null && errors.MandateUniqueNumber.Any())
                foreach (var errorItem in errors.MandateUniqueNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "MandateUniqueNumber", ParamName = "MandateUniqueNumber" });

            if (errors.UniqueNumber != null && errors.UniqueNumber.Any())
                foreach (var errorItem in errors.UniqueNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "UniqueNumber", ParamName = "UniqueNumber" });

            if (errors.TransferBillNumber != null && errors.TransferBillNumber.Any())
                foreach (var errorItem in errors.TransferBillNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "TransferBillNumber", ParamName = "TransferBillNumber" });

            if (errors.CustomerIdentificationNumber != null && errors.CustomerIdentificationNumber.Any())
                foreach (var errorItem in errors.CustomerIdentificationNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "CustomerIdentificationNumber", ParamName = "CustomerIdentificationNumber" });

            if (errors.CustomerNumber != null && errors.CustomerNumber.Any())
                foreach (var errorItem in errors.CustomerNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "CustomerNumber", ParamName = "CustomerNumber" });

            if (errors.CampaignUniqueNumber != null && errors.CampaignUniqueNumber.Any())
                foreach (var errorItem in errors.CampaignUniqueNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "CampaignUniqueNumber", ParamName = "CampaignUniqueNumber" });

            if (errors.OrganizationUniqueNumber != null && errors.OrganizationUniqueNumber.Any())
                foreach (var errorItem in errors.OrganizationUniqueNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "OrganizationUniqueNumber", ParamName = "OrganizationUniqueNumber" });

            if (errors.Amount != null && errors.Amount.Any())
                foreach (var errorItem in errors.Amount)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "Amount", ParamName = "Amount" });

            if (errors.TransactionStatus != null && errors.TransactionStatus.Any())
                foreach (var errorItem in errors.TransactionStatus)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "TransactionStatus", ParamName = "TransactionStatus" });

            if (errors.PageNumber != null && errors.PageNumber.Any())
                foreach (var errorItem in errors.PageNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "PageNumber", ParamName = "PageNumber" });

            if (errors.PageSize != null && errors.PageSize.Any())
                foreach (var errorItem in errors.PageSize)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "PageSize", ParamName = "PageSize" });

            if (errors.MobileNumber != null && errors.MobileNumber.Any())
                foreach (var errorItem in errors.MobileNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "MobileNumber", ParamName = "MobileNumber" });

            if (errors.SourceDepositNumber != null && errors.SourceDepositNumber.Any())
                foreach (var errorItem in errors.SourceDepositNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "SourceDepositNumber", ParamName = "SourceDepositNumber" });

            if (errors.DestinationDepositNumber != null && errors.DestinationDepositNumber.Any())
                foreach (var errorItem in errors.DestinationDepositNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "DestDepositNumber", ParamName = "DestDepositNumber" });

            return errorListItem;
        }
    }
}