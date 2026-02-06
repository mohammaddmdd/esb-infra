using Mediator.SearchCustomerByNumber.Models.BaseResponses;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.SearchCustomerByNumber.Models.Responses
{
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot("com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO", Namespace = "", IsNullable = false)]
    public partial class ForeignLegalCustomerResultVO : GeneralVO
    {
        public ForeignLegalCustomerVOs searchCustomerVOs { get; set; }
    }

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class ForeignLegalCustomerVOs : GeneralVO
    {
        public string isVerifiedCellPhoneNumber { get; set; }
        public string address { get; set; }
        public string customerId { get; set; }
        public string postCode { get; set; }
        public string registerDate { get; set; }
        public string registerNumber { get; set; }
        public string registerLocation { get; set; }
        public string state { get; set; }
        public string validateCustomer { get; set; }
        public string country { get; set; } //
        public string nationality { get; set; }
        public string universalId { get; set; }
        public string name { get; set; }
        public string nameDescPe { get; set; }
        public string cid { get; set; }
        public string approveDate { get; set; }
        public string approveType { get; set; }
        public string createBranchCode { get; set; }
        public string createDate { get; set; }

        [XmlElement(ElementName = "createTime")]
        public string CreateTime { get; set; }

        public string customerType { get; set; }
        public string cellphoneNumber { get; set; }
        public string shahab { get; set; }
        public string requestId { get; set; }
        public string registerCountry { get; set; }

        [XmlElement(ElementName = "companyType")]
        public string CompanyType { get; set; }

        public string cellphoneNo { get; set; }
        public string addressType { get; set; }
        public string updateChannel { get; set; }
        public string createChannel { get; set; }
        public string email { get; set; }
        public string provinceCode { get; set; }
        public string cityName { get; set; }
        public string eparchyCode { get; set; }
        public string nationalId { get; set; }

        //<registerCountry>َARG</registerCountry>
        //<companyType>تضامني</companyType>
        //<cellphoneNo>1</cellphoneNo>
        //<addressType>WORK</addressType>
        //<provinceCode>12</provinceCode>
        //<cityName>اشتيان</cityName>
        //<eparchyCode>896</eparchyCode>

        [XmlElement(ElementName = "isSecondary")]
        public string IsSecondary { get; set; }
        [XmlElement(ElementName = "addressEsbVOList")]
        public ForeignLegalAddressEsbVoList AddressEsbVoList { get; set; }

        [XmlElement(ElementName = "growthOrder")]
        public string GrowthOrder { get; set; }

        [XmlElement(ElementName = "customerSegmentCode")]
        public string CustomerSegmentCode { get; set; }

        [XmlElement(ElementName = "customerSegmentValue")]
        public string CustomerSegmentValue { get; set; }

        [XmlElement(ElementName = "customerActivityTypeCode")]
        public string CustomerActivityTypeCode { get; set; }

        [XmlElement(ElementName = "customerZoneActivityValue")]
        public string CustomerZoneActivityValue { get; set; }

        [XmlElement(ElementName = "customerZoneActivityCode")]
        public string CustomerZoneActivityCode { get; set; }

        [XmlElement(ElementName = "customerActivityTypeValue")]
        public string CustomerActivityTypeValue { get; set; }

        [XmlElement(ElementName = "residentialStatusValue")]
        public string ResidentialStatusValue { get; set; }

        [XmlElement(ElementName = "residentialStatusCode")]
        public string ResidentialStatusCode { get; set; }

        [XmlElement(ElementName = "registerCountryName")]
        public string RegisterCountryName { get; set; }

        [XmlElement(ElementName = "registerCountryIso")]
        public string RegisterCountryIso { get; set; }

        [XmlElement(ElementName = "companyActivity")]
        public string CompanyActivity { get; set; }

        [XmlElement(ElementName = "stockStatusValue")]
        public string StockStatusValue { get; set; }

        [XmlElement(ElementName = "searchLegalActivityType")]
        public SearchLegalActivityType SearchLegalActivityType { get; set; }

        [XmlElement(ElementName = "legalLatinInfoVO")]
        public LegalLatinInfoVO LegalLatinInfo { get; set; }

        [XmlElement(ElementName = "assets")]
        public string Assets { get; set; }

        [XmlElement(ElementName = "economicalSectionName")]
        public string EconomicalSectionName { get; set; }

        [XmlElement(ElementName = "economicalSectionCode")]
        public string EconomicalSectionCode { get; set; }

        [XmlElement(ElementName = "economicalCode")]
        public string EconomicalCode { get; set; }

        [XmlElement(ElementName = "legalOwnerShipCode")]
        public string LegalOwnerShipCode { get; set; }

        [XmlElement(ElementName = "legalOwnerShipValue")]
        public string LegalOwnerShipValue { get; set; }

        [XmlElement(ElementName = "foundationNames")]
        public string FoundationNames { get; set; }

        [XmlElement(ElementName = "activityStatusCode")]
        public string ActivityStatusCode { get; set; }

        [XmlElement(ElementName = "activityStatusName")]
        public string ActivityStatusName { get; set; }

        [XmlElement(ElementName = "identificationDocInfoVOS")]
        public IdentificationDocInfos IdentificationDocInfos { get; set; }
        [XmlElement(ElementName = "clubRankVO")]
        public ClubRank ClubRankVO { get; set; }

        [XmlElement(ElementName = "invalidActivityReason")]
        public string InvalidActivityReason { get; set; }

        [XmlElement(ElementName = "customerGroup")]
        public string CustomerGroup { get; set; }

        [XmlElement(ElementName = "contactNumber")]
        public string ContactNumber { get; set; }

        [XmlElement(ElementName = "shahabServiceStatusCode")]
        public string ShahabServiceStatusCode { get; set; }

        [XmlElement(ElementName = "shahabServiceStatusValue")]
        public string ShahabServiceStatusValue { get; set; }

        [XmlElement(ElementName = "nationalityName")]
        public string NationalityName { get; set; }

        [XmlElement(ElementName = "isPolitical")]
        public bool? IsPolitical { get; set; }

        [XmlElement(ElementName = "advertisementDate")]
        public string AdvertisementDate { get; set; }

        [XmlElement(ElementName = "advertisementNumber")]
        public string AdvertisementNumber { get; set; }

        [XmlElement(ElementName = "officialPaperDate")]
        public string OfficialPaperDate { get; set; }

        [XmlElement(ElementName = "officialPaperNumber")]
        public string OfficialPaperNumber { get; set; }
    }

    [XmlRoot(ElementName = "addressEsbVOList")]
    public class ForeignLegalAddressEsbVoList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO")]
        public List<ForeignLegalCustomerAddressEsbVo> SearchCustomerAddressEsbVo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO")]
    public class ForeignLegalCustomerAddressEsbVo
    {
        [XmlElement(ElementName = "address")]
        public string Address { get; set; } = string.Empty;

        [XmlElement(ElementName = "postCode")]
        public string PostCode { get; set; } = string.Empty;

        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; } = string.Empty;

        [XmlElement(ElementName = "addressType")]
        public string AddressType { get; set; } = string.Empty;

        [XmlElement(ElementName = "provinceCode")]
        public string ProvinceCode { get; set; } = string.Empty;

        [XmlElement(ElementName = "cityName")]
        public string CityName { get; set; } = string.Empty;

        [XmlElement(ElementName = "eparchyCode")]
        public string EparchyCode { get; set; } = string.Empty;

        [XmlElement(ElementName = "updateChannel")]
        public string UpdateChannel { get; set; } = string.Empty;

        [XmlElement(ElementName = "createChannel")]
        public string CreateChannel { get; set; } = string.Empty;

        [XmlElement(ElementName = "email")]
        public string Email { get; set; } = string.Empty;
    }
}