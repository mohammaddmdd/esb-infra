using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.CreateRealCustomerV2.Models
{
    public class InputRequestModel
    {
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string LegalPresenceFromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string LegalPresenceToDate { get; set; }
        public string BirthCertificateIssueDate { get; set; }
        public string StockCode { get; set; }
        public string Religion { get; set; }
        public string Membership { get; set; }
        public string MembershipId { get; set; }
        public string Tavoni { get; set; }
        public string YearlySalary { get; set; }
        public string CustomerLevelSelect { get; set; }
        public bool? IsIntroductionLetter { get; set; }
        public bool? IsPolitical { get; set; }
        public long? ReligionId { get; set; }

        public string Title { get; set; }
        public long? TitleId { get; set; }

        public string CustomerGroup { get; set; }
        public long? CustomerGroupId { get; set; }

        public string Education { get; set; }
        public long? EducationId { get; set; }

        public string ResidentialStatus { get; set; }
        public long? ResidentialStatusId { get; set; }

        public string Surname { get; set; }
        public long? SurnameId { get; set; }

        public string Sex { get; set; }
        public long? SexId { get; set; }

        public string RegisterLocation { get; set; }
        public long? RegisterLocationId { get; set; }

        public string BirthLocation { get; set; }
        public long? BirthLocationId { get; set; }

        public string Country { get; set; }
        public long? CountryId { get; set; }

        public string BirthCountry { get; set; }
        public long? BirthCountryId { get; set; }

        public string Marriage { get; set; }
        public long? MarriageId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string FirstName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string LastName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string FatherName { get; set; }

        public string MotherName { get; set; }

        public string GrandFatherName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BirthDate { get; set; }

        public string BirthCertificateNo { get; set; }

        public string BirthCertificateSerialNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string NationalCode { get; set; }

        public string NationalCodeSerialNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;Length(11:11)")]
        public string ContactNumber { get; set; }

        public string RegisterZoneNumber { get; set; }

        public string SerialType { get; set; }
        public long? SerialTypeId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CellPhoneNumber { get; set; }

        public bool? VerifiedCellPhoneNumber { get; set; }

        public string SignatureOrStampPicture { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Address> Addresses { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Job> Jobs { get; set; }

        public List<IdentificationDoc> IdentificationDocs { get; set; }

        public List<IdentificationInfo> IdentificationInfo { get; set; }

        public long? ZoneActivityType { get; set; }

        public string LatinFirstName { get; set; }

        public string LatinLastName { get; set; }

        public string LatinFatherName { get; set; }

        public string LatinAddress { get; set; }

        public string GeographicalAreaOfServiceProvision { get; set; }

        public string CustomerTypeValue { get; set; }

    }

    public class Address
    {
        public string AddressHidden { get; set; }

        public string CustomerAddress { get; set; }

        public string Email { get; set; }

        public string Fax { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]

        public string PostalCode { get; set; }

        public string PhoneNo { get; set; }

        public string Telex { get; set; }

        public string CellphoneNo { get; set; }

        public string Type { get; set; }
        public long? TypeId { get; set; }

        public string State { get; set; }
        public long? StateId { get; set; }

        public string City { get; set; }
        public long? CityId { get; set; }

        [JsonProperty(Required = Required.Always)]

        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string MainStreet { get; set; }

        public string Alley { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Plaque { get; set; }

        public string Floor { get; set; }

        public string Unit { get; set; }
    }

    public class Job
    {

        public string JobType { get; set; }
        public long? JobTypeId { get; set; }

        public string JobDescription { get; set; }
    }

    public class IdentificationDoc
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string IdentificationDocsType { get; set; }

        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Picture { get; set; }
    }

    public class IdentificationInfo
    {
        [JsonProperty(Required = Required.Always)]
        public long IdentificationInfoType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string IssueDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD)")]
        public string ToDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string IdentificationInfoNumber { get; set; }
    }
}
