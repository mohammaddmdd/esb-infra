using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAllExceptionCodes.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.samat.ExceptionCodeVO")]
    public class ExceptionCodeVO : GeneralVO
    {
        [XmlElement(ElementName = "numberCode")]
        public string NumberCode { get; set; }
        [XmlElement(ElementName = "value")]
        public string Name { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }

    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.samat.ExceptionCodeVO")]
        public List<ExceptionCodeVO> ExceptionCodeVO { get; set; }
    }
}