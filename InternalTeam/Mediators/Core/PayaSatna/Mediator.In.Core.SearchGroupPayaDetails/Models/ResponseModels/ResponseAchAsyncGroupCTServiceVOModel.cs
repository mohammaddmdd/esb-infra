using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchGroupPayaDetails.Models.ResponseModels
{
    [XmlRoot(ElementName = "achAsyncGroupCTServiceVO")]
    public class ResponseAchAsyncGroupCTServiceVO
    {
        [XmlElement(ElementName = "com.fanap.business.ach.valueobjects.SearchAsyncGroupCTServiceVO")]
        public List<ResponseSearchAsyncGroupCTServiceVO> SearchAsyncGroupCTServiceVO { get; set; }
    }
}