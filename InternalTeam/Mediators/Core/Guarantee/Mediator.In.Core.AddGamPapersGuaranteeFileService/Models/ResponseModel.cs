using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.AddGamPapersGuaranteeFileService.Models
{
    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.file.GuaranteeFileBasicInfoExternalVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "guaranteeFileNumber")]
        public string GuaranteeFileNumber { get; set; }
    }
}
