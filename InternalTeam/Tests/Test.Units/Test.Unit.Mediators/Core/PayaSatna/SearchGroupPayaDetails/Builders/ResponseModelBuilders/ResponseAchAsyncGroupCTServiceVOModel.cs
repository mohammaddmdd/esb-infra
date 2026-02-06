using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.ResponseModelBuilders
{
    [XmlRoot(ElementName = "achAsyncGroupCTServiceVO")]
    public class ResponseAchAsyncGroupCTServiceVO
    {
        [XmlElement(ElementName = "com.fanap.business.ach.valueobjects.SearchAsyncGroupCTServiceVO")]
        public List<ResponseSearchAsyncGroupCTServiceVO> SearchAsyncGroupCTServiceVO { get; set; }
    }
}