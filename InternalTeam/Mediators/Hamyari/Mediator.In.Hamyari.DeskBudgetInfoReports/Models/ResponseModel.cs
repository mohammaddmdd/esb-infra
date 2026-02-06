using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Hamyari.DeskBudgetInfoReports.Models
{
    public class ResponseSuccessModel
    {
        public string DeskBudgetId { get; set; }
        public string DeskCode { get; set; }
        public LoanType LoanType { get; set; }
        public string Amount { get; set; }
        public string ExpireDateTime { get; set; }
        public string SumOfConsumedInLoan { get; set; }
        public string RestDeskBudgetAmount { get; set; }
        public string CreatedDateTime { get; set; }
        public string RowVersion { get; set; }
        public string Description { get; set; }

    }
    public class LoanType
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }

    public class ResponseErrorModel
    {
        [JsonProperty("modelStateErrors")]
        public ModelStateErrors ModelStateErrors { get; set; }
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }
    public class ModelStateErrors
    {
        public string[] DeskBudgetId { get; set; }
        public string[] LoanTypeCode { get; set; }
        public string[] ExpireDateFrom { get; set; }
        public string[] ExpireDateTo { get; set; }
        public string[] CreationDateFrom { get; set; }
        public string[] CreationDateTo { get; set; }
        public string[] DeskCode { get; set; }
        public string[] PageNumber { get; set; }
        public string[] PageSize { get; set; }
        public string[] BankerCode { get; set; }
    }
}
