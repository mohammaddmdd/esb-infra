using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.CreateLegalCustomer.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Name { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string RegisterLocation { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RegisterationNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(YYYY/MM/DD)")]
        public string RegisterDate { get; set; }

        public string RegisteredCapital { get; set; }

        public string EconomicalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Assets { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Institute { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string City { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string RegisterUnitId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")] 
        public string EconomicalSection { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CustomerGroup { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Country { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string PractitionerCount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RegisterCountry { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string ContactNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CellPhoneNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string EstablishmentType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")] 
        public string FinancialEstablishmentType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string OfficialPaperDate { get; set; }

        public string AdNumber { get; set; }

        public string OfficialPaperNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string AdvertisementDate { get; set; }

        public bool? IsPolitical { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string LegalPresenceFromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string LegalPresenceToDate { get; set; }

        public bool? IsIntroductionLetter { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")] 
        public string CustomerTypeValue { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")] 
        public string LegalOwnerShipType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")] 
        public string LegalActivityType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")] 
        public string SalesAmount { get; set; }

        public string StockCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string GeographicalAreaOfServiceProvision { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ResidentialStatus { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string StockStatus { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ZoneActivityType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<AddressList> Addresses { get; set; }

        public List<Relation> Relations { get; set; }
        
        public List<IdentificationDoc> IdentificationDocs { get; set; }

        public bool CallFromWebService { get; set; } = true;

        public string LatinName { get; set; }

        public string LatinAddress { get; set; }

        public Commerce Commerce { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string YearlySalary { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ActivityLevelSelect { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ActivityLevelValue { get; set; }
    }
    public class Commerce
    {
        public string CardNumber { get; set; }

        public string Description { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string EndDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string RegisterLocation { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RelatedCustomerNumber { get; set; }
    }
    public class Relation
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")] 
        public string RelationType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string StartDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string EndDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string VotingRights { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SharePercent { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RepresentativeNumber { get; set; }

        public string ProxyNumber { get; set; }

        public bool? UnLimitedDate { get; set; }
    }

    public class IdentificationDoc
    {
        public string IdentificationDocsType { get; set; }

        public string Description { get; set; }

        public string Picture { get; set; }
    }

    public class AddressList
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Address { get; set; }

        public string AddressHidden { get; set; }

        public string Email { get; set; }

        public string Fax { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string PostalCode { get; set; }

        public string PhoneNo { get; set; }

        public string Telex { get; set; }

        public string CellphoneNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Type { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string State { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CityId { get; set; } 

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MainStreet { get; set; }

        public string Alley { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Plaque { get; set; }

        public string Floor { get; set; }

        public string Unit { get; set; }
    }

}