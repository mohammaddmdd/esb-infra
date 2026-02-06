using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Cms.InquiryMaknaCustomer
{
    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.service.response.macna.MacnaEstelamCustomerInfoResponseVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRsCode { get; set; }

        [XmlElement(ElementName = "macnaEstelamCustomerInfoVO")]
        public MacnaEstelamCustomerInfoVo MacnaEstelamCustomerInfoVo { get; set; }
    }

    [XmlRoot(ElementName = "macnaEstelamCustomerInfoVO")]
    public class MacnaEstelamCustomerInfoVo
    {
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }

        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }

        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }

        [XmlElement(ElementName = "bankCreditStr")]
        public string BankCreditStr { get; set; }

        [XmlElement(ElementName = "iranCreditStr")]
        public string IranCreditStr { get; set; }

        [XmlElement(ElementName = "stateCode")]
        public string StateCode { get; set; }

        [XmlElement(ElementName = "history")]
        public History History { get; set; }
    }

    [XmlRoot(ElementName = "history")]
    public class History
    {
        [XmlElement(ElementName = "com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO")]
        public List<MaknaHistoryVo> MacnaHistoryVo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.maknawebservice.MaknaHistoryVO")]
    public class MaknaHistoryVo
    {
        [XmlElement(ElementName = "macnaCode")]
        public string MacnaCode { get; set; }

        [XmlElement(ElementName = "issueDate")]
        public string IssueDate { get; set; }

        [XmlElement(ElementName = "updated")]
        public string Updated { get; set; }

        [XmlElement(ElementName = "pan")]
        public string Pan { get; set; }

        [XmlElement(ElementName = "bankName")]
        public string BankName { get; set; }

        [XmlElement(ElementName = "stateDescription")]
        public string StateDescription { get; set; }

        [XmlElement(ElementName = "paymentDue")]
        public string PaymentDue { get; set; }

        [XmlElement(ElementName = "lineOfCreditStr")]
        public string LineOfCreditStr { get; set; }

        [XmlElement(ElementName = "usedCreditStr")]
        public string UsedCreditStr { get; set; }

        [XmlElement(ElementName = "debitPurchaseStr")]
        public string DebitPurchaseStr { get; set; }

        [XmlElement(ElementName = "debitInterestStr")]
        public string DebitInterestStr { get; set; }

        [XmlElement(ElementName = "debitSuspendedStr")]
        public string DebitSuspendedStr { get; set; }

        [XmlElement(ElementName = "debitPostponedStr")]
        public string DebitPostponedStr { get; set; }

        [XmlElement(ElementName = "debitDoubtfulStr")]
        public string DebitDoubtfulStr { get; set; }

        [XmlElement(ElementName = "debitPenaltyStr")]
        public string DebitPenaltyStr { get; set; }

        [XmlElement(ElementName = "cardTypeDesc")]
        public string CardTypeDesc { get; set; }
        [XmlElement(ElementName = "stateCode")]
        public string StateCode { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
    }
}
