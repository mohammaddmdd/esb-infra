using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Helpers;
using GeneralVO = ServiceBus.ApiGateway.Core.Business.Mediator.GeneralVO;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class PayaNotificationManager
    {
        private readonly ILogger<PayaNotificationManager> _logger;
        private readonly Options _options;
        private readonly IRequestManager _requestManager;
        public PayaNotificationManager(IOptions<Options> options, ILogger<PayaNotificationManager> logger, IRequestManager requestManager)
        {
            _options = options.Value;
            _logger = logger;
            _requestManager = requestManager;
        }

        public async Task<(bool result, string Response)> DoPayaSendNotif(string endoToend)
        {
            string response = string.Empty;
            try
            {
                var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                         <list version=""2"">
                                             <usecases username= ""{_options.Core.Username}""  password= ""{_options.Core.Password}"" ip=""{_options.Core.IP}"" currentBranch=""{_options.Core.CurrentBranch}"">
                                                 <usecase name=""confirm-ct-request"">
                                                     <parameter key=""endToEndId"" value=""{endoToend}"" type=""constant""/>
                                                 </usecase>
                                             </usecases>
                                         </list>";
                _logger.LogInformation($"Try to Send Paya Notif Request to Core: {requestContent}.");

                response = await _requestManager.MakeDirectCoreServiceCall(requestContent, _options.Core.Url);

                _logger.LogInformation($"Try to Send Paya Notif Core Response: {response}.");

                if (string.IsNullOrWhiteSpace(response))
                    return (false, "NoResponse");

                var resultModel = await response.XmlDeserialize<GeneralVO>();
                return (resultModel.rsCode == "ACH_01", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return (false, response);
        }
    }
}
