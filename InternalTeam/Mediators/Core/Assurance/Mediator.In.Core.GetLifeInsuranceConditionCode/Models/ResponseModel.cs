using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetLifeInsuranceConditionCode.Models
{
    [XmlRoot(ElementName = "com.fanap.business.shared.valueobjects.LoanTypeVO")]
    public class LoanTypeVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "loanTypeVOList")]
    public class LoanTypeVOList
    {
        [XmlElement(ElementName = "com.fanap.business.shared.valueobjects.LoanTypeVO")]
        public List<LoanTypeVO> LoanTypeVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.shared.valueobjects.RespiteTypeVO")]
    public class RespiteTypeVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "respiteTypeVOList")]
    public class RespiteTypeVOList
    {
        [XmlElement(ElementName = "com.fanap.business.shared.valueobjects.RespiteTypeVO")]
        public List<RespiteTypeVO> RespiteTypeVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.lifeInsurance.LifeInsuranceConditionCodeReturnVO")]
    public class LifeInsuranceConditionCodeReturnVO : GeneralVO
    {
        [XmlElement(ElementName = "loanTypeVOList")]
        public LoanTypeVOList LoanTypeVOList { get; set; }
        [XmlElement(ElementName = "respiteTypeVOList")]
        public RespiteTypeVOList RespiteTypeVOList { get; set; }
        [XmlElement(ElementName = "branchGroupName")]
        public string BranchGroupName { get; set; }
        [XmlElement(ElementName = "lifeInsuranceConditionCode")]
        public string LifeInsuranceConditionCode { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.lifeInsurance.LifeInsuranceConditionCodeReturnVO")]
        public List<LifeInsuranceConditionCodeReturnVO> LifeInsuranceConditionCodeReturnVO { get; set; }
    }
}