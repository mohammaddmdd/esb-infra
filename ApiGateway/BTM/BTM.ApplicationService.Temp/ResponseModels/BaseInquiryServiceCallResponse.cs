
using ServiceBus.ApiGateway.BTM.DomainModels;

namespace ServiceBus.ApiGateway.BTM.ResponseModels
{
    public class BaseInquiryServiceCallResponse
    {
        public InquiryState InquiryState { get; set; }
        public int RsCode { get; set; }

        public BaseInquiryServiceCallResponse()
        {
        }
        
        public BaseInquiryServiceCallResponse(InquiryState inquiryState, int rsCode)
        {
            InquiryState = inquiryState;
            RsCode = rsCode;
        }

        public static BaseInquiryServiceCallResponse Create(InquiryState inquiryState, int rsCode)
        {
            return new BaseInquiryServiceCallResponse(inquiryState, rsCode);
        }
    }
}
