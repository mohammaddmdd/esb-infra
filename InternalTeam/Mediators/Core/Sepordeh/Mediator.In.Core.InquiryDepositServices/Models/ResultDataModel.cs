using Newtonsoft.Json;

namespace Mediator.In.Core.InquiryDepositServices.Models
{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ServiceName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AuthorityUid { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Date { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Time { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IpAddress { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AsyncTrackerId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<IssueDocumentInfoModel> IssueDocumentInfoList { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {

            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                TransactionId = responseModel.TransactionId,
                ServiceName = responseModel.ServiceName,
                TransactionCode = responseModel.transactionCode,
                AuthorityUid = responseModel.AuthorityUid,
                Date = responseModel.Date,
                Time = responseModel.Time,
                IpAddress = responseModel.IpAddress,
                DepositNumber = responseModel.DepositNumber,
                AsyncTrackerId = responseModel.AsyncTrackerId,
                IssueDocumentInfoList = responseModel.IssueDocumentInfo?.IssueDocumentInfoList?.Select(x => new IssueDocumentInfoModel()
                {
                    DocumentNumber = x.DocumentNumber,
                    StatusCode = x.StatusCode,
                    StatusValue = x.StatusValue,
                    TransactionCode = x.TransactionCode,
                    AsyncTrackerId = x.AsyncTrackerId,
                    TransactionId = x.TransactionId,
                    TransactionDate = x.TransactionDate
                }).ToList()
            };
        }
    }

    public class IssueDocumentInfoModel
    {
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
        public string StatusValue { get; set; }
        public string StatusCode { get; set; }
        public string TransactionId { get; set; }
        public string AsyncTrackerId { get; set; }
        public string TransactionDate { get; set; }
    }
}
