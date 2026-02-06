using System;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.MilitaryAdvocacy.CreateAccount.Models.SubModels
{
    public class PersonInputRequest
    {
        /// <summary>
        /// نام
        /// </summary>
        public string FirstName { get; set; }
        /// <summary>
        /// نام خانوادگی
        /// </summary>

        public string LastName { get; set; }

        /// <summary>
        /// نام پدر
        /// </summary>
        public string FatherName { get; set; }

        /// <summary>
        /// تاریخ تولد
        /// </summary>
        public string DateOfBirth { get; set; }

        /// <summary>
        /// شماره ملی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Ssn { get; set; }

        /// <summary>
        /// شماره شناسنامه
        /// </summary>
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

        public static PersonOutputRequest Create(PersonInputRequest person)
        {
            if (person is null) return null;

            return new PersonOutputRequest
            {
                FirstName = person.FirstName,
                LastName = person.LastName,
                FatherName = person.FatherName,
                DateOfBirth = person.DateOfBirth,
                Ssn = person.Ssn,
                IndentityCode = person.IndentityCode
            };
        }

    }
}
