using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GuaranteeFileListByCustomerNumber.Models
{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AllMatchItemsNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultData> Result { get; set; }


        public class ResultData
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string TypeCode { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string TypeName { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string FileCode { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string FileCost { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string FileCurrencyCode { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string FileCurrencyName { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string IssueDate { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string ExpireDate { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string StakeHolder { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string StakeHolderNationalCode { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string BranchCode { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string BranchName { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string FileStatusValue { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string FileStatusCode { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string MainCustomerName { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string MainCustomerNumber { get; set; }

        }

        public static ResultDataModel Create(GuaranteeFileListByCustomerNumberExternalVO guarantee)
        {
            if (guarantee == null)
                return null;

            return new ResultDataModel
            {
                AllMatchItemsNumber = guarantee.AllMatchItemsNumber,
                Result = guarantee.GuaranteeFileByCustomerNumberExternalVOList?.GuaranteeFileByCustomerNumberExternalVO?.Count > 0 ? guarantee.GuaranteeFileByCustomerNumberExternalVOList?.GuaranteeFileByCustomerNumberExternalVO?.Select(x => new ResultData
                {
                    TypeCode = x.TypeCode,
                    TypeName = x.TypeName,
                    FileCode = x.FileCode,
                    FileCost = x.FileCost,
                    FileCurrencyCode = x.FileCurrencyCode,
                    FileCurrencyName = x.FileCurrencyName,
                    IssueDate = x.IssueDate,
                    ExpireDate = x.ExpireDate,
                    StakeHolder = x.StakeHolder,
                    StakeHolderNationalCode = x.StakeHolderNationalCode,
                    BranchCode = x.BranchCode,
                    BranchName = x.BranchName,
                    FileStatusValue = x.FileStatusValue,
                    FileStatusCode = x.FileStatusCode,
                    MainCustomerName = x.MainCustomerName,
                    MainCustomerNumber = x.MainCustomerNumber
                }).ToList() : null,
            };
        }
    }
}
