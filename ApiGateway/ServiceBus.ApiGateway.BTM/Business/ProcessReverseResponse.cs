using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class ProcessReverseResponse : IProcessReverseResponse
    {
        private readonly ILogger<ProcessReverseResponse> _logger;
        private readonly Options _options;
        public ProcessReverseResponse(ILogger<ProcessReverseResponse> logger, IOptions<Options> options)
        {
            _logger = logger;
            _options = options.Value;
        }

        public BaseServiceCallResponse IsSuccess(string reqId, TrxReverseJobInfoConfig trxConfig, string rsCode,  DateTime trxDateTime, DateTime? reverseDateTime=null)
        {
            if (trxConfig.SuccessRsCodes.Any(a => a.Equals(rsCode, StringComparison.OrdinalIgnoreCase)))
            {
                _logger.LogInformation($"RId- {reqId} - ResCalc:Success - RsCode:{rsCode}");
                return BaseServiceCallResponse.Create(true, 1);
            }

            if (trxConfig.WaitingSkipRsCodes.Any(a => a.Equals(rsCode, StringComparison.OrdinalIgnoreCase)))
            {
                reverseDateTime = reverseDateTime ?? DateTime.Now;

                var minutes = trxConfig.SkipTime == 0 ? _options.Job.ReverseJobInfo.NotSettedTrxCareTime : trxConfig.SkipTime;
                var skipTime = trxDateTime.AddMinutes(minutes);
                if (skipTime < reverseDateTime.GetValueOrDefault())
                {
                    _logger.LogInformation($"RId- {reqId} - ResCalc:SkipSuccess - RsCode:{rsCode} - trxTime:{trxDateTime:yyyy/MM/dd HH:mm:ss} after:{(reverseDateTime.GetValueOrDefault()- trxDateTime).TotalMinutes}m SendRevTime:{reverseDateTime:yyyy/MM/dd HH:mm:ss}");
                    return BaseServiceCallResponse.Create(true, 2153);
                }

                _logger.LogInformation($"RId- {reqId} - ResCalc:SkipWait - RsCode:{rsCode} - trxTime:{trxDateTime:yyyy/MM/dd HH:mm:ss} after:{(skipTime-reverseDateTime.GetValueOrDefault()).TotalMinutes}m SendRevTime:{reverseDateTime:yyyy/MM/dd HH:mm:ss}");
                return BaseServiceCallResponse.Create(false, 2154);
            }

            _logger.LogInformation($"RId- {reqId} - ResCalc:failed - RsCode:{rsCode}");

            int resRsCode;
            switch (rsCode?.ToLower())
            {
                case "timeout":
                case "804":
                    {
                        resRsCode = 804;
                        break;
                    }
                default:
                    {
                        resRsCode = 0;
                        break;
                    }
            }
            return BaseServiceCallResponse.Create(false, resRsCode);
        }

        private (bool isBadInput, string param) InputValidation(TrxReverseJobInfoConfig trxConfig, string rsCode, DateTime trxDateTime)
        {
            if (trxConfig == null)
                return (false, "TrxConfig");
            if (string.IsNullOrEmpty(rsCode))
                return (false, "RsCode");
            if (trxDateTime == DateTime.MinValue)
                return (false, "TrxDateTime");

            return (true, string.Empty);
        }
    }
}
