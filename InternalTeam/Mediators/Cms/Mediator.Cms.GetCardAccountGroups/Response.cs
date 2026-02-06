using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Cms.GetCardAccountGroups
{
    public interface IResponse
    {
        string RsCode { get; set; }
        string Message { get; set; }
        string InputData { get; set; }
        string CoreRSCode { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class FailedResponseModel : IResponse
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupsResponseVO")]
    public class SuccessResponseModel : IResponse
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlArray(ElementName = "cardAccountGroups")]
        public List<CardAccountGroup> CardAccountGroups { get; set; }
    }
    [XmlType("com.fanap.ccms.valueobjects.service.response.cardaccountgroup.CardAccountGroupVO")]
    public class CardAccountGroup
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "parentId")]
        public string ParentId { get; set; }
        [XmlElement(ElementName = "parentName")]
        public string ParentName { get; set; }
        [XmlElement(ElementName = "inheritedCreditProfileId")]
        public string InheritedCreditProfileId { get; set; }
        [XmlElement(ElementName = "inheritedCreditProfileName")]
        public string InheritedCreditProfileName { get; set; }
        [XmlElement(ElementName = "inheritedDebtorProfileId")]
        public string InheritedDebtorProfileId { get; set; }
        [XmlElement(ElementName = "inheritedDebtorProfileName")]
        public string InheritedDebtorProfileName { get; set; }
        [XmlElement(ElementName = "inheritedFeeProfileId")]
        public string InheritedFeeProfileId { get; set; }
        [XmlElement(ElementName = "inheritedFeeProfileName")]
        public string InheritedFeeProfileName { get; set; }
        [XmlElement(ElementName = "inheritedPaymentProfileId")]
        public string InheritedPaymentProfileId { get; set; }
        [XmlElement(ElementName = "inheritedPaymentProfileName")]
        public string InheritedPaymentProfileName { get; set; }
        [XmlElement(ElementName = "inheritedInterestProfileId")]
        public string InheritedInterestProfileId { get; set; }
        [XmlElement(ElementName = "inheritedInterestProfileName")]
        public string InheritedInterestProfileName { get; set; }
        [XmlElement(ElementName = "inheritedDefferedInterestProfileId")]
        public string InheritedDefferedInterestProfileId { get; set; }
        [XmlElement(ElementName = "inheritedDefferedInterestProfileName")]
        public string InheritedDefferedInterestProfileName { get; set; }
        [XmlElement(ElementName = "isActive")]
        public bool IsActive { get; set; }
        [XmlElement(ElementName = "forRegisterCardAccReqSvc")]
        public bool ForRegisterCardAccReqSvc { get; set; }
    }
}
