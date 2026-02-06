using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.Hamyari.CreateRealCustomer
{
    class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string FaName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string FaLastName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string FatherName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string BirthCertificateNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BirthPlace { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BirthDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string RegisterLocation { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string HozehShenasnameh { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Nationality { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ReligionType Religion { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsWoman { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsMarried { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsMoghim { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Education { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string HamyarCode { get; set; }

        public string EnName { get; set; }

        public string EnLastName { get; set; }

        public SerialShenasnameh SerialShenasnameh { get; set; }

        public string SerialNationalCard { get; set; }

        public string Occupation { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string Mobile { get; set; }

        public string Email { get; set; }

        public HomeAddress HomeAddress { get; set; }

        public WorkAddress WorkAddress { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string JobDescription { get; set; }
    }
    public class WorkAddress : Address
    {
        public int? CityId { get; set; }
        public int? ProvinceId { get; set; }
        public string Street { get; set; }
        public string PostalCode { get; set; }
        public string Phone1 { get; set; }
        public string Number { get; set; }

    }
    public class HomeAddress : Address
    {
        [JsonProperty(Required = Required.Always)]
        public int CityId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ProvinceId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Street { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string PostalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string Phone1 { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Number { get; set; }


    }
    public class Address
    {
        public string Unit { get; set; }
        public string Phone2 { get; set; }
        public string Alley { get; set; }
        public string Floor { get; set; }
        public string Fax { get; set; }
    }

    public class SerialShenasnameh
    {
        [JsonProperty(Required = Required.Always)]
        public NoeShensnameType NoeShensname { get; set; }

        public string SerialNumber { get; set; }
        public string AlphabetSerial { get; set; } = "";
        public string SerialSection1 { get; set; }
        public string SerialSection2 { get; set; }
        public string TextSerial { get; set; }
    }

    public enum NoeShensnameType
    {
        Asli = 1,
        AlmosannaGhadim = 2,
        AlmosannaJadid = 3
    }

    public enum ReligionType
    {
        None,
        AhleTasanon = 1,
        Shye,
        Zartoshti,
        Masihi,
        Kalimi,
        Yahodi,
        Eslam,
        Namalom
    }
}
