using Mediator.SearchCustomerByNumber.Models.BaseResponses;
using Mediator.SearchCustomerByNumber.Models.Responses;
using System.Collections.Generic;

namespace Mediator.SearchCustomerByNumber.Models.ResultDataModels
{
    public class RealResultDataV2 : ResultDataModel
    {
        public string CustomerType { get; internal set; }
        public string FirstName { get; internal set; }
        public string LastName { get; internal set; }
        public string FatherName { get; internal set; }
        public string NationalCode { get; internal set; }
        public string BirthDate { get; internal set; }
        public string BirthCertificateNumber { get; internal set; }
        public string BirthCertificateSerialNumber { get; internal set; }
        public string Address { get; internal set; }
        public string PostalCode { get; internal set; }
        public string Shahab { get; internal set; }
        public string GenderType { get; internal set; }
        public string CreateBranchCode { get; internal set; }
        public string CreateDate { get; internal set; }
        public string EparchyCode { get; internal set; }
        public string ApproveDate { get; internal set; }
        public string ApproveType { get; internal set; }
        public string AddressType { get; internal set; }
        public string Email { get; set; }
        public string ProvinceCode { get; internal set; }
        public string Nationality { get; internal set; }
        public string ValidateCustomer { get; internal set; }
        public string BirthCityName { get; internal set; }
        public string BirthCountry { get; internal set; }
        public string CityName { get; internal set; }
        public string UniversalId { get; internal set; }
        public bool? IsVerifiedCellPhoneNumber { get; internal set; }
        public string CellPhoneNumber { get; internal set; }
        public string PhoneNo { get; internal set; }
        public string IdentificationDocumentNumber { get; internal set; }
        public string IdentificationDocumentType { get; internal set; }
        public string CustomerId { get; internal set; }
        public List<SearchRealCustomerAddressEsbVo> CustomerAddress { get; internal set; }
        public string DeathStatus { get; internal set; }
        public string GrowthOrder { get; internal set; }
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
        public string SerialNumber { get; set; }
        public string SeriNumber { get; set; }
        public string BirthCityCode { get; set; }
        public string DeathDate { get; set; }
        public string BirthCertificateIssueDate { get; set; }
        public string MarriageType { get; set; }
        public string RegisterValue { get; set; }
        public string RegisterCode { get; set; }
        public string SerialTypeCode { get; set; }
        public string SerialTypeValue { get; set; }
        public string LiveStatus { get; set; }
        public string CreateTime { get; set; }
        public string UpdateChannel { get; set; }
        public string CreateChannel { get; set; }
    }
}