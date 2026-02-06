using ServiceBus.ApiGateway.BTM.ResponseModels;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public interface IProcessInquiryResponse
    {
        BaseInquiryServiceCallResponse IsSuccess(string reqId, TrxInquiryJobInfoConfig trxConfig, string rsCode);

        BaseInquiryServiceCallResponse IsSuccessInquiryCashinCheque(string reqId, TrxInquiryJobInfoConfig trxConfig, string rsCode);
    }
}