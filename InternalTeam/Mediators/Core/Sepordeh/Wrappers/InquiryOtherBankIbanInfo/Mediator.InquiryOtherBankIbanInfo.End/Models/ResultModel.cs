using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.InquiryOtherBankIbanInfo.End.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string referenceNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string accountNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string accountStatus { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string accountComment { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string paymentCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? paymentCodeValid { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string iban { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ShareCustomer> ibanAccountOwnerList { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, string iban = null, ResultShebaInfo responseModel = null)
        {

            if (!isSuccess  )
            {
                return new ResultModel
                {
                    IsSuccess = isSuccess,
                    Message = message,
                    RsCode = rsCode,

                }.ToJson();
            }
            else
            {
                return new ResultModel()
                {
                    IsSuccess = isSuccess,
                    Message = message,
                    RsCode = rsCode,
                    accountComment = responseModel?.AccountComment,
                    iban = iban,
                    accountNumber = responseModel?.AccountNumber,
                    accountStatus = responseModel?.AccountStatus,
                    paymentCode = responseModel?.PaymentCode,
                    paymentCodeValid = responseModel?.PaymentCodeValid?.ToSafeBool(),
                    referenceNumber = responseModel?.ReferenceNumber,
                    ibanAccountOwnerList = responseModel?.AccountOwners?.Select(a => new ShareCustomer() { 
                        firstName = a.FirstName,
                        lastName = a.LastName
                    }
                    ).ToList()
                }.ToJson();
            }
        }
    }

  
    public class ShareCustomer
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
    }
}
