using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Models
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
        public ChequeInquiryStatus ChequeInquiryStatus { get; set; }
    }
}

