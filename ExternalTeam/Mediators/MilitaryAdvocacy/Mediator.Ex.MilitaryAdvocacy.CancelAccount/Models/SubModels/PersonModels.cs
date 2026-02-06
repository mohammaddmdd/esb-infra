using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.MilitaryAdvocacy.CancelAccount.Models.SubModels
{
    public class PersonInputRequest
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string FatherName { get; set; }

        public string DateOfBirth { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Ssn { get; set; }

        public string IndentityCode { get; set; }
    }

    public class PersonOutputRequest
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("fatherName")]
        public string FatherName { get; set; }

        [JsonProperty("dateOfBirth")]
        public string DateOfBirth { get; set; }

        [JsonProperty("ssn")]
        public string Ssn { get; set; }

        [JsonProperty("indentityCode")]
        public string IndentityCode { get; set; }

        public static PersonOutputRequest Set(PersonInputRequest personInput)
        {
            if (personInput is null) return null;

            return new PersonOutputRequest
            {
                FirstName = personInput.FirstName,
                LastName = personInput.LastName,
                FatherName = personInput.FatherName,
                DateOfBirth = personInput.DateOfBirth,
                Ssn = personInput.Ssn,
                IndentityCode = personInput.IndentityCode
            };
        }
    }
}
