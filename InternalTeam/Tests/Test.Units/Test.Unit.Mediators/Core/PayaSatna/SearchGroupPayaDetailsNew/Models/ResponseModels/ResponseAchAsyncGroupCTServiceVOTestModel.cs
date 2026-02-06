using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Builders.ResponseModelBuilders
{
    [XmlRoot(ElementName = "achAsyncGroupCTServiceVO")]
    public class ResponseAchAsyncGroupCTServiceVOTest
    {
        [XmlElement(ElementName = "com.fanap.business.ach.valueobjects.SearchAsyncGroupCTServiceVO")]
        public List<ResponseSearchAsyncGroupCTServiceVOTest> SearchAsyncGroupCTServiceVO { get; set; }
    }
}