using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.PersonalAccessible.Models.ResponseModels
{
    [XmlRoot(ElementName = "accessibleUseCaseServiceVOList")]
    public class ResponseAccessibleUseCaseService
    {
        [XmlElement(ElementName = "com.fanap.business.management.valueobjects.SharedSystemOperationVO")]
        public List<ResponseSharedSystemOperation> SharedSystemOperation { get; set; }
    }
}
