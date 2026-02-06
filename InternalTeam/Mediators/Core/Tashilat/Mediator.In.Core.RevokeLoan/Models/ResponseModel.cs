using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Core.RevokeLoan.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
    public class SearchLoanFileVO : GeneralVO
    {
        [XmlElement(ElementName = "installmentVOs")]
        public string InstallmentVOs { get; set; }
    }
    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public SearchLoanFileVO SearchLoanFileVO { get; set; }
    }
}
