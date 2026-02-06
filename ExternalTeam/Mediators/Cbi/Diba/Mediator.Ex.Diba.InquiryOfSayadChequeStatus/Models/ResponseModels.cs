using Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Models.SubModels;

namespace Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Models
{
    public class DibaResponse
    {
        public RequestData RequestData { get; set; }
        public ResponseData ResponseData { get; set; }
    }

    public class RequestData
    {
        public string ChequeSerial { get; set; }
    }

    public class ResponseData
    {
        public string TrackId { get; set; }
        public string ChequeSerial { get; set; }
        public string TimeStamp { get; set; }
        public ResponseChequeInquiryStatus ChequeInquiryStatus { get; set; }
    }
}

