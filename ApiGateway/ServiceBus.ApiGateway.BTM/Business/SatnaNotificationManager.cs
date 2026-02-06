using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using GeneralVO = ServiceBus.ApiGateway.Core.Business.Mediator.GeneralVO;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class SatnaNotificationManager
    {
        private readonly ILogger<SatnaNotificationManager> _logger;
        private readonly Options _options;
        private readonly IRequestManager _requestManager;
        public SatnaNotificationManager(IOptions<Options> options, ILogger<SatnaNotificationManager> logger, IRequestManager requestManager)
        {
            _options = options.Value;
            _logger = logger;
            _requestManager = requestManager;
        }

        public async Task<(bool result, string Response)> Notify(string refNum)
        {
            string response = string.Empty;
            try
            {
                var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                                        <list>
                                           <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{_options.Core.IP}"" currentBranch=""{_options.Core.CurrentBranch}"" password=""{_options.Core.Password}"" username=""{_options.Core.Username}"">
                                            <usecase pattern=""approve-in-branch.txt"" subsystem=""satna"" name=""approve-in-branch"">
                                                <request no=""1"">
                                                <parameter key=""userReferenceNumber"" value=""{refNum}"" type=""constant""/>
                                                </request>
                                                <request no=""2""/>
                                            </usecase>
                                           </usecases>
                                        </list>";

                response = await _requestManager.MakeDirectCoreServiceCall(requestContent, _options.Core.Url);

                _logger.LogInformation($"Try to Send satna Notif Core Response: {response}.");

                if (string.IsNullOrWhiteSpace(response))
                    return (false, "NoResponse");


                dynamic serializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) =>
                        serializedResult = await response.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<SatnaApproveNotifModel>());

                if (serializedResult is SatnaApproveNotifModel model)
                {
                    var castModel = model;
                    return (castModel?.RsCode == "SATNA_01", response);
                }
                else
                    return (false, response);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return (false, response);
        }
    }
}
