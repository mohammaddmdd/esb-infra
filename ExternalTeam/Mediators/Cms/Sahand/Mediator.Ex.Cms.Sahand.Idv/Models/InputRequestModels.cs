using Mediator.Ex.Cms.Sahand.Idv.Enums;
using Mediator.Ex.Cms.Sahand.Idv.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Cms.Sahand.Idv.Models
{
    public class InputRequest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        [JsonProperty("iranianPaymentAccountReference")]
        public string IranianPaymentAccountReference { get; set; }

        [JsonProperty("personInfo")]
        public PersonInfoInputRequest PersonInfo { get; set; }

        [JsonProperty("encCardInfo")]
        public string EncCardInfo { get; set; }

        public List<FailedResultData> Validate()
        {
            var errorList = new List<FailedResultData>();

            if (string.IsNullOrWhiteSpace(Trace))
                errorList.Add(FailedResultData.Set(ErrorCode.REQUIRED_FIELD, "trace"));
            else if (Trace.Length > 8)
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_LENGTH, "trace", Trace));

            if (string.IsNullOrWhiteSpace(TokenRequestorId))
                errorList.Add(FailedResultData.Set(ErrorCode.REQUIRED_FIELD, "tokenRequestorId"));
            else if (TokenRequestorId.ToString().Length != 11)
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_LENGTH, "tokenRequestorId", TokenRequestorId));

            if (string.IsNullOrWhiteSpace(TokenUniqueReference))
                errorList.Add(FailedResultData.Set(ErrorCode.REQUIRED_FIELD, "tokenUniqueReference"));
            else if (TokenUniqueReference.Length > 50)
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_LENGTH, "tokenUniqueReference", TokenUniqueReference));

            if (string.IsNullOrWhiteSpace(IranianPaymentAccountReference))
                errorList.Add(FailedResultData.Set(ErrorCode.REQUIRED_FIELD, "iranianPaymentAccountReference"));
            else if (IranianPaymentAccountReference.Length > 29)
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_LENGTH, "iranianPaymentAccountReference", IranianPaymentAccountReference));

            if (PersonInfo == null)
                errorList.Add(FailedResultData.Set(ErrorCode.REQUIRED_FIELD, "personInfo"));
            else
                PersonInfo.Validate(errorList);

            if (string.IsNullOrWhiteSpace(EncCardInfo))
                errorList.Add(FailedResultData.Set(ErrorCode.REQUIRED_FIELD, "encCardInfo"));          

            return errorList;
        }
    }
}
