using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAllGuarantorCasesByCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.file.file.LoanFileStatusInformationVO")]
    public class LoanFileStatusInformation
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "grantDate")]
        public string GrantDate { get; set; }
        [XmlElement(ElementName = "approvedAmount")]
        public string ApprovedAmount { get; set; }
    }

    [XmlRoot(ElementName = "loanFileInformations")]
    public class LoanFileInformations
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.uivo.file.file.LoanFileStatusInformationVO")]
        public List<LoanFileStatusInformation> LoanFileStatusInformation { get; set; }
    }


    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.file.file.LoanFileStatusVOByCustomerNumber")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "totalCount")]
        public string TotalCount { get; set; }
        [XmlElement(ElementName = "loanFileInformations")]
        public LoanFileInformations LoanFileInformations { get; set; }
        
    }

}