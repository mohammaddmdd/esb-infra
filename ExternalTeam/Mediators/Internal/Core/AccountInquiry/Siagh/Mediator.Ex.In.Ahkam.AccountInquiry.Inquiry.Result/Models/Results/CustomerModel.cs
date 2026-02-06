using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Enums;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Results
{
    public class Customer
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public CustomerType CustomerType { get; set; }
        public string Address { get; set; }
        public string CustomerId { get; set; }
        public string PostCode { get; set; }
        public string State { get; set; }
        public string ValidateCustomer { get; set; }
        public string CellphoneNo { get; set; }
        public string Email { get; set; }
        public string AddressType { get; set; }
        public string ProvinceCode { get; set; }
        public string CityName { get; set; }
        public string EparchyCode { get; set; }
        public string Cid { get; set; }
        public string ApproveDate { get; set; }
        public string ApproveType { get; set; }
        public string CreateBranchCode { get; set; }
        public string CreateDate { get; set; }
        public string CreateTime { get; set; }
        public string CellphoneNumber { get; set; }
        public string Shahab { get; set; }
        public string NameDescPe { get; set; }
        public string CompanyActivity { get; set; }
        public string CompanyType { get; set; }
        public string NationalId { get; set; }
        public string RegisterDate { get; set; }
        public string RegisterNumber { get; set; }
        public string RegisterLocation { get; set; }
        public string RegisterCountry { get; set; }
        public string UniversalId { get; set; }
        public string Name { get; set; }
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BirthDate { get; set; }
        public string DeathStatus { get; set; }
        public string DegreeType { get; set; }
        public string FatherName { get; set; }
        public string GenderType { get; set; }
        public string IdentificationNumber { get; set; }
        public string MarriageType { get; set; }
        public string BirthCityCode { get; set; }
        public string BirthCityName { get; set; }
        public string BirthCertificateSerialNumber { get; set; }
        public string SerialNumber { get; set; }
        public string SeriNumber { get; set; }
        public string IdentificationDocumentIssueDate { get; set; }
        public string IdentificationDocumentExpirationDate { get; set; }
        public string IdentificationDocumentNumber { get; set; }
        public string IdentificationDocumentType { get; set; }
        public string BirthCountry { get; set; }
        public string Nationality { get; set; }
        public string LatinFirstName { get; set; }
        public string LatinLastName { get; set; }
    }
}
