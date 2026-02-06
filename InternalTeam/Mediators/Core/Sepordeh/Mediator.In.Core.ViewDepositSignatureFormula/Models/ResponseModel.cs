using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.In.Core.ViewDepositSignatureFormula.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ViewDepositSignatureFormula.Models
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.FormulaSignatureCustomerRelationInfoVO")]
    public class FormulaSignatureCustomerRelationInfoVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "fullName")]
        public string FullName { get; set; }
        [XmlElement(ElementName = "role")]
        public string Role { get; set; }
        [XmlElement(ElementName = "depositRelation")]
        public string DepositRelation { get; set; }
    }

    [XmlRoot(ElementName = "formulaSignatureCustomerRelationInfoList")]
    public class FormulaSignatureCustomerRelationInfoList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.FormulaSignatureCustomerRelationInfoVO")]
        public List<FormulaSignatureCustomerRelationInfoVO> FormulaSignatureCustomerRelationInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.ViewDepositSignatureFormulaVO")]
    public class ViewDepositSignatureFormulaVO
    {
        [XmlElement(ElementName = "startDate")]
        public string StartDate { get; set; }
        [XmlElement(ElementName = "formulaSignatureCustomerRelationInfoList")]
        public FormulaSignatureCustomerRelationInfoList FormulaSignatureCustomerRelationInfoList { get; set; }
        [XmlElement(ElementName = "signatureFormula")]
        public string SignatureFormula { get; set; }
        [XmlElement(ElementName = "formulaSignatureExtraInfoList")]
        public FormulaSignatureExtraInfoList FormulaSignatureExtraInfoList { get; set; }
    }

    [XmlRoot(ElementName = "viewDepositSignatureFormulaList")]
    public class ViewDepositSignatureFormulaList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.ViewDepositSignatureFormulaVO")]
        public List<ViewDepositSignatureFormulaVO> ViewDepositSignatureFormulaVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.ViewDepositExtraSignatureFormulaVO")]
    public class ViewDepositExtraSignatureFormulaVO
    {
        [XmlElement(ElementName = "formulaSignatureCustomerRelationInfoList")]
        public FormulaSignatureCustomerRelationInfoList FormulaSignatureCustomerRelationInfoList { get; set; }
        [XmlElement(ElementName = "fromAmount")]
        public string FromAmount { get; set; }
        [XmlElement(ElementName = "toAmount")]
        public string ToAmount { get; set; }
        [XmlElement(ElementName = "signatureFormula")]
        public string SignatureFormula { get; set; }
    }

    [XmlRoot(ElementName = "formulaSignatureExtraInfoList")]
    public class FormulaSignatureExtraInfoList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.ViewDepositExtraSignatureFormulaVO")]
        public List<ViewDepositExtraSignatureFormulaVO> ViewDepositExtraSignatureFormulaVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositSignatureFormulaInfo")]
    public class DepositSignatureFormulaInfo : GeneralVO
    {
        [XmlElement(ElementName = "viewDepositSignatureFormulaList")]
        public ViewDepositSignatureFormulaList ViewDepositSignatureFormulaList { get; set; }
    }
}