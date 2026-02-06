using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public interface INotifManager
    {
        Task<(bool result, string Response)> DoPayaSendNotif(string reqId, string endoToend, ActiveMqQueueName requestZone, string branch = "");
        Task<(bool result, string Response)> DoSatnaSendNotif(string reqId, string refNum, ActiveMqQueueName requestZone, string branch = "");
        Task<(bool result, string Response)> DoChequebookInfoFile(string reqId, string fileName, ActiveMqQueueName requestZone);
        Task<(bool result, string Response)> DoTashilatInstallmentPaymentCard(string reqId, string model, ActiveMqQueueName requestZone);
        Task<(bool result, string Response)> DoHubTransferVerifyAcquirer(string reqId, string model, ActiveMqQueueName requestZone);
        Task<(bool result, string Response)> DoAsyncReqNotif(string reqId, string model, ActiveMqQueueName requestZone);
    }

    public class NotifManager : INotifManager
    {
        private readonly ILogger<NotifManager> _logger;
        private readonly Options _options;
        private readonly IRequestManager _requestManager;

        public NotifManager(IOptions<Options> options, ILogger<NotifManager> logger, IRequestManager requestManager)
        {
            _options = options.Value;
            _logger = logger;
            _requestManager = requestManager;
        }

        public async Task<(bool result, string Response)> DoPayaSendNotif(string reqId, string endoToend, ActiveMqQueueName requestZone,string branch ="")
        {

            string response = string.Empty;
            try
            {
                var currentBranch = string.IsNullOrEmpty(branch) ? _options.Core.CurrentBranch : branch;

                var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                         <list version=""2"">
                                             <usecases username= ""{_options.Core.Username}""  password= ""{_options.Core.Password}"" ip=""{_options.Core.IP}"" currentBranch=""{currentBranch}"">
                                                 <usecase name=""confirm-ct-request"">
                                                     <parameter key=""endToEndId"" value=""{endoToend}"" type=""constant""/>
                                                 </usecase>
                                             </usecases>
                                         </list>";

                var requestLog = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                         <list version=""2"">
                                             <usecases username= ""**""  password= ""**"" ip=""{_options.Core.IP}"" currentBranch=""{currentBranch}"">
                                                 <usecase name=""confirm-ct-request"">
                                                     <parameter key=""endToEndId"" value=""{endoToend}"" type=""constant""/>
                                                 </usecase>
                                             </usecases>
                                         </list>";

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - PayaNotif byQ Req: {requestLog}.");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, _options.Core.Url);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId - {reqId} - PayaNotif byHttpDirect Req: {requestLog}.");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId,requestContent, _options.Core.Url);

                    _logger.LogInformation($"RId - {reqId} - res : {response}.");
                }

                if (string.IsNullOrWhiteSpace(response))
                    return (false, "No Response Time Out");

                try
                {
                    var resultModel = await response.XmlDeserialize<GeneralVO>();
                    return (resultModel?.rsCode == "ACH_01" || resultModel?.rsCode == "ACH_40" || resultModel?.rsCode == "ACH_41", response);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (false, response);
        }

        public async Task<(bool result, string Response)> DoSatnaSendNotif(string reqId, string refNum, ActiveMqQueueName requestZone,string branch ="")
        {
            string response = string.Empty;
            try
            {
                var currentBranch = string.IsNullOrEmpty(branch) ? _options.Core.CurrentBranch : branch;

                var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                                        <list>
                                           <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{_options.Core.IP}"" currentBranch=""{currentBranch}"" password=""{_options.Core.Password}"" username=""{_options.Core.Username}"">
                                            <usecase pattern=""approve-in-branch.txt"" subsystem=""satna"" name=""approve-in-branch"">
                                                <request no=""1"">
                                                <parameter key=""userReferenceNumber"" value=""{refNum}"" type=""constant""/>
                                                </request>
                                                <request no=""2""/>
                                            </usecase>
                                           </usecases>
                                        </list>";

                var requestLog = $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                                        <list>
                                           <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{_options.Core.IP}"" currentBranch=""{currentBranch}"" password=""**"" username=""**"">
                                            <usecase pattern=""approve-in-branch.txt"" subsystem=""satna"" name=""approve-in-branch"">
                                                <request no=""1"">
                                                <parameter key=""userReferenceNumber"" value=""{refNum}"" type=""constant""/>
                                                </request>
                                                <request no=""2""/>
                                            </usecase>
                                           </usecases>
                                        </list>";

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaNotif byQ Req: {requestLog}.");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, _options.Core.Url);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaNotif byHttpDirect Req: {requestLog}.");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId,requestContent, _options.Core.Url);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                if (string.IsNullOrWhiteSpace(response))
                    return (false, "No Response Time Out");

                dynamic serializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializedResult = await response.XmlDeserialize<SatnaGeneralVo>())
                    .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<SatnaApproveNotifModel>());

                if (serializedResult is SatnaApproveNotifModel model)
                    return (model.RsCode == "SATNA_01" || model.RsCode == "SATNA_22" || model.RsCode == "SATNA_89", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId - {reqId} - " + ex.Message);
            }
            return (false, response);
        }

        public async Task<(bool result, string Response)> DoChequebookInfoFile(string reqId, string fileName, ActiveMqQueueName requestZone)
        {
            string response = string.Empty;
            try
            {
                var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                         <list version=""2"">
                                             <usecases username= ""{_options.Core.Username}""  password= ""{_options.Core.Password}"" ip=""{_options.Core.IP}""  currentBranch=""{_options.Core.CurrentBranch}"">
                                               <usecase name=""persist-chequebook-info-file-name"">
                                                  <parameter key=""fileName"" value=""{fileName}"" type=""constant""/>
                                               </usecase>
                                             </usecases>
                                         </list>";

                var requestLog = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                         <list version=""2"">
                                             <usecases username= ""**""  password= ""**"" ip=""{_options.Core.IP}""  currentBranch=""{_options.Core.CurrentBranch}"">
                                               <usecase name=""persist-chequebook-info-file-name"">
                                                  <parameter key=""fileName"" value=""{fileName}"" type=""constant""/>
                                               </usecase>
                                             </usecases>
                                         </list>";

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - ChequebookNotif byQ Req: {requestLog}.");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, _options.Core.Url);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - ChequebookNotif byHttpDirect Req: {requestLog}.");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId,requestContent, _options.Core.Url);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                if (string.IsNullOrWhiteSpace(response))
                    return (false, "NoResponse");
                try
                {
                    var resultModel = await response.XmlDeserialize<GeneralVO>();
                    return (resultModel?.rsCode == "DE_01" || resultModel?.rsCode == "CH_78", response);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"RId- {reqId} - " + ex.Message, ex);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (false, response);
        }

        public async Task<(bool result, string Response)> DoTashilatInstallmentPaymentCard(string reqId, string model, ActiveMqQueueName requestZone)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try TashilatInstallmentPayCard byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId,new Uri($"{_options.Esb.TashilatInstallmentPaymentCardUrl}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = _options.Esb.TashilatInstallmentPaymentCardUrl }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try TashilatInstallmentPayCard byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId,model, _options.Esb.TashilatInstallmentPaymentCardUrl, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, response);
        }

        public async Task<(bool result, string Response)> DoHubTransferVerifyAcquirer(string reqId, string model, ActiveMqQueueName requestZone)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try HubTranVerifyAcq byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{_options.Esb.HubTransferVerifyAcquirerUrl}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = _options.Esb.HubTransferVerifyAcquirerUrl }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try HubTranVerifyAcq byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, _options.Esb.HubTransferVerifyAcquirerUrl, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, response);
        }

        public async Task<(bool result, string Response)> DoAsyncReqNotif(string reqId, string queryString, ActiveMqQueueName requestZone)
        {
            var response = string.Empty;
            bool result = false;
            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try DoAsyncReqNotif byQ Model: {queryString}.");

                    var res = await _requestManager.CallQueryStringByQeueueWithFullResponse(reqId, requestZone, HttpMethodType.Get,queryString);
                    response = res.Content;
                    result = res.HttpStatusCode == 200;

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try DoAsyncReqNotif byHttpDirect Model: {queryString}.");

                    var res = await _requestManager.DirectQueryStringServiceCall(reqId, queryString);
                    response = await res.Content.ReadAsStringAsync();
                    result = res.StatusCode == HttpStatusCode.OK;
                    _logger.LogInformation($"RId- {reqId} -DoAsyncReqNotif Res: {response} .");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result, response);
        }
    }

}
