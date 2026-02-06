using Mediator.SearchCustomerByNumber.Models.BaseResponses;
using Mediator.SearchCustomerByNumber.Models.Responses;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.SearchCustomerByNumber.Models.ResultDataModels
{
    public class ForeignLegalResultDataV2 : ResultDataModel
    {
        public string CustomerType { get; set; }
        public string Name { get; set; }
        public bool? IsVerifiedCellPhoneNumber { get; set; }
        public string UniversalId { get; set; }
        public string RegisterDate { get; set; }
        public string RegistrationNumber { get; set; }
        public string PostalCode { get; set; }
        public string RegisterLocationName { get; set; }
        public string CellPhoneNumber { get; set; }
        public string PhoneNo { get; set; }
        public string Shahab { get; set; }
        public string NameDescPe { get; set; }
        public string CreateBranchCode { get; set; }
        public string CreateDate { get; set; }
        public string ApproveDate { get; set; }
        public string ApproveType { get; set; }
        public string EparchyCode { get; set; }
        public string ProvinceCode { get; set; }
        public string CityName { get; set; }
        public string AddressType { get; set; }
        public string Email { get; set; }
        public string CompanyType { get; set; }
        public string Nationality { get; set; }
        public string ValidateCustomer { get; set; }
        public string State { get; set; }
        public string Address { get; set; }
        public string NationalCode { get; set; }
        public string CustomerId { get; set; }
        public List<ForeignLegalCustomerAddressEsbVo> CustomerAddress { get; set; }
        public string GrowthOrder { get; internal set; }
        public string CustomerSegmentCode { get; set; }
        public string CustomerSegmentValue { get; set; }
        public string CustomerActivityTypeCode { get; set; }
        public string CustomerZoneActivityValue { get; set; }
        public string CustomerZoneActivityCode { get; set; }
        public string CustomerActivityTypeValue { get; set; }
        public string ResidentialStatusValue { get; set; }
        public string ResidentialStatusCode { get; set; }
        public string RegisterCountryName { get; set; }
        public string RegisterCountryIso { get; set; }
        public string CompanyActivity { get; set; }
        public string StockStatusValue { get; set; }
        public SearchLegalActivityTypeVO SearchLegalActivityType { get; set; }
        public LegalLatinInfo LegalLatinInfo { get; set; }
        public string Assets { get; set; }
        public string EconomicalSectionName { get; set; }
        public string EconomicalSectionCode { get; set; }
        public string EconomicalCode { get; set; }
        public string LegalOwnerShipCode { get; set; }
        public string LegalOwnerShipValue { get; set; }
        public string FoundationNames { get; set; }
        public string ActivityStatusCode { get; set; }
        public string ActivityStatusName { get; set; }
        public List<IdentificationDocInfo> IdentificationDocInfos { get; set; }
        public ClubRank ClubRank { get; set; }
        public string InvalidActivityReason { get; set; }
        public string CustomerGroup { get; set; }
        public string ContactNumber { get; set; }
        public string ShahabServiceStatusCode { get; set; }
        public string ShahabServiceStatusValue { get; set; }
        public string NationalityName { get; set; }
        public bool? IsPolitical { get; set; }
        public string CreateTime { get; set; }
        public string RegisterCountry { get; set; }
        public string UpdateChannel { get; set; }
        public string CreateChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AdvertisementDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AdvertisementNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OfficialPaperDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OfficialPaperNumber { get; set; }
    }
}