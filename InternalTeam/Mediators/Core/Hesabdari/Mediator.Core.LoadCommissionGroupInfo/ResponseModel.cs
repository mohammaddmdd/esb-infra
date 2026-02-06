using System.Xml.Serialization;
using System.Collections.Generic;
namespace Mediator.Core.LoadCommissionGroupInfo
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.CommissionGroupParam")]
    public class CommissionGroupParam
    {
        [XmlElement(ElementName = "alias")]
        public string Alias { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "commissionGroupParams")]
    public class CommissionGroupParams
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.CommissionGroupParam")]
        public List<CommissionGroupParam> CommissionGroupParam { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.CommissionTopicVO")]
    public class CommissionTopicVO
    {
        [XmlElement(ElementName = "ratio")]
        public string Ratio { get; set; }
        [XmlElement(ElementName = "topicCode")]
        public string TopicCode { get; set; }
        [XmlElement(ElementName = "topicComment")]
        public string TopicComment { get; set; }
        [XmlElement(ElementName = "serial")]
        public string Serial { get; set; }
    }

    [XmlRoot(ElementName = "commissionTopicVOs")]
    public class CommissionTopicVOs
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.CommissionTopicVO")]
        public List<CommissionTopicVO> CommissionTopicVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO")]
    public class CommissionFormulaAliasVO
    {
        [XmlElement(ElementName = "alias")]
        public string Alias { get; set; }
        [XmlElement(ElementName = "variableName")]
        public string VariableName { get; set; }
    }

    [XmlRoot(ElementName = "receiveFormulaAliases")]
    public class ReceiveFormulaAliases
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO")]
        public List<CommissionFormulaAliasVO> CommissionFormulaAliasVO { get; set; }
    }

    [XmlRoot(ElementName = "reverseFormulaAliases")]
    public class ReverseFormulaAliases
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.CommissionFormulaAliasVO")]
        public List<CommissionFormulaAliasVO> CommissionFormulaAliasVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.CommissionVO")]
    public class CommissionVO
    {
        [XmlElement(ElementName = "commissionCode")]
        public string CommissionCode { get; set; }
        [XmlElement(ElementName = "commissionName")]
        public string CommissionName { get; set; }
        [XmlElement(ElementName = "commissionTopicVOs")]
        public CommissionTopicVOs CommissionTopicVOs { get; set; }
        [XmlElement(ElementName = "reverseFormulaCode")]
        public string ReverseFormulaCode { get; set; }
        [XmlElement(ElementName = "receiveFormulaCode")]
        public string ReceiveFormulaCode { get; set; }
        [XmlElement(ElementName = "receiveFuction")]
        public string ReceiveFuction { get; set; }
        [XmlElement(ElementName = "receiveFuctionParamName")]
        public string ReceiveFuctionParamName { get; set; }
        [XmlElement(ElementName = "receiveFormulaAliases")]
        public ReceiveFormulaAliases ReceiveFormulaAliases { get; set; }
        [XmlElement(ElementName = "reverseFuction")]
        public string ReverseFuction { get; set; }
        [XmlElement(ElementName = "reverseFuctionParamName")]
        public string ReverseFuctionParamName { get; set; }
        [XmlElement(ElementName = "reverseFormulaAliases")]
        public ReverseFormulaAliases ReverseFormulaAliases { get; set; }
        [XmlElement(ElementName = "discountPermission")]
        public string DiscountPermission { get; set; }
    }

    [XmlRoot(ElementName = "commissions")]
    public class Commissions
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.CommissionVO")]
        public List<CommissionVO> CommissionVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.CommissionGroupVO")]
    public class CommissionGroupVO
    {
        [XmlElement(ElementName = "groupName")]
        public string GroupName { get; set; }
        [XmlElement(ElementName = "groupCode")]
        public string GroupCode { get; set; }
        [XmlElement(ElementName = "commissionGroupParams")]
        public CommissionGroupParams CommissionGroupParams { get; set; }
        [XmlElement(ElementName = "commissions")]
        public Commissions Commissions { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.CommissionGroupVO")]
        public List<CommissionGroupVO> CommissionGroupVO { get; set; }
    }
}
