using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.SearchMandate.Models
{
    public class ResultModel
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
                ErrorList = (errorResponseModel!=null && errorResponseModel?.Errors != null) ?
                             Result.GenerateErrorListItem(errorResponseModel?.Errors):null
            }.ToJson();
        }
    }

    public class Result
    {
        public string CampaignUniqueNumber { get; set; }
        public string CampaignName { get; set; }
        public string OrganizationRelationUniqueNumber { get; set; }
        public string ParentOrganizationUniqueNumber { get; set; }
        public string ChildOrganizationUniqueNumber { get; set; }
        public string ParentOrganizationName { get; set; }
        public string ChildOrganizationName { get; set; }
        public string NationalCode { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerName { get; set; }
        public string DepositNumber { get; set; }
        public string UniqueNumber { get; set; }
        public string ClientRequestId { get; set; }
        public string CreateDate { get; set; }
        public string RecordStatus { get; set; }
        public string RecordVersion { get; set; }
        public string CampaignExpireDate { get; set; }
        public List<CampaignLimitation> CampaignLimitations { get; set; }


        public static List<Result> Set(List<ResponseModel> responseModel)
        {
            return responseModel?.Select(x => new Result
            {
                UniqueNumber = x.UniqueNumber,
                CampaignUniqueNumber = x.CampaignUniqueNumber,
                CampaignName = x.CampaignName,
                OrganizationRelationUniqueNumber = x.OrganizationRelationUniqueNumber,
                ParentOrganizationUniqueNumber = x.ParentOrganizationUniqueNumber,
                NationalCode = x.CustomerIdentificationNumber,
                CustomerNumber = x.CustomerNumber,
                ChildOrganizationUniqueNumber = x.ChildOrganizationUniqueNumber,
                ParentOrganizationName = x.ParentOrganizationName,
                ChildOrganizationName = x.ChildOrganizationName,
                CustomerName = x.CustomerName,
                DepositNumber = x.DepositNumber,
                ClientRequestId = x.ClientRequestId,
                CreateDate = x.CreateDate,
                RecordStatus = x.RecordStatus,
                RecordVersion = x.RecordVersion,
                CampaignExpireDate = x.CampaignExpireDate ,
                CampaignLimitations = x.CampaignLimitations.Select(y=> new CampaignLimitation { 
                    Value = y.Value,
                    ActionType = y.ActionType,
                    PeriodType = y.PeriodType,
                    ValueType = y.ValueType,
                }).ToList()
            }).ToList();
        }

        public static List<ErrorItem> GenerateErrorListItem(Errors errors)
        {
            var errorListItem = new List<ErrorItem>();
            if (errors.UniqueNumber != null && errors.UniqueNumber.Any())
                foreach (var errorItem in errors.UniqueNumber)
                    errorListItem.Add(new ErrorItem{Code=0, Desc= errorItem, ParamPath= "UniqueNumber", ParamName= "UniqueNumber"});

            if (errors.RecordStatus != null && errors.RecordStatus.Any())
                foreach (var errorItem in errors.RecordStatus)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "RecordStatus", ParamName = "RecordStatus" });

            if (errors.CampaignUniqueNumber != null && errors.CampaignUniqueNumber.Any())
                foreach (var errorItem in errors.CampaignUniqueNumber)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "CampaignUniqueNumber", ParamName = "CampaignUniqueNumber" });

            if (errors.OrganizationRelationUniqueNumber != null && errors.OrganizationRelationUniqueNumber.Any())
                foreach (var errorItem in errors.OrganizationRelationUniqueNumber)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "OrganizationRelationUniqueNumber", ParamName = "OrganizationRelationUniqueNumber" });

            if (errors.ParentOrganizationUniqueNumber != null && errors.ParentOrganizationUniqueNumber.Any())
                foreach (var errorItem in errors.ParentOrganizationUniqueNumber)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "ParentOrganizationUniqueNumber", ParamName = "ParentOrganizationUniqueNumber" });

            if (errors.ChildOrganizationUniqueNumber != null && errors.ChildOrganizationUniqueNumber.Any())
                foreach (var errorItem in errors.ChildOrganizationUniqueNumber)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "ChildOrganizationUniqueNumber", ParamName = "ChildOrganizationUniqueNumber" });

            if (errors.NationalCode != null && errors.NationalCode.Any())
                foreach (var errorItem in errors.NationalCode)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "NationalCode", ParamName = "NationalCode" });

            if (errors.CustomerNumber != null && errors.CustomerNumber.Any())
                foreach (var errorItem in errors.CustomerNumber)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "CustomerNumber", ParamName = "CustomerNumber" });

            if (errors.DepositNumber != null && errors.DepositNumber.Any())
                foreach (var errorItem in errors.DepositNumber)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "DepositNumber", ParamName = "DepositNumber" });

            if (errors.ClientRequestId != null && errors.ClientRequestId.Any())
                foreach (var errorItem in errors.ClientRequestId)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "ClientRequestId", ParamName = "ClientRequestId" });

            if (errors.FromDate != null && errors.FromDate.Any())
                foreach (var errorItem in errors.FromDate)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "FromDate", ParamName = "FromDate" });

            if (errors.ToDate != null && errors.ToDate.Any())
                foreach (var errorItem in errors.ToDate)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "ToDate", ParamName = "ToDate" });

            if (errors.PageNumber != null && errors.PageNumber.Any())
                foreach (var errorItem in errors.PageNumber)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "PageNumber", ParamName = "PageNumber" });

            if (errors.PageSize != null && errors.PageSize.Any())
                foreach (var errorItem in errors.PageSize)
            errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamPath = "PageSize", ParamName = "PageSize" });

            return errorListItem;
        }
    }

    public class CampaignLimitation
    {
        public double Value { get; set; }
        public string ActionType { get; set; }
        public string PeriodType { get; set; }
        public string ValueType { get; set; }

    }

}

