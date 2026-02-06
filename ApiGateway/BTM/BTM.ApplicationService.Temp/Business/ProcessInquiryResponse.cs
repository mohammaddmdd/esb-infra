using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using System;
using System.Linq;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class ProcessInquiryResponse : IProcessInquiryResponse
    {
        private readonly ILogger<ProcessReverseResponse> _logger;
        private readonly Options _options;

        public ProcessInquiryResponse(ILogger<ProcessReverseResponse> logger, Options options)
        {
            _logger = logger;
            _options = options;
        }

        public BaseInquiryServiceCallResponse IsSuccess(string reqId, TrxInquiryJobInfoConfig trxConfig, string rsCode)
        {
            if (trxConfig.SuccessRsCodes.Any(a => a.Equals(rsCode, StringComparison.OrdinalIgnoreCase)))
            {
                _logger.LogInformation($"RId- {reqId} - ResCalc:Success - RsCode:{rsCode}");
                return BaseInquiryServiceCallResponse.Create(InquiryState.Failed, 1);
            }
            else if (trxConfig.FailedRsCodes.Any(a => a.Equals(rsCode, StringComparison.OrdinalIgnoreCase)))
            {
                return BaseInquiryServiceCallResponse.Create(InquiryState.Success, rsCode.ToSafeInt());
            }
            else
                return BaseInquiryServiceCallResponse.Create(InquiryState.Unknown, rsCode.ToSafeInt());
        }

        public BaseInquiryServiceCallResponse IsSuccessInquiryCashinCheque(string reqId, TrxInquiryJobInfoConfig trxConfig, string rsCode)
        {
            if (trxConfig.SuccessRsCodes.Any(a => a.Equals(rsCode, StringComparison.OrdinalIgnoreCase)))
            {
                _logger.LogInformation($"RId- {reqId} - ResCalc:Success - RsCode:{rsCode}");
                return BaseInquiryServiceCallResponse.Create(InquiryState.Success, 1);
            }
            else if (trxConfig.FailedRsCodes.Any(a => a.Equals(rsCode, StringComparison.OrdinalIgnoreCase)))
            {
                return BaseInquiryServiceCallResponse.Create(InquiryState.Failed, rsCode.ToSafeInt());
            }
            else
                return BaseInquiryServiceCallResponse.Create(InquiryState.Unknown, rsCode.ToSafeInt());
        }
    }
}