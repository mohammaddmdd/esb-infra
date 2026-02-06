using System;
using System.Linq;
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
using System.Collections.Generic;
using BTM.ApplicationService.Temp.Helpers;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class ReverseHandler : IReverseHandler
    {
        private readonly ILogger<ReverseHandler> _logger;
        private readonly Options _options;
        private readonly IRequestManager _requestManager;
        private readonly IProcessReverseResponse _processServiceCall;

        public ReverseHandler(Options options, ILogger<ReverseHandler> logger, IRequestManager requestManager, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _requestManager = requestManager;
            _processServiceCall = processServiceCall;
        }

        public async Task<string> SendReverseByBillSerial(string reqId, string billSerialNumber, QueueExecutorZone reqZone, string endPointAddress, string branch = "", MetaData metaData = null)
        {
            var response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev billNum: {billSerialNumber}");
                var content =
                @"<list>
                        <usecases username=""{0}"" password=""{1}"" ip=""{2}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{3}"">
                            <usecase subsystem=""deposit"" pattern=""cancel-deposit-transactions.txt"" name=""cancel-deposit-transactions"">
                                <request no=""1""/>
                                <request no=""2""/>
                                <request no=""3"">
                                <parameter key=""transferMoneyBill"" value=""{4}"" type=""constant""/>
                                </request>
                            </usecase>
                        </usecases>
                    </list>";

                var username = _options.Core.Username;
                var password = _options.Core.Password;

                if (!string.IsNullOrEmpty(metaData?.CoreUserName) && !string.IsNullOrEmpty(metaData?.CorePassword))
                {
                    username = metaData?.CoreUserName;
                    password = metaData?.CorePassword;
                }

                var currentBranch = string.IsNullOrEmpty(branch) ? _options.Core.CurrentBranch : branch;
                var requestContent = string.Format(content, username, password, _options.Core.IP, currentBranch, billSerialNumber);
                var requestLog = string.Format(content, "**", "**", _options.Core.IP, currentBranch, billSerialNumber);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metaData?.AccessToken))
                {
                    requestHeader.Add("accessToken", new[] { metaData.AccessToken });
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, reqZone, HttpMethodType.Post, endPointAddress, requestHeader);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect: {requestLog}");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress, requestHeader);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return response;
        }

        public async Task<TransactionCodeResponseModel> FillTransactionCode(string reqId, string reqTrxId, QueueExecutorZone reqZone, DateTime insertDateTime, string endPointAddress, MetaData metaData = null)
        {
            var result = new TransactionCodeResponseModel();
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Get TrxCode. TrxId: {reqTrxId}.");

                var getTransactionCodeResponse = await SendRequestCoreByTid(reqId, reqTrxId, reqZone, "service-transaction-inquiry",
                    endPointAddress, null, metaData);
                if (!string.IsNullOrWhiteSpace(getTransactionCodeResponse))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async (cancellationToken) => serializedResult = await getTransactionCodeResponse.XmlDeserialize<GeneralVO>())
                        .ExecuteAsync(async () => serializedResult = await getTransactionCodeResponse.XmlDeserialize<ServiceTransactionReturnVO>());

                    switch (serializedResult)
                    {
                        case ServiceTransactionReturnVO model:
                            {
                                result.TrxCode = model.TransactionNumber;
                                result.ErrorCode = model.RsCode;
                                result.Message = model.ErrorMessage;
                                break;
                            }
                        case GeneralVO generalModel:
                            {
                                result.ErrorCode = generalModel.rsCode;
                                result.Message = generalModel.errorMessage;
                                break;
                            }
                        default: break;
                    }
                }
                else
                {
                    result.RsCode = 804;
                    result.Message = "No Response from Service TrxCode";
                    result.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.FillTrxCode, result.ErrorCode, insertDateTime);
                result.IsSuccess = serviceCallValidate.IsSuccess;
                result.RsCode = serviceCallValidate.RsCode;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return result;
        }

        public async Task<ReverseByTrxCodeResponseModel> SendReverseByTrxCode(string reqId, string trxCode, QueueExecutorZone reqZone, DateTime insertDateTime, string endPointAddress, string branch = "", MetaData metaData = null)
        {
            var response = string.Empty;
            var result = new ReverseByTrxCodeResponseModel();
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev ByTrxCode: {trxCode}");
                var content =
                @"<list>
                        <usecases username=""{0}"" password=""{1}"" ip=""{2}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{3}"">
                            <usecase subsystem=""deposit"" pattern=""cancel-deposit-transactions.txt"" name=""cancel-deposit-transactions"">
                                <request no=""1""/>
                                <request no=""2""/>
                                <request no=""3"">
                                <parameter key=""transactionNumber"" value=""{4}"" type=""constant""/>
                                </request>
                            </usecase>
                        </usecases>
                    </list>";

                var username = _options.Core.Username;
                var password = _options.Core.Password;

                if (!string.IsNullOrEmpty(metaData?.CoreUserName) && !string.IsNullOrEmpty(metaData?.CorePassword))
                {
                    username = metaData?.CoreUserName;
                    password = metaData?.CorePassword;
                }

                if (!string.IsNullOrEmpty(metaData?.CoreUserName) && string.IsNullOrEmpty(metaData?.CorePassword))
                {
                    username = metaData?.CoreUserName;
                    password = metaData?.CorePassword;
                }

                string currentBranch;
                if (string.IsNullOrEmpty(branch))
                {
                    if (!string.IsNullOrEmpty(metaData.BranchCode))
                    {
                        currentBranch = metaData.BranchCode;
                    }
                    else
                        currentBranch = _options.Core.CurrentBranch;
                }
                else
                    currentBranch = branch; 

                var requestContent = string.Format(content, username, password, _options.Core.IP, currentBranch, trxCode);
                var requestLog = string.Format(content, username, "**", _options.Core.IP, currentBranch, trxCode);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metaData?.AccessToken))
                {
                    requestHeader.Add("accessToken", new[] { metaData.AccessToken });
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, reqZone, HttpMethodType.Post, endPointAddress, requestHeader);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect: {requestLog}");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress, requestHeader);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");

                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializedResult = await response.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ResponseModel>());

                    switch (serializedResult)
                    {
                        case ResponseModel model:
                            {
                                var tranMoneyReturn = model.TransferMoneyReturnVOList?.FirstOrDefault();
                                result.ErrorCode = tranMoneyReturn?.RsCode;
                                result.Message = tranMoneyReturn?.ErrorMessage;
                                result.DocNumber = tranMoneyReturn?.OtherValues.GetValue("documentNumber");
                                result.SecondDocNumber = tranMoneyReturn?.OtherValues.GetValue("documentNumber");
                                result.TransactionCode = tranMoneyReturn?.TransactionCode;
                                break;
                            }
                        case GeneralVO generalModel:
                            {
                                result.ErrorCode = generalModel.rsCode;
                                result.Message = generalModel.errorMessage;
                                result.TransactionCode = generalModel.transactionCode;
                                break;
                            }
                    }
                }
                else
                {
                    result.RsCode = 804;
                    result.Message = "No Response from Service";
                    result.ErrorCode = "TimeOut";
                }
                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.TrxCode, result.ErrorCode, insertDateTime);
                result.IsSuccess = serviceCallValidate.IsSuccess;
                result.RsCode = serviceCallValidate.RsCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }

            return result;
        }

        public async Task<string> SendReverseCancelSettleByTrxCode(string reqId, string trxCode, QueueExecutorZone requestZone, string endPointAddress)
        {
            var response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev ByCancelSettle TranCode: {trxCode}");
                var requestContent =
                      $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                            <usecases username=""{_options.Core.Username}"" password=""{_options.Core.Password}"" ip=""{_options.Core.IP}"" currentBranch=""{_options.Core.CurrentBranch}"">
                                <usecase name=""cancel-settle-cheque-for-sepah-merge"">
                                    <parameter key=""transactionCode"" value=""{trxCode}"" type=""constant""/>
                                </usecase>
                            </usecases>
                            </list>";

                var requestLog =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                            <usecases username=""**"" password=""**"" ip=""{_options.Core.IP}"" currentBranch=""{_options.Core.CurrentBranch}"">
                                <usecase name=""cancel-settle-cheque-for-sepah-merge"">
                                    <parameter key=""transactionCode"" value=""{trxCode}"" type=""constant""/>
                                </usecase>
                            </usecases>
                            </list>";

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect: {requestLog}");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }

            return response;
        }

        public async Task<EsbResponse> SendReverseToEsb(string reqId, string model, QueueExecutorZone requestZone, string endPointUri, string apiKey)
        {
            var response = string.Empty;
            var result = new EsbResponse();
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev Esb Model: {model}");
                if (_options.Btm.UseHttpRequestQueue)
                {
                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointUri}"), model, apiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointUri }, header);

                    _logger.LogInformation($"RId- {reqId} - Rev byQ Res: {response}");
                }
                else
                {
                    response = await _requestManager.MakeRestReqToEsb(reqId, model, endPointUri, HttpMethod.Post);
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect Res: {response}");
                }

                if (!string.IsNullOrWhiteSpace(response))
                    result = response.JsonDeserialize<EsbResponse>();
                else
                    result.RsCode = 804;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return result;
        }

        public async Task<T> SendReverseToEsb<T>(string reqId, string model, QueueExecutorZone requestZone, string endPointUri, string apiKey)
        {
            string response = string.Empty;
            T result = default(T);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to  Rev Esb Model: {model}");
                if (_options.Btm.UseHttpRequestQueue)
                {
                    var header = await _requestManager.SignRequest(reqId, new Uri($"{endPointUri}"), model, apiKey);
                    response = await _requestManager.CallRestByQueue(reqId, model, requestZone, HttpMethodType.Post, new EndPointModel { EndPointUri = endPointUri }, header);

                    _logger.LogInformation($"RId- {reqId} - Rev Esb byQ Res: {response}");
                }
                else
                {
                    result = (T)Convert.ChangeType(await _requestManager.MakeRestReqToEsb(reqId, model, endPointUri, HttpMethod.Post), typeof(T));
                    _logger.LogInformation($"RId- {reqId} - Rev Esb byHttpDirect Res: {result}");
                }

                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync((cancellationToken) => serializedResult = response.JsonDeserialize<EsbResponse>())
                        .ExecuteAsync(() => serializedResult = response.JsonDeserialize<T>());
                    if (serializedResult is T castModel)
                        result = castModel;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return result;
        }

        public async Task<string> SendReverseBySerial(string reqId, string serial, QueueExecutorZone requestZone, string endPointAddress, string methodName, MetaData metaData = null)
        {
            string response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev Serial: {serial}");

                var content = @"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                            <usecases username=""{0}"" password=""{1}"" ip=""{2}"" currentBranch=""{3}"">
                                 <usecase name=""{4}"">
                                    <parameter key=""serial"" value=""{5}""/>
                                </usecase> 
                            </usecases>
                            </list>";

                var requestContent = string.Format(content, _options.Core.Username, _options.Core.Password, _options.Core.IP, _options.Core.CurrentBranch, methodName, serial);
                var requestLog = string.Format(content, "**", "**", _options.Core.IP, _options.Core.CurrentBranch, methodName, serial);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metaData?.AccessToken))
                {
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");
                    requestHeader.Add("accessToken", new[] { metaData.AccessToken });
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress, requestHeader);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect Req: {requestLog}");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress, requestHeader);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }

            return response;
        }

        public async Task<string> SendReverseByTrxCodeFileNumber(string reqId, string trxCode, string fileNum, string location, QueueExecutorZone requestZone, string endPointAddress, MetaData metaData = null)
        {
            string response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev ByTrxCode:{trxCode} FileNumber:{fileNum}");

                var content = @"<?xml version=""1.0"" encoding=""UTF-8""?>
                       <list version=""2"">
                         <usecases username=""{0}"" password=""{1}"" ip=""{2}"" currentBranch=""{3}"">
                            <usecase name=""unreceive-installment"">
                              <parameter key=""fileNumber"" value=""{4}""/>
                              <parameter key=""transactionCode"" value=""{5}""/>
                            <parameter key=""location"" value=""{6}""/>
                          </usecase>
                         </usecases>
                       </list>";

                var requestContent = string.Format(content,
                    _options.Core.Username,
                    _options.Core.Password,
                    _options.Core.IP,
                    _options.Core.CurrentBranch,
                    fileNum,
                    trxCode,
                    location);

                var requestLog = string.Format(content, "**", "**", _options.Core.IP, _options.Core.CurrentBranch, fileNum, trxCode, location);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metaData?.AccessToken))
                {
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");
                    requestHeader.Add("accessToken", new[] { metaData.AccessToken });
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress, requestHeader);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect Req: {requestLog}");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress, requestHeader);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }

            return response;
        }

        public async Task<string> SendRequestCoreByTid(string reqId, string reqTrxId, QueueExecutorZone reqZone, string methodName, string endPointAddress, string branch = "", MetaData metaData = null)
        {
            var response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Call CoreByTid: {reqTrxId}");

                var content = @"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                  <usecases username=""{0}"" password=""{1}"" ip=""{2}"" currentBranch=""{3}"" {4}>
                                    <usecase name=""{5}"">
                                      <parameter key=""transactionId"" value=""{6}""/>
                                    </usecase>
                                  </usecases>
                                </list>";

                content = content.Replace(" ", ""); //its not space, its special char from log

                var username = _options.Core.Username;
                var password = _options.Core.Password;

                if (!string.IsNullOrEmpty(metaData?.CoreUserName) && !string.IsNullOrEmpty(metaData?.CorePassword))
                {
                    username = metaData?.CoreUserName;
                    password = metaData?.CorePassword;
                }

                var currentBranch = string.IsNullOrEmpty(branch) ? _options.Core.CurrentBranch : branch;
                var requestContent = string.Format(content,

                    username,
                    password,
                    _options.Core.IP,
                    currentBranch,
                    string.IsNullOrWhiteSpace(metaData?.CoreClient) ? "" : metaData?.CoreClient,
                    methodName,
                    reqTrxId);

                var requestLog = string.Format(content,
                    "**",
                    "**",
                    _options.Core.IP,
                    currentBranch,
                    string.IsNullOrWhiteSpace(metaData?.CoreClient) ? "" : metaData?.CoreClient,
                    methodName,
                    reqTrxId);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metaData?.AccessToken))
                {
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");
                    requestHeader.Add("accessToken", new[] { metaData.AccessToken });
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");
                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, reqZone, HttpMethodType.Post,
                        endPointAddress, requestHeader);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect: {requestLog}");
                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent,
                        endPointAddress, requestHeader);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return response;
        }

        public async Task<string> SendRequestCoreByTidAndDueDate(string reqId, string reqTrxId, string reqDueDate, QueueExecutorZone reqZone, string methodName, string endPointAddress, string branch = "")
        {
            var response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Call CoreByTid: {reqTrxId} And DuDate: {reqDueDate}");

                var content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{{0}}"" password=""{{1}}"" ip=""{{2}}"" currentBranch=""{{3}}"">
                                <usecase name=""search-ach-satna-request-service"">
                                    <parameter key=""endToEndId"" value="""" type=""constant""/>
                                    <parameter key=""transactionId"" value=""{{4}}"" type=""constant""/>
                                    <parameter key=""dueDate"" value=""{{5}}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";

                content = content.Replace(" ", ""); //its not space, its special char from log

                var username = _options.Core.Username;
                var password = _options.Core.Password;

                var currentBranch = string.IsNullOrEmpty(branch) ? _options.Core.CurrentBranch : branch;
                var requestContent = string.Format(content,
                    username,
                    password,
                    _options.Core.IP,
                    currentBranch,
                    reqTrxId,
                    reqDueDate);

                var requestLog = string.Format(content,
                    "**",
                    "**",
                    _options.Core.IP,
                    currentBranch,
                    reqTrxId,
                    reqDueDate);

                var requestHeader = new Dictionary<string, string[]>();

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");
                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, reqZone, HttpMethodType.Post,
                        endPointAddress, requestHeader);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect: {requestLog}");
                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent,
                        endPointAddress, requestHeader);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return response;
        }

        public async Task<string> SendRequestCoreBySayadId(string reqId, string sayadId, QueueExecutorZone reqZone, string methodName, string endPointAddress, string branch = "", MetaData metaData = null)
        {
            var response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Call CoreBySayadId: {sayadId}");

                var content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{{0}}"" password=""{{1}}"" ip=""{{2}}"" currentBranch=""{{3}}"">
        <usecase name=""ach-cashing-cheque-reverse"">
            <parameter key=""sayadSerialNumber"" value=""{{4}}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";

                var username = _options.Core.Username;
                var password = _options.Core.Password;

                if (!string.IsNullOrEmpty(metaData?.CoreUserName) && !string.IsNullOrEmpty(metaData?.CorePassword))
                {
                    username = metaData?.CoreUserName;
                    password = metaData?.CorePassword;
                }

                var currentBranch = string.IsNullOrEmpty(branch) ? _options.Core.CurrentBranch : branch;
                var requestContent = string.Format(content,
                    username,
                    password,
                    _options.Core.IP,
                    currentBranch,
                    sayadId);

                var requestLog = string.Format(content,
                    "**",
                    "**",
                    _options.Core.IP,
                    currentBranch,
                    sayadId);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metaData?.AccessToken))
                {
                    requestHeader.Add("accessToken", new[] { metaData.AccessToken });
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");
                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, reqZone, HttpMethodType.Post,
                        endPointAddress, requestHeader);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect: {requestLog}");
                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent,
                        endPointAddress, requestHeader);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }
            return response;
        }

        public async Task<string> SendCmsReverseRequest(string reqId, string reqTrxId, QueueExecutorZone requestZone, Dictionary<string, string> queryStrings)
        {
            string response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev CyberCard: {reqTrxId}");

                var sb = new StringBuilder();
                foreach (var item in queryStrings)
                    sb.Append(item.Key + "=" + item.Value + "&");

                var url = (@"{0}?userName={1}&password={2}&" + sb.ToString().Trim('&')).Trim('/');

                var requestUrl = string.Format(url, _options.Cms.Url, _options.Cms.Username, _options.Cms.Password);
                var requestLog = string.Format(url, _options.Cms.Url, "**", "**");

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallQueryStringByQeueue(reqId, requestZone, HttpMethodType.Get, requestUrl);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect Req: {requestLog}");

                    response = await _requestManager.MakeDirectQueryStringFormatServiceCall(reqId, requestUrl);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }

            return response;
        }

        public async Task<string> SendReverseByTrxCodeFileNumberlocationPad(string reqId, string trxCode, string fileNum, string location, QueueExecutorZone requestZone, string endPointAddress, MetaData metaData = null)
        {
            string response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev ByTrxCode:{trxCode} FileNumber:{fileNum}");

                var content = @"<?xml version=""1.0"" encoding=""UTF-8""?>
                       <list version=""2"">
                         <usecases username=""{0}"" password=""{1}"" ip=""{2}"" currentBranch=""{3}"">
                            <usecase name=""unreceive-installment-pad"">
                              <parameter key=""fileNumber"" value=""{4}""/>
                              <parameter key=""transactionCode"" value=""{5}""/>
                              <parameter key=""location"" value=""{6}""/>
                             </usecase>
                         </usecases>
                       </list>";

                var username = _options.Core.Username;
                var password = _options.Core.Password;

                if (!string.IsNullOrEmpty(metaData?.CoreUserName) && !string.IsNullOrEmpty(metaData?.CorePassword))
                {
                    username = metaData?.CoreUserName;
                    password = metaData?.CorePassword;
                }


                var requestContent = string.Format(content, username, password, _options.Core.IP, _options.Core.CurrentBranch, fileNum, trxCode, location);
                var requestLog = string.Format(content, "**", "**", _options.Core.IP, _options.Core.CurrentBranch, fileNum, trxCode, location);
                var requestHeader = new Dictionary<string, string[]>();

                if (!string.IsNullOrEmpty(metaData?.AccessToken))
                {
                    requestHeader.Add("accessToken", new[] { metaData.AccessToken });
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress, requestHeader);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect Req: {requestLog}");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress, requestHeader);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }

            return response;
        }

        public async Task<string> SendReverseLoanSettleByTrxCodeFileNumber(string reqId, string trxCode, string fileNum, QueueExecutorZone requestZone, string endPointAddress, MetaData metaData = null, string location = null)
        {
            string response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev ByTrxCode:{trxCode} FileNumber:{fileNum}");

                var content = $@" <?xml version=""1.0"" encoding=""UTF-8""?>
                       <list version=""2"">
                         <usecases username=""{{0}}"" password=""{{1}}"" ip=""{{2}}"" currentBranch=""{{3}}"">
                            <usecase name=""unsettle-loan"">
                              <parameter key=""fileNumber"" value=""{{4}}""/>
                              <parameter key=""transactionCode"" value=""{{5}}""/>
                            {AddLocationToSendReverseLoanSettle(location)}                            
                          </usecase>
                         </usecases>
                       </list>";

                var requestContent = string.Format(content, _options.Core.Username, _options.Core.Password, _options.Core.IP, _options.Core.CurrentBranch, fileNum, trxCode, location);
                var requestLog = string.Format(content, "**", "**", _options.Core.IP, _options.Core.CurrentBranch, fileNum, trxCode, location);

                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(metaData?.AccessToken))
                {
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");
                    requestHeader.Add("accessToken", new[] { metaData.AccessToken });
                }

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress, requestHeader);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect Req: {requestLog}");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress, requestHeader);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }

            return response;
        }
        private string AddLocationToSendReverseLoanSettle(string location)
        {
            var optionalTags = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(location))
                optionalTags.Append($@"<parameter key=""location"" value=""{location}"" type=""constant""/>");

            return optionalTags.ToString();
        }

        public async Task<string> SendReverseByTrxCodeFileNumber(string reqId, string reqTrxId, string trxCode, string fileNum, string methodName, QueueExecutorZone requestZone, string endPointAddress , string accessToken = null)
        {
            string response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Call CoreByTid: {reqTrxId} - Try to Rev ByTrxCode:{trxCode} FileNumber:{fileNum}");

                var content = @"<?xml version=""1.0"" encoding=""UTF-8""?>
                       <list version=""2"">
                         <usecases username=""{0}"" password=""{1}"" ip=""{2}"" currentBranch=""{3}"">
                            <usecase name=""{4}"">
                              <parameter key=""fileNumber"" value=""{5}""/>
                              <parameter key=""transactionCode"" value=""{6}""/>
                              <parameter key=""location"" value=""""/>
                             </usecase>
                         </usecases>
                       </list>";

                var requestContent = string.Format(content, _options.Core.Username, _options.Core.Password, _options.Core.IP, _options.Core.CurrentBranch, methodName, fileNum, trxCode);
                var requestLog = string.Format(content, "**", "**", _options.Core.IP, _options.Core.CurrentBranch, methodName, fileNum, trxCode);


                var requestHeader = new Dictionary<string, string[]>();
                if (!string.IsNullOrEmpty(accessToken))
                {
                    _logger.LogInformation($@"Request sent with accessToken : {accessToken}");
                    requestHeader.Add("accessToken", new[] { accessToken });
                }


                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect Req: {requestLog}");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }

            return response;
        }

        public async Task<string> SendReverseByTrxCode(string reqId, string trxCode, string methodName, QueueExecutorZone requestZone, string endPointAddress, string transactionName)
        {
            string response = string.Empty;
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to Rev By {transactionName} TranCode: {trxCode}");

                var content = @"<?xml version=""1.0"" encoding=""UTF-8""?>
                                    <list version=""2"">
                                        <usecases username=""{0}"" password=""{1}"" ip=""{2}"" currentBranch=""{3}"">
                                            <usecase name=""{4}"">
                                                <parameter key=""transactionCode"" value=""{5}""/>
                                            </usecase>
                                        </usecases>
                                    </list>";

                var requestContent = string.Format(content, _options.Core.Username, _options.Core.Password, _options.Core.IP, _options.Core.CurrentBranch, methodName, trxCode);
                var requestLog = string.Format(content, "**", "**", _options.Core.IP, _options.Core.CurrentBranch, methodName, trxCode);

                if (_options.Btm.UseHttpRequestQueue)
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byQ Req: {requestLog}");

                    response = await _requestManager.CallUrlencodedByQeueue(reqId, requestContent, requestZone, HttpMethodType.Post, endPointAddress);
                }
                else
                {
                    _logger.LogInformation($"RId- {reqId} - Rev byHttpDirect Req: {requestLog}");

                    response = await _requestManager.MakeDirectCoreServiceCall(reqId, requestContent, endPointAddress);
                }
                _logger.LogInformation($"RId- {reqId} - Res: {response}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - " + ex.Message);
            }

            return response;
        }
    }
}