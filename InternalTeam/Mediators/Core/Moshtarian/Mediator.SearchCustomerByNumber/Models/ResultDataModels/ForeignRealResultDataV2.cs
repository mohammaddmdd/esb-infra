using Mediator.SearchCustomerByNumber.Models.BaseResponses;
using Mediator.SearchCustomerByNumber.Models.Responses;
using System.Collections.Generic;

namespace Mediator.SearchCustomerByNumber.Models.ResultDataModels
{
    public class ForeignRealResultDataV2 : ResultDataModel
    {
        public string CustomerType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string NationalCode { get; set; }
        public string BirthDate { get; set; }
        public string BirthCertificateNumber { get; set; }
        public string BirthCertificateSerialNumber { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string Shahab { get; set; }
        public string GenderType { get; set; }
        public string CreateBranchCode { get; set; }
        public string CreateDate { get; set; }
        public string EparchyCode { get; set; }
        public string ApproveDate { get; set; }
        public string ApproveType { get; set; }
        public string AddressType { get; set; }
        public string Email { get; set; }
        public string ProvinceCode { get; set; }
        public string Nationality { get; set; }
        public string ValidateCustomer { get; set; }
        public string BirthCityName { get; set; }
        public string BirthCountry { get; set; }
        public string CityName { get; set; }
        public string UniversalId { get; set; }
        public bool? IsVerifiedCellPhoneNumber { get; set; }
        public string CellPhoneNumber { get; set; }
        public string PhoneNo { get; set; }
        public string IdentificationDocumentNumber { get; set; }
        public string IdentificationDocumentType { get; set; }
        public string CustomerId { get; set; }
        public string DeathStatus { get; set; }
        public List<SearchForeignRealCustomerAddressEsbVo> CustomerAddress { get; set; }
        public string GrowthOrder { get; set; }
        public string ResidentialStatusValue { get; set; }
        public string ResidentialStatusCode { get; set; }
        public string RegisterCountryName { get; set; }
        public string RegisterCountryIso { get; set; }
        public string DegreeType { get; set; }
        public string MarriageDate { get; set; }
        public string BirthCountryName { get; set; }
        public string IdentificationDocumentExpirationDate { get; set; }
        public string IdentificationDocumentIssueDate { get; set; }
        public List<JobVOForService> JobForServices { get; set; }
        public ClubRank ClubRank { get; set; }
        public string LatinFatherName { get; set; }
        public string LatinAddress { get; set; }
        public string LatinFirstName { get; set; }
        public string LatinLastName { get; set; }
        public string PassportNumber { get; set; }
        public string LatinMotherName { get; set; }
        public string LatinGrandFatherName { get; set; }
        public List<IdentificationDocInfo> IdentificationDocInfos { get; set; }
        public string InvalidActivityReason { get; set; }
        public string CustomerGroup { get; set; }
        public string ContactNumber { get; set; }
        public string ShahabServiceStatusCode { get; set; }
        public string ShahabServiceStatusValue { get; set; }
        public string NationalityName { get; set; }
        public bool? IsPolitical { get; set; }
        public string BirthCityCode { get; set; }
        public string DeathDate { get; set; }
        public string MarriageType { get; set; }
        public string RegisterValue { get; set; }
        public string RegisterCode { get; set; }
        public string SerialTypeCode { get; set; }
        public string SerialTypeValue { get; set; }
        public string SerialNumber { get; set; }
        public string SeriNumber { get; set; }
        public string LiveStatus { get; set; }
        public string CreateTime { get; set; }
        public string BirthCertificateIssueDate { get; set; }
        public string UpdateChannel { get; set; }
        public string CreateChannel { get; set; }
    }
}