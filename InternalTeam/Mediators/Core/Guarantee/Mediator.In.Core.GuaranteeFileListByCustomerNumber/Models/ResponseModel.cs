using System.Xml.Serialization;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GuaranteeFileListByCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.file.GuaranteeFileByCustomerNumberExternalVO")]
    public class GuaranteeFileByCustomerNumberExternalVO
    {
        [XmlElement(ElementName = "typeCode")]
        public string TypeCode { get; set; }
        [XmlElement(ElementName = "typeName")]
        public string TypeName { get; set; }
        [XmlElement(ElementName = "fileCode")]
        public string FileCode { get; set; }
        [XmlElement(ElementName = "fileCost")]
        public string FileCost { get; set; }
        [XmlElement(ElementName = "fileCurrencyCode")]
        public string FileCurrencyCode { get; set; }
        [XmlElement(ElementName = "fileCurrencyName")]
        public string FileCurrencyName { get; set; }
        [XmlElement(ElementName = "issueDate")]
        public string IssueDate { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
        [XmlElement(ElementName = "stakeHolder")]
        public string StakeHolder { get; set; }
        [XmlElement(ElementName = "stakeHolderNationalCode")]
        public string StakeHolderNationalCode { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "fileStatusValue")]
        public string FileStatusValue { get; set; }
        [XmlElement(ElementName = "fileStatusCode")]
        public string FileStatusCode { get; set; }
        [XmlElement(ElementName = "mainCustomerName")]
        public string MainCustomerName { get; set; }
        [XmlElement(ElementName = "mainCustomerNumber")]
        public string MainCustomerNumber { get; set; }
        
    }

    [XmlRoot(ElementName = "guaranteeFileByCustomerNumberExternalVOList")]
    public class GuaranteeFileByCustomerNumberExternalVOList
    {
        [XmlElement(ElementName = "allMatchItemsNumber")]
        public string AllMatchItemsNumber { get; set; }
        [XmlElement(ElementName = "com.fanap.service.guarantee.dto.file.GuaranteeFileByCustomerNumberExternalVO")]
        public List<GuaranteeFileByCustomerNumberExternalVO> GuaranteeFileByCustomerNumberExternalVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.file.GuaranteeFileListByCustomerNumberExternalVO")]
    public class GuaranteeFileListByCustomerNumberExternalVO : GeneralVO
    {
        [XmlElement(ElementName = "allMatchItemsNumber")]
        public string AllMatchItemsNumber { get; set; }
        [XmlElement(ElementName = "guaranteeFileByCustomerNumberExternalVOList")]
        public GuaranteeFileByCustomerNumberExternalVOList GuaranteeFileByCustomerNumberExternalVOList { get; set; }
    }
}
