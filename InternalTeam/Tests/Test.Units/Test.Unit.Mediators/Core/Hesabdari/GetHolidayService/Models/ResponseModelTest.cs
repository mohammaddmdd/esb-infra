using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Hesabdari.GetHolidayService.Models
{
    [XmlRoot(ElementName = "holidayServiceVO")]
    public class HolidayServiceVO
    {
        [XmlElement(ElementName = "isHoliday")]
        public bool IsHoliday { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.HolidayServiceResultVO")]
    public class ResponseModelTest: GeneralVO
    {
        [XmlElement(ElementName = "holidayServiceVO")]
        public HolidayServiceVO HolidayServiceVO { get; set; }
    }
}
