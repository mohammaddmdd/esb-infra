using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Cms;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Interfaces.FtpRequest;

namespace ServiceBus.ApiGateway.Core.Business.RequestHandler
{
	public interface IRequestManager
	{
		public IMediatorHandler MediatorHandler { get; set; }
		Task AddRequestLogSync(RequestLog requestLog);
		Task AddRequestLogAsync(RequestLog requestLog);
		Task<SubscriptionModel> GetClientServiceAccess(RequestResponseModel requestResponseModel);
		Task<SubscriptionModel> GetClientServiceAccessOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes);
		Task<SubscriptionModel> SetClientServiceAccessByOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes);
		Task<bool> CheckClientInfoServiceAccess(RequestResponseModel requestResponse, string gateType);
		Task<ModuleModel> CheckRouting(RequestResponseModel requestResponse, RequestContext context = null);
		Task<ClientModel> GetClientByApiKeyAsync(string apiKey);
		Task<ClientModel> GetClientByIpAsync(string ipAddress);
		Task<ClientModel> GetClientByIdAsync(int clientId);
		//Task<ModuleEndpointCertificateModel> GetModuleEndpointAsync(int moduleEndpointId);
		(string moduleSection, string pathAndQuery) GetPathAndQuery(Uri uri);
		Task<Message> GetResultMessageByRsCode(int rsCode);
		Task<Message> GetMessageWithCmsResponse(string rsCode, string inputData);
		Task<Message> GetResultMessageByTitle(string title);
		Task<ClientModel> GetCIFClientByNicknameAndPasswordAsync(string nickname, string password);
		Task<ClientModel> GetBasicAuthClient(BasicAuthClientInfo clientInfo);
		Task<ClientModel> GetBasicAuthClient(string username);
		Task<bool> IsMatchClientAccountAndCifPasswordAsync(string accountNo, string password);
		Task<bool> ChangeClientCifPassword(ClientModel client, string cifNicknamee, string oldPassword, string newPassword);

		Task AddCIFSessionId(string sessionId, ClientModel client);
		Task RemoveCIFSessionId(string sessionId);
		Task<ClientModel> GetCIFSession(string sessionId);
		Task<(string billSerialNumber, string secondaryBillSerialNumber)> GetBillSerialNumber(string depositNumber, string transferMoneyBillNumber, long amount);
		Task<Message> GetThirdPartyResultMessagesOrSelectRsCode(string sourceName, string sourceRsCode, int selectRsCode = 4129, int rsCodeDef = 0);
		Task<Message> GetThirdPartyResultMessages(string sourceName, string sourceRsCode);
		Task<List<ThirdPartyMsgMappingModel>> GetThirdPartyMsgByEsbRsCode(string sourceName, int esbRsCode);
		Task<Dictionary<string, string>> GetMediatorServiceOptions();
		Task<(bool IsSuccess, int rsCode)> CheckTransactionIdFormat(string tid, ClientModel client, bool bypassTrxDate = false);
		Task<string> GetMediatorServiceOption(string key);
		Task UpdateAsyncRequest(RequestResponseModel requestResponse, string responseBody, int? forcedToState = null);
		Task UpdateAsyncInquiry(RequestResponseModel requestResponse, string responseBody, string requestBody, int? forcedToState = null);
		Task GetRequestManagerOptions();
		Task<int> MapRSCodeCoreToEdgham(string coreRsCode);
		Task<string> CoreStatementMappings(string code);
		Task<string> SepahAccountTypeMappings(string code);

		#region Ard Payment        

		//Task<ArdPaymentInvoiceModel> AddArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice, int cacheExpirationTime);

		//Task<ArdPaymentInvoiceModel> GetArdPaymentInvoiceByTokenId(int clientId, string tokenId);

		//Task<string> MakeDirectCoreServiceCall(string endPointRequestBody, string requestUrl);
		//Task<string> MakeDirectHttpServiceCall(HttpRequestMessage httpRequest);// string endPointRequestBody, string requestUrl, HttpMethod httpMethod);

		//Task<int> UpdateArdPaymentInvoiceState(ArdPaymentInvoiceModel invoice, int? cacheExpirationTime = null);

		#endregion

		Task<EncOtpRequestData> Encrypt(byte[] data, string publicKey);
		Task<byte[]> Decrypt(EncryptedMessage message, string rsaPrivateKey);
		bool VerifyHarimSign(DispatcherMessage dispatcherMessage, string uri, string publicKey, string queryString = null);
		void SetHarimSignature(DispatcherMessage dispatcherMessage, string privateKeyXml, string queryString = null, string[] exceptionHeaders = null);
		Task<int> MapRSCodeCMSToEdgham(ICmsBaseResponseObject item);
		IMapper GetMapper();
		Task<string> GenerateNewTid(ClientModel client, bool isGenerateFourPartTrxId = false);
		Task<(bool IsSuccess, string TrxId)> GenerateTransactionIdBySpecialNumber(ClientModel client, string randNumber, DateTime? dateTime = null);
		string GetSpecialNumberByTransactionId(ClientModel client, string transactionId);
		Task<GetTranasctionModel> InsertTransactionId(ClientModel client, string requestId, bool isGenerateFourPartTrxId, int moduleApiId, string nodeKey, DateTime nodeStartDateTime, string tid = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string reqUrl = "", string TransactionKindStep = "", string requestBody = "", int? moduleId = null, string requestUrl = "", string userClaim = "", bool bypassTrxDate = false, string trackerId = "", bool reversible = true, bool irReversibleByClient = false);
		Task<GetExistsTranasctionModel> CheckTransactionIdExistanse(string tid, ClientModel client, string requestId, bool bypassTrxDate = false);
		Task<GetTranasctionModel> GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId, TransactionKind transactionKind, string requestUrl = "", bool bypassTrxDate = false);
		Task<(bool IsSuccess, int rsCode)> InsertNonEsbTransactionId(string tid);
		Task<(bool IsSuccess, int rsCode)> UpdateClientPassword(int clientId, string sessionId, string oldPassword, string newPassword);
		//Task SendTransactionToQueue(Transaction transaction);
		//Task SendTransactionListToQueue(IList<Transaction> transactions, string QueueName);
		//Task<(bool IsSuccess, string Content)> IsValidAccountNumber(string customerNumber, string accountNumber);
		//Task<(bool IsSuccess, string Content)> GetCustomerDepositsAmount(string depositNumber);
		// Task<(bool IsSuccess, string Content)> IsValidAuthenticate(string depositNumber, string password);
		string FillSoapActionHeaderIfEmpty(RequestContext context, byte[] requestBodyBytes);
		//Task<ClientModel> GetCifClientByApiKeyAsync(string apiKey);
		//Task<string> GetAccountInfo(string depositNumber);
		Task<bool> InsertTransactionMapping(string transactionId, string sequenceNumber, int clientId, string transactionDate, long internalRefnum = 0, long internalSeqCounter = 0);
		Task<string> GetTransactionBySequenceDate(string sequenceNumber, string transactionDate);
		Task<long> GetRefNumber();
		Task<ResponseMessage> SendRequestAsync(HttpRequestMessage httpRequest, TimeSpan timeout, List<TransformHeaderModel> outputTransformHeaders = null);

		Task<bool> SendingRangeTrxToQueueAsync(IQueueSendRangeTrxMessage model);
		//Task<bool> SendingRangeTrxToQueueSync(IQueueSendRangeTrxMessage model);

		Task<(bool, BatchTransaction)> SendingRangeTrxToQueueWithBatchTransactionReturnModelAsync(IQueueSendRangeTrxMessage model);
		Task<(bool, BatchTransaction)> SendingRangeTrxToQueueWithBatchTransactionReturnModelSync(IQueueSendRangeTrxMessage model);

		Task SaveTransactionsToDataBase(string transactions, string transactionId, string requestId, string kinds, string executerZone, string correlationId);

		Task<bool> SendingTrxToQueue(IQueueSendTrxMessage model);
		Task<ResponseMessage> SendingHttpRequestToProxySync(IQueueSendProxyMessage model);
		Task<ResponseMessage> SendingHttpRequestToProxyAsync(IQueueSendProxyMessage model);
		Task<IQueueResponseModel> SendingRequestToProxySync(IQueueSendProxyMessage model);
		Task<IQueueResponseModel> SendingRequestToProxyAsync(IQueueSendProxyMessage model);
		Task<ClientModel> GetClientBySsoIdAsync(string SsoClientId);
		Task<string> GenerateJwt(string certificateFingerPrint, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false);
		Task<string> SignRsa(string key, byte[] dataToSign, string algorithm, string padding);
		Task<string> SignRsa(CspParameters key, byte[] dataToSign, string algorithm, string padding = null);
		Task<Dictionary<string, string[]>> EsbSignRequest(Uri uri, byte[] requestBody, string apiKey);
		Task<BtsResponseIncludeHttpResponseModel<T>> DirectBtsServiceCallSync<T>(IBtmRequest model) where T : new();
		Task<BtsResponseIncludeHttpResponseModel<T>> DirectBtmServiceCallAsync<T>(IBtmRequest model) where T : new();
		Task SetRequestCache(EsbCacheItemModel model, DispatcherMessage dispatcherMessage = null, bool disableDb = false);
		Task<EsbCacheItem> GetCachedRequest(string cacheKey, bool disableDb = false);
		Task SendingEndpointLogToQueue(DispatcherMessage dispatcherMessage);
		bool IsPod(Dictionary<string, string> options, string iban = null, string accountNumber = null, string cardNumber = null);
		Task<string> GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string requestUrl = "", string requestBody = "", int? moduleId = null, string reqUrl = "", bool bypassTrxDate = false);
		Task<bool> PublishEventMessage(string serverAddress, string TopicName, string message, string TopicUserName, string TopicPassword, string clientId, bool useSchemaregistry = true);
		Task RemoveRequestCached(string cacheKey);
		Task<(bool IsSuccess, string Message, object response)> CallGlobalFunction(string FuncName, params object[] inputs);
		Task<(bool IsSuccess, string Message, object response)> CallGlobalFunction(string FuncName, DispatcherMessage dispatcherMessage, params object[] inputs);
		Task<FtpResponseModel> ReadFileFromFtp(IFtpRequestModel ftpRequestModel);
		Task<IQueueResponseModel> DirectDbCall(DbRequestModel dbRequest, int clientId, string requestId, string queueName, bool syncCall = true);
		Task<long> GetFileSizeFromFtp(FtpRequestModel request);
		Task AddIpAddressForClient(ClientModel client, ModuleModel module, string ip);
	}
}