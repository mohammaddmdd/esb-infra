using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Helpers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Polly;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using BTM.ApplicationService.Temp.Models.InputRequestModels;
using System.Linq;
using Apache.NMS;
using BTM.ApplicationService.Temp.RequestModels;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Queue;
using BTM.ApplicationService.Temp.ResponseModels;

namespace BTM.ApplicationService.Temp.Business
{
    public interface INotifManager
    {
        Task<(bool result, string Response)> DoPayaSendNotif(string reqId, string endoToend, QueueExecutorZone requestZone, string endPointAddress, string branch = "", MetaData metadata = null);
        Task<(bool result, string Response)> DoPayaSendNotifAch(string reqId, string transactionId);
        Task<(bool result, string Response)> DoSatnaSendNotif(string reqId, string refNum, QueueExecutorZone requestZone, string endPointAddress, string branch = "", MetaData metadata = null);
        Task<(bool result, string Response)> DoChequebookInfoFile(string reqId, string fileName, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, string Response)> DoTashilatInstallmentPaymentCard(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, string Response)> DoHubTransferVerifyAcquirer(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, string Response)> DoAsyncReqNotif(string reqId, string model, QueueExecutorZone requestZone);
        Task<(bool result, string Response)> DoKowsarInstallmentPayment(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, string Response)> DoGhavaminInstallmentPayment(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, int rsCode, string Response)> DoFinalizePromissory(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, string Response)> DoPaymentAndIssueThirdPartyInsurance(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, string Response)> DoGroupPaymentDownloadAndUploadFtp(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        //Task<(bool result, string Response)> DoGroupPaymentValidateFileChecksum(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        //Task<(bool result, string Response)> DoGroupPaymentInquiry(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        //Task<(bool result, string Response)> DoGroupPaymentDownloadInquiryErrorFile(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        //Task<(bool result, string Response)> DoGroupPaymentCallBackToUser(string reqId, string model, QueueExecutorZone requestZone);
        Task<(bool result, int rsCode, string Response)> DoChakadActivation(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, int rsCode, string Response)> DoChakadChequeIssue(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, int rsCode, string Response)> DoDechargeWallet(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, int rsCode, string Response)> DoPurchaseWallet(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, int rsCode, string Response)> DoTransferWallet(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, string Response)> DoChequeIssueWithCoreRegister(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, int rsCode, string Response)> DoPromissoryFinalizeV3(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, int rsCode, string Response)> DoHovitaPromissoryFinalizeV3(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, int rsCode, string Response)> DoChakadChequeIssuePod(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);
        Task<(bool result, int rsCode, string Response)> DoChakadChequeIssueCgw(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);

        Task<(bool result,string rsCode, string Response)> DoReceiveInstallmentOffline(string reqId, QueueExecutorZone requestZone, string endPointAddress, string installmentTransactionId, string coreAccountNumber, string coreAccountType, string amount, string fileNumber, string effectiveDate, string location, MetaData metadata = null);
                
        Task<(bool result, int rsCode, string Response)> DoOpenIncapableDeposit(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress);

        Task<(bool result, string Response)> DoNewSatnaSendNotif(string reqId, string transactionId, QueueExecutorZone requestZone, string endPointAddress,string messageType, string branch = "", MetaData metadata = null);

    }

    public class NotifManager : INotifManager
    {
        private readonly ILogger<NotifManager> _logger;
        private readonly Options _options;
        private readonly IRequestManager _requestManager;
        private readonly IActiveMqHandler activeMqHandler;
        private readonly QueueConfiguration _queueConfig;
        private readonly IQueueRequestHandler _queueRequestHandler;

        public NotifManager(
            Options options,
            ILogger<NotifManager> logger,
            IRequestManager requestManager,
            IActiveMqHandler activeMqHandler,
            QueueConfiguration queueConfig,
            IQueueRequestHandler queueRequestHandler)
        {
            _options = options;
            _logger = logger;
            _requestManager = requestManager;
            this.activeMqHandler = activeMqHandler;
            _queueConfig = queueConfig;
            _queueRequestHandler = queueRequestHandler;
        }

        public async Task<(bool result, string Response)> DoPayaSendNotif(string reqId, string endoToend, QueueExecutorZone requestZone, string endPointAddress, string branch = "", MetaData metadata = null)
        {

            var response = string.Empty;
            try
            {
                var currentBranch = string.IsNullOrEmpty(branch) ? _options.Core.CurrentBranch : branch;

                var content = @"<?xml version=""1.0"" encoding=""UTF-8""?>
                                         <list version=""2"">
                                             <usecases username= ""{0}""  password= ""{1}"" ip=""{2}"" currentBranch=""{3}"" {4}>
                                                 <usecase name=""confirm-ct-request"">
                                                     <parameter key=""endToEndId"" value=""{5}"" type=""constant""/>
                                                 </usecase>
                                             </usecases>
                                         </list>";

                var requestContent = string.Format(content,
                   string.IsNullOrWhiteSpace(metadata?.CoreUserName) ? _options.Core.Username : metadata.CoreUserName,
                   string.IsNullOrWhiteSpace(metadata?.CorePassword) ? _options.Core.Password : metadata.CorePassword,
                   _options.Core.IP,
                   currentBranch,
                   string.IsNullOrWhiteSpace(metadata?.CoreClient) ? "" : metadata?.CoreClient,
                   endoToend);

                var requestLog = string.Format(content,
                    "**",
                    "**",
                    _options.Core.IP,
                    currentBranch,
                    string.IsNullOrWhiteSpace(metadata?.CoreClient) ? "" : metadata?.CoreClient,
                    endoToend);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metadata?.AccessToken))
                {
                    _logger.LogInformation($@"Request sent with accessToken : {metadata.AccessToken}");
                    requestHeader.Add("accessToken", new[] { metadata.AccessToken });
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - PayaNotif byQ Req: {requestLog}.");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post,
                        endPointAddress, requestHeader);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId - {reqId} - PayaNotif byHttpDirect Req: {requestLog}.");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress, requestHeader);

                    _logger.LogInformation($"RId - {reqId} - res : {response}.");
                }

                if (string.IsNullOrWhiteSpace(response))
                    return (false, "No Response Time Out");

                try
                {
                    var resultModel = await response.XmlDeserialize<GeneralVO>();
                    return (_options.Job.Notification.VerifyPayaNotification.SuccessRsCodes.Contains(resultModel?.rsCode), response);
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

        public async Task<(bool result, string Response)> DoPayaSendNotifAch(string reqId, string transactionId)
        {
            ResponseMessage response = null;
            try
            {
                var queueRequest = ExternalQueueRequestModel.Create(
                                            reqId,
                                            "BtmSendToDcVerifyCt",
                                            _options.ExternalQueueConfig.BtmSendToDcVerifyPaya.QueueUri,
                                            VerifyPayaRequest.Create(transactionId).ToSafeJson(),
                                            _options.ExternalQueueConfig.BtmSendToDcVerifyPaya.RequestQueue,
                                            $"{ExtensionMethods.GetCorrelationIdFirsPart(_queueConfig.EnableMultiWorkerProcess)}-verify",
                                            false,
                                            TimeSpan.FromMilliseconds(_options.DispatcherOptions.RequestTimeout),
                                            true,
                                            QueueRequestReadWrite.TextMessage,
                                            AcknowledgementMode.ClientAcknowledge,
                                            _options.ExternalQueueConfig.BtmSendToDcVerifyPaya.QueueUserName,
                                            _options.ExternalQueueConfig.BtmSendToDcVerifyPaya.QueuePassWord,
                                            consumerConcurrentCount: _options.ExternalQueueConfig.BtmSendToDcVerifyPaya.ConsumerCount,
                                            sendNmsReplyTo: true);

                queueRequest.properties = new();
                queueRequest.properties.Add(new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", reqId));

                _logger.LogInformation($"DoPayaSendNotifAch reqId: {reqId}, trxId: {transactionId}. ready to send to queue: {_options.ExternalQueueConfig.BtmSendToDcVerifyPaya.RequestQueue}");
                response = await _queueRequestHandler.ProcessQueueRequest(ExternalRequestModel.SetFromBTM(queueRequest, reqId, true));
                _logger.LogInformation($"DoPayaSendNotifAch reqId: {reqId}, trxId: {transactionId}. response from queue: {ExtensionMethods.GetCorrelationIdFirsPart(_queueConfig.EnableMultiWorkerProcess)}-verify, response: {response}");

                if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(response.Content))
                {
                    var resultData = response.Content.JsonDeserialize<EsbResponse>();
                    return (_options.Job.Notification.VerifyAchPayaNotification.SuccessRsCodes.Contains(resultData?.RsCode.ToString()) && resultData.IsSuccess, response.Content);
                }
                if ((int)HttpStatusCode.RequestTimeout == response.HttpStatusCode)
                {
                    _logger.LogInformation($"QRes Message: {response.HttpStatusCode} => {(HttpStatusCode)response.HttpStatusCode}");
                    return (false, response.Content);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (false, response.Content);
        }

        public async Task<(bool result, string Response)> DoSatnaSendNotif(string reqId, string refNum, QueueExecutorZone requestZone, string endPointAddress, string branch = "", MetaData metadata = null)
        {
            string response = string.Empty;
            try
            {
                var currentBranch = string.IsNullOrEmpty(branch) ? _options.Core.CurrentBranch : branch;

                var content = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                                        <list>
                                           <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{0}"" currentBranch=""{1}"" password=""{2}"" username=""{3}"" {4}>
                                            <usecase pattern=""approve-in-branch.txt"" subsystem=""satna"" name=""approve-in-branch"">
                                                <request no=""1"">
                                                <parameter key=""userReferenceNumber"" value=""{5}"" type=""constant""/>
                                                </request>
                                                <request no=""2""/>
                                            </usecase>
                                           </usecases>
                                        </list>";


                var requestLog = string.Format(content,
                   _options.Core.IP,
                   currentBranch,
                   "**",
                   "**",
                   string.IsNullOrWhiteSpace(metadata?.CoreClient) ? "" : metadata?.CoreClient,
                   refNum);

                var requestContent = string.Format(content,
                    _options.Core.IP,
                  currentBranch,
                  string.IsNullOrWhiteSpace(metadata?.CorePassword) ? _options.Core.Password : metadata.CorePassword,
                  string.IsNullOrWhiteSpace(metadata?.CoreUserName) ? _options.Core.Username : metadata.CoreUserName,
                  string.IsNullOrWhiteSpace(metadata?.CoreClient) ? "" : metadata.CoreClient,
                  refNum);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metadata?.AccessToken))
                {
                    _logger.LogInformation($@"Request sent with accessToken : {metadata.AccessToken}");
                    requestHeader.Add("accessToken", new[] { metadata.AccessToken });
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaNotif byQ Req: {requestLog}.");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress, requestHeader);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaNotif byHttpDirect Req: {requestLog}.");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress, requestHeader);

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
                    //return (model.RsCode == "SATNA_01" || model.RsCode == "SATNA_22" || model.RsCode == "SATNA_89", response);
                    return (_options.Job.Notification.VerifySatnaNotification.SuccessRsCodes.Contains(model.RsCode), response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId - {reqId} - " + ex.Message);
            }
            return (false, response);
        }

        public async Task<(bool result, string Response)> DoChequebookInfoFile(string reqId, string fileName, QueueExecutorZone requestZone, string endPointAddress)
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

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - ChequebookNotif byHttpDirect Req: {requestLog}.");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                if (string.IsNullOrWhiteSpace(response))
                    return (false, "NoResponse");
                try
                {
                    var resultModel = await response.XmlDeserialize<GeneralVO>();
                    //return (resultModel?.rsCode == "DE_01" || resultModel?.rsCode == "CH_78", response);
                    return (_options.Job.Notification.IranNaraChequebookInfoNotification.SuccessRsCodes.Contains(resultModel?.rsCode), response);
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

        public async Task<(bool result, string Response)> DoTashilatInstallmentPaymentCard(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try TashilatInstallmentPayCard byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try TashilatInstallmentPayCard byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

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

        public async Task<(bool result, string Response)> DoHubTransferVerifyAcquirer(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try HubTranVerifyAcq byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try HubTranVerifyAcq byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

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

        public async Task<(bool result, string Response)> DoAsyncReqNotif(string reqId, string queryString, QueueExecutorZone requestZone)
        {
            var response = string.Empty;
            bool result = false;
            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try DoAsyncReqNotif byQ Model: {queryString}.");

                    var res = await _requestManager.CallQueryStringByQeueueWithFullResponse(reqId, requestZone, HttpMethodType.Get, queryString);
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

        public async Task<(bool result, string Response)> DoKowsarInstallmentPayment(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try KowsarInstallmentPayment byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try KowsarInstallmentPayment byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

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

        public async Task<(bool result, string Response)> DoGhavaminInstallmentPayment(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try GhavaminInstallmentPayment byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try GhavaminInstallmentPayment byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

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

        public async Task<(bool result, int rsCode, string Response)> DoFinalizePromissory(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try FinalizePromissory byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try FinalizePromissory byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, result.RsCode, response);
        }

        public async Task<(bool result, string Response)> DoPaymentAndIssueThirdPartyInsurance(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try PaymentAndIssueThirdPartyInsurance byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try PaymentAndIssueThirdPartyInsurance byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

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

        public async Task<(bool result, string Response)> DoGroupPaymentDownloadAndUploadFtp(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try GroupPaymentDownloadAndUploadFtp byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try GroupPaymentDownloadAndUploadFtp byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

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

        //public async Task<(bool result, string Response)> DoGroupPaymentValidateFileChecksum(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        //{
        //    var response = string.Empty;
        //    EsbResponse result = null;

        //    try
        //    {
        //        if (_options.Btm.UseHttpRequestQueue)
        //        {
        //            _logger.LogInformation($"RId- {reqId} - Try GroupPaymentValidateFileChecksum byQ Model: {model}.");

        //            var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
        //            response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

        //            _logger.LogInformation($"RId- {reqId} - Res: {response}.");
        //        }
        //        else
        //        {
        //            _logger.LogInformation($"RId- {reqId} - Try GroupPaymentValidateFileChecksum byHttpDirect Model: {model}.");

        //            response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

        //            _logger.LogInformation($"RId- {reqId} - Res: {response} .");

        //        }
        //        if (!string.IsNullOrWhiteSpace(response))
        //            result = response.JsonDeserialize<EsbResponse>();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
        //    }
        //    return (result?.IsSuccess ?? false, response);
        //}

        //public async Task<(bool result, string Response)> DoGroupPaymentInquiry(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        //{
        //    var response = string.Empty;
        //    EsbResponse result = null;

        //    try
        //    {
        //        if (_options.Btm.UseHttpRequestQueue)
        //        {
        //            _logger.LogInformation($"RId- {reqId} - Try GroupPaymentInquiry byQ Model: {model}.");

        //            var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
        //            response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

        //            _logger.LogInformation($"RId- {reqId} - Res: {response}.");
        //        }
        //        else
        //        {
        //            _logger.LogInformation($"RId- {reqId} - Try GroupPaymentInquiry byHttpDirect Model: {model}.");

        //            response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

        //            _logger.LogInformation($"RId- {reqId} - Res: {response} .");

        //        }
        //        if (!string.IsNullOrWhiteSpace(response))
        //            result = response.JsonDeserialize<EsbResponse>();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
        //    }
        //    return (result?.IsSuccess ?? false, response);
        //}

        //public async Task<(bool result, string Response)> DoGroupPaymentDownloadInquiryErrorFile(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        //{
        //    var response = string.Empty;
        //    EsbResponse result = null;

        //    try
        //    {
        //        if (_options.Btm.UseHttpRequestQueue)
        //        {
        //            _logger.LogInformation($"RId- {reqId} - Try GroupPaymentDownloadInquiryErrorFile byQ Model: {model}.");

        //            var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
        //            response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

        //            _logger.LogInformation($"RId- {reqId} - Res: {response}.");
        //        }
        //        else
        //        {
        //            _logger.LogInformation($"RId- {reqId} - Try GroupPaymentDownloadInquiryErrorFile byHttpDirect Model: {model}.");

        //            response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

        //            _logger.LogInformation($"RId- {reqId} - Res: {response} .");

        //        }
        //        if (!string.IsNullOrWhiteSpace(response))
        //            result = response.JsonDeserialize<EsbResponse>();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
        //    }
        //    return (result?.IsSuccess ?? false, response);
        //}

        //public async Task<(bool result, string Response)> DoGroupPaymentCallBackToUser(string reqId, string model, QueueExecutorZone requestZone)
        //{
        //    ResponseMessage response = new ResponseMessage();

        //    try
        //    {
        //        var requestModel = model.JsonDeserialize<JObject>();
        //        if (requestModel.SelectToken("IsSuccess").ToSafeBool())
        //        {
        //            model = new
        //            {
        //                IsSuccess = requestModel.SelectToken("IsSuccess").ToSafeBool(),
        //                RsCode = requestModel.SelectToken("RsCode").ToSafeInt(),
        //                Message = requestModel.SelectToken("Message").ToSafeString(),
        //                ReasultData = new
        //                {
        //                    FileName = requestModel.SelectToken("FileName").ToSafeString(),
        //                    IsValidChecksum = requestModel.SelectToken("IsValidChecksum").ToSafeString(),
        //                    DateTime = requestModel.SelectToken("DateTime").ToSafeString(),
        //                    CustomerNumber = requestModel.SelectToken("CustomerNumber").ToSafeString(),
        //                    State = requestModel.SelectToken("State").ToSafeString(),
        //                    Description = requestModel.SelectToken("Description").ToSafeString(),
        //                    TotalAmount = requestModel.SelectToken("TotalAmount").ToSafeString(),
        //                    LineCount = requestModel.SelectToken("LineCount").ToSafeString(),
        //                    TotalCommissionACHAmount = requestModel.SelectToken("TotalCommissionACHAmount").ToSafeString(),
        //                    TotalCommissionSatnaAmount = requestModel.SelectToken("TotalCommissionSatnaAmount").ToSafeString()
        //                }
        //            }.ToSafeJson();
        //        }
        //        else
        //        {
        //            if(requestModel.SelectToken("ResultData.ErrorFilePath") != null && requestModel.SelectToken("ResultData.ErrorFileSize").Type != JTokenType.Null)
        //            model = new
        //            {
        //                IsSuccess = requestModel.SelectToken("IsSuccess").ToSafeBool(),
        //                RsCode = requestModel.SelectToken("RsCode").ToSafeInt(),
        //                Message = requestModel.SelectToken("Message").ToSafeString() ,
        //                ResultData = new { ErrorFilePath  = requestModel.SelectToken("ResultData.ErrorFilePath") }
        //            }.ToSafeJson();
        //            else
        //                model = new
        //                {
        //                    IsSuccess = requestModel.SelectToken("IsSuccess").ToSafeBool(),
        //                    RsCode = requestModel.SelectToken("RsCode").ToSafeInt(),
        //                    Message = requestModel.SelectToken("Message").ToSafeString(),
        //                }.ToSafeJson();
        //        }

        //        var endpointUrl = requestModel.SelectToken("CallBackUrl").ToSafeString();
        //        if (_options.Btm.UseHttpRequestQueue)
        //        {
        //            _logger.LogInformation($"RId- {reqId} - Try GroupPaymentCallBackToUser byQ Model: {model}.");

        //            response = await _requestManager.CallPostMethodByQeueueWithFullResponse(reqId, requestZone, HttpMethodType.Post, endpointUrl, model);

        //            _logger.LogInformation($"RId- {reqId} - Res: {response}.");
        //        }
        //        else
        //        {
        //            _logger.LogError("Unable to send Callback notif to user-UseHttpRequestQueue config is false!"); 
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
        //    }
        //    return ((HttpStatusCode)response.HttpStatusCode == HttpStatusCode.OK, response.Content.ToSafeJson());
        //}

        public async Task<(bool result, int rsCode, string Response)> DoChakadActivation(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try ChakadActivation byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try ChakadActivation byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, result.RsCode, response);
        }

        public async Task<(bool result, int rsCode, string Response)> DoChakadChequeIssue(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try ChakadChequeIssue byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try ChakadChequeIssue byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, result.RsCode, response);
        }

        public async Task<(bool result, int rsCode, string Response)> DoDechargeWallet(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try DechargeWallet byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try DechargeWallet byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, result.RsCode, response);
        }

        public async Task<(bool result, int rsCode, string Response)> DoPurchaseWallet(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try PurchaseWallet byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try PurchaseWallet byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, result.RsCode, response);
        }

        public async Task<(bool result, int rsCode, string Response)> DoTransferWallet(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try TransferWallet byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try TransferWallet byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, result.RsCode, response);
        }

        public async Task<(bool result, string Response)> DoChequeIssueWithCoreRegister(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            try
            {
                var inputRequestModel = model.JsonDeserialize<InputRequestModel>();

                #region AccountOwnerJoins

                var accountOwnerNames = string.Empty;
                var accountOwnerIdCodes = string.Empty;
                var accountOwnerShahabIds = string.Empty;
                var accountOwnerIdentifierTypes = string.Empty;
                if (inputRequestModel.AccountOwners != null && inputRequestModel.AccountOwners.Any(accountOwner => !string.IsNullOrWhiteSpace(accountOwner.AccountOwnerName)))
                {
                    accountOwnerNames = string.Join("#", inputRequestModel.AccountOwners.Select(accountOwner => accountOwner.AccountOwnerName));
                }
                if (inputRequestModel.AccountOwners != null && inputRequestModel.AccountOwners.Any(accountOwner => !string.IsNullOrWhiteSpace(accountOwner.AccountOwnerIdCode)))
                {
                    accountOwnerIdCodes = string.Join("#", inputRequestModel.AccountOwners.Select(accountOwner => accountOwner.AccountOwnerIdCode));
                }
                if (inputRequestModel.AccountOwners != null && inputRequestModel.AccountOwners.Any(accountOwner => !string.IsNullOrWhiteSpace(accountOwner.AccountOwnerShahabId)))
                {
                    accountOwnerShahabIds = string.Join("#", inputRequestModel.AccountOwners.Select(accountOwner => accountOwner.AccountOwnerShahabId));
                }
                if (inputRequestModel.AccountOwners != null && inputRequestModel.AccountOwners.Any(accountOwner => !string.IsNullOrWhiteSpace(accountOwner.AccountOwnerIdentifierType)))
                {
                    accountOwnerIdentifierTypes = string.Join("#", inputRequestModel.AccountOwners.Select(accountOwner => accountOwner.AccountOwnerIdentifierType));
                }

                #endregion

                #region ReceiverJoins

                var receiverNames = string.Empty;
                var receiverIdCodes = string.Empty;
                var receiverShahabIds = string.Empty;
                var receiverIdentifierTypes = string.Empty;
                if (inputRequestModel.Receivers != null && inputRequestModel.Receivers.Any(receiver => !string.IsNullOrWhiteSpace(receiver.ReceiverName)))
                {
                    receiverNames = string.Join("#", inputRequestModel.Receivers.Select(receiver => receiver.ReceiverName));
                }
                if (inputRequestModel.Receivers != null && inputRequestModel.Receivers.Any(receiver => !string.IsNullOrWhiteSpace(receiver.ReceiverIdCode)))
                {
                    receiverIdCodes = string.Join("#", inputRequestModel.Receivers.Select(receiver => receiver.ReceiverIdCode));
                }
                if (inputRequestModel.Receivers != null && inputRequestModel.Receivers.Any(receiver => !string.IsNullOrWhiteSpace(receiver.ReceiverShahabId)))
                {
                    receiverShahabIds = string.Join("#", inputRequestModel.Receivers.Select(receiver => receiver.ReceiverShahabId));
                }
                if (inputRequestModel.Receivers != null && inputRequestModel.Receivers.Any(receiver => !string.IsNullOrWhiteSpace(receiver.ReceiverIdentifierType)))
                {
                    receiverIdentifierTypes = string.Join("#", inputRequestModel.Receivers.Select(receiver => receiver.ReceiverIdentifierType));
                }

                #endregion

                #region SignerJoins

                var signerNames = string.Empty;
                var signerIdCodes = string.Empty;
                var signerShahabIds = string.Empty;
                var legalStamps = string.Empty;
                var signers = string.Empty;
                var signerIdentifierTypes = string.Empty;
                if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => !string.IsNullOrWhiteSpace(signer.SignerName)))
                {
                    signerNames = string.Join("#", inputRequestModel.Signers.Select(signer => signer.SignerName));
                }
                if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => !string.IsNullOrWhiteSpace(signer.SignerIdCode)))
                {
                    signerIdCodes = string.Join("#", inputRequestModel.Signers.Select(signer => signer.SignerIdCode));
                }
                if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => !string.IsNullOrWhiteSpace(signer.SignerShahabId)))
                {
                    signerShahabIds = string.Join("#", inputRequestModel.Signers.Select(signer => signer.SignerShahabId));
                }
                if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => signer.LegalStamp != null))
                {
                    legalStamps = string.Join("#", inputRequestModel.Signers.Select(signer => signer.LegalStamp?.ToString().ToLower()));
                }
                if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => signer.Signer != null))
                {
                    signers = string.Join("#", inputRequestModel.Signers.Select(signer => signer.Signer?.ToString().ToLower()));
                }
                if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => !string.IsNullOrWhiteSpace(signer.SignerIdentifierType)))
                {
                    signerIdentifierTypes = string.Join("#", inputRequestModel.Signers.Select(signer => signer.SignerIdentifierType));
                }

                #endregion

                var content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{_options.Core.Username}"" password=""{_options.Core.Password}"" ip=""{_options.Core.IP}"" currentBranch=""{_options.Core.CurrentBranch}"">
                            <usecase name=""persist-elec-cheque-response"">
                                <parameter key=""accountOwnerName"" value=""{accountOwnerNames}"" type=""constant""/>
                                <parameter key=""accountOwnerIdCode"" value=""{accountOwnerIdCodes}"" type=""constant""/>
                                <parameter key=""accountOwnerShahabId"" value=""{accountOwnerShahabIds}"" type=""constant""/>
                                <parameter key=""accountOwnerIdentifierType"" value=""{accountOwnerIdentifierTypes}"" type=""constant""/>
                                <parameter key=""receiverName"" value=""{receiverNames}"" type=""constant""/>
                                <parameter key=""receiverIdCode"" value=""{receiverIdCodes}"" type=""constant""/>
                                <parameter key=""receiverShahabId"" value=""{receiverShahabIds}"" type=""constant""/>
                                <parameter key=""receiverIdentifierType"" value=""{receiverIdentifierTypes}"" type=""constant""/>
                                <parameter key=""signerName"" value=""{signerNames}"" type=""constant""/>
                                <parameter key=""signerIdCode"" value=""{signerIdCodes}"" type=""constant""/>
                                <parameter key=""signerShahabId"" value=""{signerShahabIds}"" type=""constant""/>
                                <parameter key=""legalStamp"" value=""{legalStamps}"" type=""constant""/>
                                <parameter key=""signer"" value=""{signers}"" type=""constant""/>
                                <parameter key=""signerIdentifierType"" value=""{signerIdentifierTypes}"" type=""constant""/>
                                <parameter key=""serialNo"" value=""{inputRequestModel.SerialNo}"" type=""constant""/>
                                <parameter key=""seriesNo"" value=""{inputRequestModel.SeriesNo}"" type=""constant""/>
                                <parameter key=""fromIban"" value=""{inputRequestModel.FromIban}"" type=""constant""/>
                                <parameter key=""Amount"" value=""{inputRequestModel.Amount}"" type=""constant""/>
                                <parameter key=""dueDate"" value=""{inputRequestModel.DueDate}"" type=""constant""/>
                                <parameter key=""description"" value=""{inputRequestModel.Description}"" type=""constant""/>
                                <parameter key=""toIban"" value=""{inputRequestModel.ToIban}"" type=""constant""/>
                                <parameter key=""brancheCode"" value=""{inputRequestModel.BrancheCode}"" type=""constant""/>
                                <parameter key=""chequeType"" value=""{inputRequestModel.ChequeType}"" type=""constant""/>
                                <parameter key=""chequeMedia"" value=""{inputRequestModel.ChequeMedia}"" type=""constant""/>
                                <parameter key=""currency"" value=""{inputRequestModel.Currency}"" type=""constant""/>
                                <parameter key=""reason"" value=""{inputRequestModel.Reason}"" type=""constant""/>
                                <parameter key=""sayadNo"" value=""{inputRequestModel.SayadId}"" type=""constant""/>
                            </usecase>
                        </usecases>
                    </list>";

                var requestLog = string.Format(content,
                    "**",
                    "**",
                    _options.Core.IP,
                    _options.Core.CurrentBranch);

                var requestHeader = new Dictionary<string, string[]>();
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - ChequeIssueWithCoreRegisterNotif byQ Req: {requestLog}.");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, content, requestZone, HttpMethodType.Post, endPointAddress, requestHeader);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId - {reqId} - ChequeIssueWithCoreRegisterNotif byHttpDirect Req: {requestLog}.");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, content, endPointAddress);

                    _logger.LogInformation($"RId - {reqId} - res : {response}.");
                }

                if (string.IsNullOrWhiteSpace(response))
                    return (false, "No Response Time Out");

                try
                {
                    var resultModel = await response.XmlDeserialize<GeneralVO>();
                    return (_options.Job.Notification.ChequeIssueWithCoreRegisterNotification.SuccessRsCodes.Contains(resultModel?.rsCode), response);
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

        public async Task<(bool result, int rsCode, string Response)> DoPromissoryFinalizeV3(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try PromissoryFinalize byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try PromissoryFinalize byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, result.RsCode, response);
        }

        public async Task<(bool result, int rsCode, string Response)> DoHovitaPromissoryFinalizeV3(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try HovitaPromissoryFinalizeV3 byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try HovitaPromissoryFinalizeV3 byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, result.RsCode, response);
        }

        public async Task<(bool result, int rsCode, string Response)> DoChakadChequeIssuePod(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try ChakadChequeIssuePod byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try ChakadChequeIssuePod byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, (int)result?.RsCode, response);
        }
        public async Task<(bool result, string rsCode, string Response)> DoReceiveInstallmentOffline(string reqId, QueueExecutorZone requestZone, string endPointAddress, string installmentTransactionId, string coreAccountNumber, string coreAccountType, string amount, string fileNumber, string effectiveDate, string location, MetaData metadata = null)
        {
            string response = string.Empty;
            try
            {

                var content = @"<?xml version=""1.0"" encoding=""UTF-8""?>
                         <list version=""2"">
                             <usecases username=""{0}"" password=""{1}"" ip=""{2}"" currentBranch=""{3}"">
                                 <usecase name=""receive-installment-offline""  transactionId=""{4}"">
                                     <parameter key=""glEntity"" value=""{5}""/>
                                     <parameter key=""type"" value=""{6}""/>
                                     <parameter key=""amount"" value=""{7}""/>
                                     <parameter key=""fileNumber"" value=""{8}""/>
                                     <parameter key=""effectiveDate"" value=""{9}""/>
                                     <parameter key=""location"" value=""{10}""/>
                                 </usecase>
                             </usecases>
                         </list>";


                var requestLog = string.Format(content,
                   "***",
                   "***",
                    _options.Core.IP,
                    _options.Core.CurrentBranch,
                    installmentTransactionId,
                    coreAccountNumber,
                    coreAccountType,
                    amount,
                    fileNumber,
                   effectiveDate,
                   location);

                var requestContent = string.Format(content,
                   _options.Core.Username,
                    _options.Core.Password,
                    _options.Core.IP,
                    _options.Core.CurrentBranch,
                    installmentTransactionId,
                    coreAccountNumber,
                    coreAccountType,
                    amount,
                    fileNumber,
                   effectiveDate,
                   location);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metadata?.AccessToken))
                {
                    _logger.LogInformation($@"Request sent with accessToken : {metadata.AccessToken}");
                    requestHeader.Add("accessToken", new[] { metadata.AccessToken });
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaNotif byQ Req: {requestLog}.");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress, requestHeader);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaNotif byHttpDirect Req: {requestLog}.");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress, requestHeader);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                if (string.IsNullOrWhiteSpace(response))
                    return (false, "804", "No Response Time Out");

                dynamic serializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializedResult = await response.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ReceiveInstallmentOfflineResponseModel>());

                if (serializedResult is ReceiveInstallmentOfflineResponseModel model)
                    //return (model.RsCode == "SATNA_01" || model.RsCode == "SATNA_22" || model.RsCode == "SATNA_89", response);
                    return (_options.Job.Notification.ReceiveInstallmentOfflineNotification.SuccessRsCodes.Contains(model.SearchLoanFileVO.RsCode), model.SearchLoanFileVO.RsCode, response);
                else if (serializedResult is GeneralVO coreException)
                    return (_options.Job.Notification.ReceiveInstallmentOfflineNotification.SuccessRsCodes.Contains(coreException.rsCode), coreException.rsCode, response);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId - {reqId} - " + ex.Message);
            }
            return (false, "0", response);
        }

        public async Task<(bool result, int rsCode, string Response)> DoChakadChequeIssueCgw(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;

            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try ChakadChequeIssueCgw byQ Model: {model}.");

                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);

                    _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try ChakadChequeIssueCgw byHttpDirect Model: {model}.");

                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);

                    _logger.LogInformation($"RId- {reqId} - Res: {response} .");

                }
                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, (int)result?.RsCode, response);
        }
    
        public async Task<(bool result, int rsCode, string Response)> DoOpenIncapableDeposit(string reqId, string model, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            EsbResponse result = null;
            try
            {
                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Try OpenIncapableDeposit byQ Model: {model}.");
                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointAddress}"), model, _options.Esb.ApiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointAddress }, header);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Try OpenIncapableDeposit byHttpDirect Model: {model}.");
                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointAddress, HttpMethod.Post);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}.");
                if (!string.IsNullOrWhiteSpace(response))
                {
                    result = response.JsonDeserialize<EsbResponse>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (result?.IsSuccess ?? false, result.RsCode, response);
        }

        public async Task<(bool result, string Response)> DoNewSatnaSendNotif(string reqId, string transactionId, QueueExecutorZone requestZone, string endPointAddress,string messageType, string branch = "", MetaData metadata = null)
        {
            ResponseMessage response = null;
            try
            {
                var queueRequest = ExternalQueueRequestModel.Create(
                                            reqId,
                                            $"BtmSendSatnaVerify{messageType}",
                                            _options.ExternalQueueConfig.BtmSendToSatnaVerify.QueueUri,
                                            VerifySatnaRequest.Create(transactionId, messageType).ToSafeJson(),
                                            _options.ExternalQueueConfig.BtmSendToSatnaVerify.RequestQueue,
                                            $"{ExtensionMethods.GetCorrelationIdFirsPart(_queueConfig.EnableMultiWorkerProcess)}-verify{messageType}",
                                            false,
                                            TimeSpan.FromMilliseconds(_options.DispatcherOptions.RequestTimeout),
                                            true,
                                            QueueRequestReadWrite.TextMessage,
                                            AcknowledgementMode.ClientAcknowledge,
                                            _options.ExternalQueueConfig.BtmSendToSatnaVerify.QueueUserName,
                                            _options.ExternalQueueConfig.BtmSendToSatnaVerify.QueuePassWord,
                                            consumerConcurrentCount: _options.ExternalQueueConfig.BtmSendToSatnaVerify.ConsumerCount,
                                            sendNmsReplyTo: true);

                queueRequest.properties =
                [
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", reqId),
                ];

                _logger.LogDebug($"DoSendNewSatna{messageType}Notif reqId: {reqId}, trxId: {transactionId}. ready to send to queue: {_options.ExternalQueueConfig.BtmSendToSatnaVerify.RequestQueue}");
                response = await _queueRequestHandler.ProcessQueueRequest(ExternalRequestModel.SetFromBTM(queueRequest, reqId, true));
                _logger.LogDebug($"DoSendNewSatna{messageType}Notif reqId: {reqId}, trxId: {transactionId}. response from queue: {ExtensionMethods.GetCorrelationIdFirsPart(_queueConfig.EnableMultiWorkerProcess)}-verify{messageType}, response: {response}");

                if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(response.Content))
                {
                    var resultData = response.Content.JsonDeserialize<EsbResponse>();
                    return (_options.Job.Notification.VerifyAchPayaNotification.SuccessRsCodes.Contains(resultData?.RsCode.ToString()) && resultData.IsSuccess, response.Content);
                }
                if ((int)HttpStatusCode.RequestTimeout == response.HttpStatusCode)
                {
                    _logger.LogInformation($"QRes Message: {response.HttpStatusCode} => {(HttpStatusCode)response.HttpStatusCode}");
                    return (false, response.Content);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return (false, response.Content);
        }
    }
}
