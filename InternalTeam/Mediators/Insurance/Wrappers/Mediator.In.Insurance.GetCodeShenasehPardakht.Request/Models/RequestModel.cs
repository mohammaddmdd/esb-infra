using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string UniqueCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string StartDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string EndDate { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string UsageCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CommitmentAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string? AgreementCommitments { get; set; }

        public List<int> IssuancePlanList { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string InsuranceUnitId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MarketerId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Driver Driver { get; set; }

        public Contarct Contarct { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ContactDetails ContactDetails { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        public Vehicle Vehicle { get; set; }
    }

    public class Driver
    {
        [JsonProperty(Required = Required.Always)]
        public bool MainPerson { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string BirthDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string NationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Married { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Degree { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string LicenseType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string LicenseNumber { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string LicenseCondition { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string IssueDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string FirstIssueDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string LicenseExpirationId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Nationality { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string City { get; set; }
    }

    public class Contarct
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string RealCustomer { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool MainPerson { get; set; }

        public string NationalId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string BirthDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Nationality { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Married { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Degree { get; set; }
    }

    public class ContactDetails
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string PostalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string MobileNumber { get; set; }

        public string TelephonenNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Address { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CityID { get; set; }
    }

    public class Vehicle
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string TypeId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string ColorId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string TruckId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string PleaqueSerialId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string PlaqueType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public int ManufactoringCountry { get; set; } 
    }
}