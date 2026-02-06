using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Mediator.In.Edgham.OpenContractsInquiry.Models
{
    public class ResponseModel
    {
        public string UId { get; set; }
        public string Description { get; set; }
        public string StatusCode { get; set; }
        public string BankExclusiveStatusCode { get; set; }
        public string BankExclusiveStatusName { get; set; }
        public string Time { get; set; }
        public List<Data> Data { get; set; }
    }
    public class Data
    {
        public string FullName { get; set; }
        public string ContractNumber { get; set; }
        public string FacilitiesProductType { get; set; }
        public decimal? OriginalValueOfLoan { get; set; }
        public double? Rate { get; set; }
        public decimal? Interest { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public DateTime? FinishDate { get; set; }
        public decimal? InstallmentAmount { get; set; }
        public int? InstallmentsCount { get; set; }
        public int? InstallmentsGap { get; set; }
        public DateTime? FirstInstallmentDate { get; set; }
        public string AccountNumber { get; set; }
        public decimal? DebtBalance { get; set; }
    }
}
