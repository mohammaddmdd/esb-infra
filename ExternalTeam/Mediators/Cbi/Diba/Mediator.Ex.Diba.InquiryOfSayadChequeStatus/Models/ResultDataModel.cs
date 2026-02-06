using Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Models
{
    public class ResultData
    {
        public string TrackId { get; set; }

        public string ChequeSerial { get; set; }

        public string TimeStamp { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultChequeInquiryStatus ChequeInquiryStatus { get; set; }

        public static ResultData Set(ResponseData data)
        {
            if (data == null)
                return null;

            return new ResultData
            {
                ChequeInquiryStatus = ResultChequeInquiryStatus.Set(data.ChequeInquiryStatus),
                ChequeSerial = data.ChequeSerial,
                TrackId = data.TrackId,
                TimeStamp = data.TimeStamp
            };
        }
    }
}
