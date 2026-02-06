using Mediator.Ex.Cms.Sahand.Idv.Enums;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Cms.Sahand.Idv.Models.SubModels
{
    public class PersonInfoInputRequest
    {
        [JsonProperty("nationalCode")]
        public long? NationalCode { get; set; }

        [JsonProperty("fristName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        public List<FailedResultData> Validate(List<FailedResultData> errorList)
        {
            if (NationalCode == null)
                errorList.Add(FailedResultData.Set(ErrorCode.REQUIRED_FIELD, "nationalCode"));
            else if (NationalCode.ToString().Length > 13)
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_LENGTH, "nationalCode", NationalCode));
            if (FirstName?.Length > 50)
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_LENGTH, "fristName", FirstName));
            if (LastName?.Length > 50)
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_LENGTH, "lastName", LastName));

            return errorList;
        }
    }
}