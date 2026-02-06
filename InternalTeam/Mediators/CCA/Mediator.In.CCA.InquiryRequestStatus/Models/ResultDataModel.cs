using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.InquiryRequestStatus.Models
{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RequestTitle { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? Status { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long? TotalDetailCount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long? SuccessfulDetailsCount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long? FailedDetailsCount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<RequestDetailResultDataModel> RequestDetails { get; set; }
       
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> ErrorMessages { get; set; }


        public static ResultDataModel Create(ResponseModel response)
        {
            if (response != null && response.Data != null)
            {
                return new ResultDataModel
                {
                    RequestTitle = response.Data.RequestTitle,
                    Status = response.Data.Status.ToSafeInt(),
                    TotalDetailCount = response.Data.TotalDetailCount.ToSafeLong(),
                    SuccessfulDetailsCount = response.Data.SuccessfulDetailsCount.ToSafeLong(),
                    FailedDetailsCount = response.Data.FailedDetailsCount.ToSafeLong(),
                    RequestDetails = response.Data.RequestDetails?.Select(x => new RequestDetailResultDataModel
                    {
                        CustomerNumber = x.CustomerNumber,
                        CustomerId = x.CustomerId.ToSafeInt(),
                        CustomerName = x.CustomerName,
                        GrantDateTime = x.GrantDateTime,
                        Amount = x.Amount,
                        InstallmentCount = x.InstallmentCount,
                        Status = x.Status.ToSafeInt(),
                        WorkStage = x.WorkStage,
                        LoanNumber = x.LoanNumber,
                        AssuranceSerial = x.AssuranceSerial,
                        HasAutomaticInstallmentPayment = x.HasAutomaticInstallmentPayment.ToSafeBool(),
                        ErrorMessage = x.ErrorMessage
                    }).ToList()
                };
            }
            if(response != null && response.Errors != null && response.Errors.Any())
            {
                return new ResultDataModel {
                    ErrorMessages = response.Errors };
            }
            else return null;
        }

        public static List<ErrorItem> CreateErrorList(ResponseModel response)
        {
            if (response == null || response.Errors == null || !response.Errors.Any())
            {
                return null;
            }
            return response.Errors.Select(x => new ErrorItem { Code = 1038, Desc = x.ToString() }).ToList();
        }
    }

    public partial class RequestDetailResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? CustomerId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string GrantDateTime { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Amount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string InstallmentCount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? Status { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string WorkStage { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LoanNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AssuranceSerial { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasAutomaticInstallmentPayment { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ErrorMessage { get; set; }
    }

}


