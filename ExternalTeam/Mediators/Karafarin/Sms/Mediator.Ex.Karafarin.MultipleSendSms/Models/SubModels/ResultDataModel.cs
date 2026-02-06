using Newtonsoft.Json;

namespace Mediator.Ex.Karafarin.MultipleSendSms.Models.SubModels
{
    public class ResultData
    {
        public string Description { get; set; }

        public string Status { get; set; }

        public long Timestamp { get; set; }

        public string TimestampStr { get; set; }

        public object TrackingCode { get; set; }

       
    }
}
