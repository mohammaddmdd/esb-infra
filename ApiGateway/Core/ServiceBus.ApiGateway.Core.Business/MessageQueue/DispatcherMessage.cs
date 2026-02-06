using Azure.Core;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ServiceBus.ApiGateway.Core.Business.MessageQueue
{
	[Serializable]
	public class DispatcherMessage : IDispatcherMessage, IDisposable
	{
		#region Filed
		private GetTranasctionModel _transactionResult;
		private TimeSpan? _totalApiProgressTimeOut;
		private bool _irreversibles;
		private readonly IRequestManager _requestManager;

		private bool _flowState = true;
		private List<Tuple<int, int>> sameSessionRanges = null;
		private ILogger _logger;
		private readonly TransactionStorageTemporaryManager transactionStorageTemporaryManager;
		private List<string> tempMediadtorEndPoints;
		private List<string> tempEndPointThumbPrints;
		private int? tempStepCount;
		private int tempFirstStepIndex;
		private string tempMethodName;
		private List<string> tempMediatorNamespaces;
		private List<QueueExecutorZone> tempRequestZones;
		private List<bool> tempEndPointIncludeCerts;
		private List<int> tempSkipProviderErrors;
		private List<List<MediatorRegexSmallModel>> tempMediatorRegexs;
		private List<int> tempIrreversibles;
		private List<TimeSpan> tempRequestTimeouts;
		private string tempSameSessionPattern;
		private int tempMediatorIndex;
		private List<ModuleApiStepModel> tempModuleApiInlineOperationSteps;
		private List<ModuleApiStepModel> tempModuleApiSteps;
		private string tempEndPointResponse;
		private string tempOutComingHttpResponseBody;
		private string tempResponseBody;
		private string _transactionId;
		private List<ModuleApiStepModel> moduleApiInlineOperationSteps;
		private bool _firstRecordStepCountCall = false;
		#endregion

		#region Properties

		public string RequestNodeKey { get; set; }
		public DateTime RequesterNodeStartDateTime { get; set; }
		public TimeSpan? TotalApiProgressTimeOut
		{
			get { return _totalApiProgressTimeOut; }
			set
			{
				if (_totalApiProgressTimeOut == null)
					_totalApiProgressTimeOut = value;
			}
		}
		public List<KeyValuePair<string, string>> UrlEncodeParams { get; set; }
		public DateTime StartTime { get; set; }
		public string RequestId { get; set; }
		public string ClientIp { get; set; }
		public string Id { get; set; }
		public HttpMethodType HttpMethod { get; set; }
		public string InputContentType { get; set; }
		public string ContentType { get; set; }
		public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
		public bool IsSuccessStatusCode { get; set; } = true;
		public string AcceptEncoding { get; set; }
		public string ContentEncoding { get; set; }

		private string _body;
		public string Body
		{
			get
			{
				if (string.IsNullOrWhiteSpace(_body))
					_body = BodyBytes == null ? "" : BodyBytes.ConvertToString();

                return this._body;
            }
            set
            {
                this._body = value;
            }
        }
        public string TransactionQueue { get; set; }
        public List<string> LargFilePaths { get; set; }
        private byte[] _bodyBytes;
        public byte[] BodyBytes
        {
            get { return _bodyBytes; }
            set
            {
                _bodyBytes = value;
                _body = null;
            }
        }
        public byte[] SecondaryBodyBytes { get; set; }
        public string EndPointResponse { get; set; }
        //public string LastEndPointResponse { get; set; }
        public Dictionary<string, string[]> RequestHeaders { get; set; }
        public Dictionary<string, string[]> ResponseHeaders { get; set; }
        public List<Cookie> ResponseCookies { get; set; }
        public EndPointModel EndPointModel { get; set; }
        public ModuleType ModuleType { get; set; }
        public string SoapTargetNamespace { get; set; }
        public string SoapOutputTag { get; set; }
        public List<SoapModuleApiReplaceItemModel> SoapModuleApiReplaceItems { get; set; }
        public string ModuleSection { get; set; }
        public ExtraInfo ExtraInfo { get; set; }

		public ESBConnectionType ESBConnectionType { get; set; }
		public List<TransformHeaderModel> OutPutTransformHeaders { get; set; }
		public string ApiKey { get; set; }
		public int ClientId { get; set; }
		public string MediatorNamespace { get; set; }
		public string X_Www_Form_Urlencoded_Content { get; set; }
		public LogOptions LogOptions { get; set; }
		private Dictionary<string, object> ExtraValues { get; set; }
		public List<Dictionary<string, object>> GlobalExtra { get; set; }// use for access to the whole ExtraValues in batchMode
		public List<IResponseMessage> GlobalResponses { get; internal set; } // use for access to the whole responses in batchMode
		public string GlobalInputBody { get; set; } // use for access to the GeneralRequestBody in batchMode
		private int FirstStepIndex { get; set; } = 0; //use for filtering mediatorSteps in batchMode
		private int? StepCount { get; set; } //use for filtering mediatorSteps in batchMode
		public Transaction Transaction { get; set; }
		public string ValidAccounts { get; set; }
		public bool FlowState
		{
			get => _flowState;
			set
			{
				if (Transactions != null && !value && !ReverseActivation && Transactions.Any(a => a.RsCode == 1 || a.RsCode == 804 || a.RsCode == 805 || a.RsCode == 800))
					ReverseActivation = true;
				_flowState = value;
			}
		}
		public bool ReverseActivation { get; set; }
		public CustomList<Transaction> Transactions { get; set; }
		public List<string> MediatorNamespaces { get; set; }

		public Dictionary<string, object> Params = new Dictionary<string, object>();
		public List<QueueExecutorZone> RequestZones { get; set; }
		public List<string> MediadtorEndPoints { get; set; }
		public List<string> EndPointIds { get; set; }
		public List<string> EndPointThumbPrints { get; set; }
		public List<bool> EndPointIncludeCerts { get; set; }
		public List<ResponseMessage> ResponseMessages { get; set; }
		public List<int> SkipProviderErrors { get; set; }
		public List<TimeSpan> RequestTimeouts { get; set; }
		public List<int> Irreversibles { get; set; }
		public List<List<MediatorRegexSmallModel>> MediatorRegexs { get; set; }
		public List<ModuleApiRegexSmallModel> ModuleApiRegexs { get; set; }
		public bool IsPreMediationStep { get; set; }
		public int MediatorIndex { get; set; }

		public List<(string Key, string Value)> ModuleApiStepsData { get; set; } = new();
		public int RecordlyApiStepDataIndex { get; set; } = 0;
		public int ApiStepOperationsCounter { get; private set; }
		public string InnerOperationStepKind { get; set; }
		public string CurrentRecordStepCacheKey { get; set; }
		public string RecordStepDataRequestHeader { get; set; }

		public bool RepeatMediatorStep { get; set; } = false;
		public string IrreversibleMediator { get; set; }
		public bool Irreversible
		{
			get
			{
				if (RequestResponse?.HttpRequestCallType == HttpRequestCallType.AsyncCall)
					return true;

				return _irreversibles;
			}
			set { if (!_irreversibles) _irreversibles = value; }
		}
		public bool IrReversibleByClient { get; set; }
		public QueueExecutorZone RequestZone { get; set; }
		public string AuthSchema { get; set; }
		public string TransactionId
		{
			get { return _transactionId; }
			set
			{
				_transactionId = value;
				if (requestContext.BatchRequestModel != null)
					requestContext.BatchRequestModel.TransactionId = value;
			}
		}
		public TimeSpan RequestTimeout { get; set; }
		public bool SkipFailedReverse { get; set; }
		public int PaymentTimeout { get; set; }
		public string CallBackMediator { get; set; }
		public ClientModel Client { get; set; }
		public RequestResponseModel RequestResponse { get; set; }
		public ExternalQueueRequestModel QueueRequest { get; set; }
		public DbRequestModel DbRequest { get; set; }
		public bool IsSyncQueueRequest
		{
			get
			{
				if (ModuleApiSteps.AnyNotNull())
					return ModuleApiSteps[MediatorIndex].StepRunningKind == StepRunningKind.Sync;
				else
					return true;
			}
			set
			{
				if (ModuleApiSteps.AnyNotNull())
					ModuleApiSteps[MediatorIndex].StepRunningKind = value ? StepRunningKind.Sync : StepRunningKind.Async;
			}
		}
		public int? ReqIdMedIndex { get; set; }
		//public SmallRequestResponseModel SmallReqResModel { get; set; }
		//public int? GlobalLoopIndex { get; set; }
		public ProxyReqKind RequestMode { get; set; } = ProxyReqKind.HttpRequest;
		public FtpRequestModel FtpRequest { get; set; }
		public MailRequestModel MailRequest { get; set; }
		public SftpRequestModel SftpRequest { get; set; }
		public KafkaRequestModel KafkaRequest { get; set; }
		public Dictionary<string, string> ApiOptions { get; set; }
		public Dictionary<string, string> StaticValues { get; set; }
		public Dictionary<string, MultipartContent> MultipartContents { get; set; }
		public string SameSessionPattern { get; set; }
		public bool IsIgnoreCookie
		{
			get
			{
				return
					(
						ModuleApiSteps == null ?
						false :
						ModuleApiSteps.Any(m => m.Step == MediatorIndex && m.IsIgnoreCookie)
					) ?
					true
					: RequestResponse.Module.RequestModuleApi.IsIgnoreCookie;
			}
		}
		public bool AllowUpdateTranactionState { get; set; } = true;
		public bool IsSameSession => SameSessionRange != null;
		public List<int> SameSessionTrxIndexes = new List<int>();
		public Tuple<int, int> SameSessionRange
		{
			get
			{
				if (string.IsNullOrEmpty(SameSessionPattern))
					return null;

				if (sameSessionRanges == null)
					sameSessionRanges = SameSessionPattern.Split(",", StringSplitOptions.RemoveEmptyEntries)
						.Select(a => new Tuple<int, int>(
							a.Split(":", StringSplitOptions.RemoveEmptyEntries)[0].ToSafeInt(),
							a.Split(":", StringSplitOptions.RemoveEmptyEntries)[1].ToSafeInt())).ToList();

				return sameSessionRanges
					.FirstOrDefault(a => a.Item1 <= MediatorIndex && MediatorIndex <= a.Item2);
			}
		}
		public Dictionary<int, CustomList<Transaction>> SameSessionTransactionPart { get; set; } = new Dictionary<int, CustomList<Transaction>>();
		public Dictionary<string, object> ApiProps { get; set; } = new Dictionary<string, object>();
		public XmlDocument XmlDoc { get; set; } = null;
		public JObject JsonObject { get; set; } = null;
		public XmlNamespaceManager NameSpaceManager { get; set; } = null;
		public string GlobalFunctionMethodName { get; set; }
		public object[] GlobalFunctionInputParams { get; set; }
		public (bool IsSuccess, string Message, object response) GlobalFunctionResponse { get; set; }
		public string AppVersion
		{
			get
			{
				return MediatorManagerService.AppVersion;
			}
		}
		public bool? SendAckBeforeProcess { get; set; }
		private RequestContext requestContext { get; set; }
		public Stream RequestBodyStream { get { return requestContext.Request.BodyStream; } }

		public List<ModuleApiStepModel> PreInflowOperations
		{
			get
			{
				if (moduleApiInlineOperationSteps == null)
					return new List<ModuleApiStepModel>();

				return moduleApiInlineOperationSteps
					.Where(a => a.OperationKind == ApiStepOperationKind.PreInflowOperation && a.ParentStepId == ModuleApiSteps[MediatorIndex].Id)
					.ToList();
			}
		}
		public List<ModuleApiStepModel> PreOutflowOperations
		{
			get
			{
				if (moduleApiInlineOperationSteps == null)
					return new List<ModuleApiStepModel>();

				return moduleApiInlineOperationSteps
					.Where(a => a.OperationKind == ApiStepOperationKind.PreOutflowOperation && a.ParentStepId == ModuleApiSteps[MediatorIndex].Id)
					.ToList();
			}
		}
		public List<ModuleApiStepModel> PostInflowOperations
		{
			get
			{
				if (moduleApiInlineOperationSteps == null)
					return new List<ModuleApiStepModel>();

				return moduleApiInlineOperationSteps
					.Where(a => a.OperationKind == ApiStepOperationKind.PostInflowOperation && a.ParentStepId == ModuleApiSteps[MediatorIndex].Id)
					.ToList();
			}
		}
		public List<ModuleApiStepModel> PostOutflowOperations
		{
			get
			{
				if (moduleApiInlineOperationSteps == null)
					return new List<ModuleApiStepModel>();

				return moduleApiInlineOperationSteps
					.Where(a => a.OperationKind == ApiStepOperationKind.PostOutflowOperation && a.ParentStepId == ModuleApiSteps[MediatorIndex].Id)
					.ToList();
			}
		}
		public List<ModuleApiStepModel> ModuleApiSteps
		{
			get { return RequestResponse.Module.RequestModuleApi.ModuleApiSteps; }
			set { RequestResponse.Module.RequestModuleApi.ModuleApiSteps = value; }
		}

		public bool SkipOriginalException { get; set; }
		public bool OverrideResponse { get; set; }

		public (JwtSecurityToken? Jwt, string Token)? OAuth2
		{
			get
			{
				string token = null;
				JwtSecurityToken? jwt = null;

				if (requestContext.Items.TryGetValue("OAuth-2Token", out object _token))
					token = _token.ToString();
				if (requestContext.Items.TryGetValue("OAuth-2Jwt", out object _jwt))
					jwt = (JwtSecurityToken)_jwt;

				return jwt == null && token == null ? null : (jwt, token);
			}
		}

		public bool SendBodyInGetRequest { get; set; } = false;

		public string UserClaim
		{
			get
			{
				return requestContext.UserClaim;
			}
			set
			{
				requestContext.UserClaim = value;
			}
		}

		public bool IsServiceLevelTransaction { get; set; } = false;
		public bool IsServiceLevelTransactionReverse { get; set; } = false;

		#endregion

		#region Constructor

		public DispatcherMessage() { }

		public DispatcherMessage InitSteps(List<ModuleApiStepModel> steps, string MediatorNamespaces = "", string innerOperationStepKindName = "")
		{
			ModuleApiSteps = steps;
			if (steps.AnyNotNull() && RequestResponse.Module.RequestModuleApi.ExecuteMode > 0)
				CreateRequestLists(steps);
			else if (!string.IsNullOrWhiteSpace(MediatorNamespaces))
				CreateRequestLists(MediatorNamespaces);

			MediatorIndex = 0;

			SetInnerOperationKind(innerOperationStepKindName);

			return this;
		}

		private void SetInnerOperationKind(string innerOperationStepKindName)
		{
			if (!string.IsNullOrWhiteSpace(innerOperationStepKindName))
				InnerOperationStepKind = innerOperationStepKindName;
		}

		public DispatcherMessage BackUpSteps()
		{
			tempStepCount = StepCount;
			tempFirstStepIndex = FirstStepIndex;
			tempMethodName = EndPointModel.MethodName;
			tempMediatorNamespaces = MediatorNamespaces;
			tempRequestZones = RequestZones;
			tempMediadtorEndPoints = MediadtorEndPoints;
			tempEndPointThumbPrints = EndPointThumbPrints;
			tempEndPointIncludeCerts = EndPointIncludeCerts;
			tempSkipProviderErrors = SkipProviderErrors;
			tempMediatorRegexs = MediatorRegexs;
			tempIrreversibles = Irreversibles;
			tempRequestTimeouts = RequestTimeouts;
			tempSameSessionPattern = SameSessionPattern;
			tempMediatorIndex = MediatorIndex;
			tempModuleApiInlineOperationSteps = moduleApiInlineOperationSteps;
			tempModuleApiSteps = ModuleApiSteps;

			return this;
		}
		public DispatcherMessage BackUpPostOperations()
		{
			tempModuleApiSteps = ModuleApiSteps;
			tempEndPointResponse = EndPointResponse;
			tempOutComingHttpResponseBody = RequestResponse.OutComingHttpResponseBody;
			tempResponseBody = RequestResponse.ResponseBody;

			EndPointResponse = null;
			SecondaryBodyBytes = null;
			return this;
		}

		public DispatcherMessage ClearSteps(bool clearRecordedSteps = false, bool clearInnerOperationRecordedSteps = false)
		{
			// Reset all base properties
			ResetCoreProperties();

			// Conditional clears
			ClearOptionalProperties(clearRecordedSteps, clearInnerOperationRecordedSteps);

			return this;
		}

		private void ResetCoreProperties()
		{
			MediatorNamespaces = new List<string>();
			RequestZones = new List<QueueExecutorZone>();
			MediadtorEndPoints = new List<string>();
			EndPointThumbPrints = new List<string>();
			EndPointIncludeCerts = new List<bool>();
			MediatorRegexs = new List<List<MediatorRegexSmallModel>>();
			SkipProviderErrors = new List<int>();
			RequestTimeouts = new List<TimeSpan>();
			Irreversibles = new List<int>();
			StepCount = null;
			FirstStepIndex = 0;
			SameSessionPattern = null;
		}

		//ToDo : Change method's signiture to give list of parameters dynamically
		private void ClearOptionalProperties(bool clearRecordedSteps, bool clearInnerOperationRecordedSteps)
		{
			if (clearRecordedSteps)
				CurrentRecordStepCacheKey = null;

			if (clearInnerOperationRecordedSteps)
				InnerOperationStepKind = null;
		}

		public DispatcherMessage RestoreSteps()
		{
			StepCount = tempStepCount;
			FirstStepIndex = tempFirstStepIndex;
			EndPointModel.MethodName = tempMethodName;
			MediatorNamespaces = tempMediatorNamespaces;
			RequestZones = tempRequestZones;
			MediadtorEndPoints = tempMediadtorEndPoints;
			EndPointThumbPrints = tempEndPointThumbPrints;
			EndPointIncludeCerts = tempEndPointIncludeCerts;
			SkipProviderErrors = tempSkipProviderErrors;
			MediatorRegexs = tempMediatorRegexs;
			Irreversibles = tempIrreversibles;
			RequestTimeouts = tempRequestTimeouts;
			SameSessionPattern = tempSameSessionPattern;
			MediatorIndex = tempMediatorIndex;
			moduleApiInlineOperationSteps = tempModuleApiInlineOperationSteps;
			ModuleApiSteps = tempModuleApiSteps;
			return this;
		}
		public DispatcherMessage RestorePostOperations()
		{
			EndPointResponse = tempEndPointResponse;
			RequestResponse.OutComingHttpResponseBody = tempOutComingHttpResponseBody;
			RequestResponse.ResponseBody = tempResponseBody;
			return this;
		}

		public DispatcherMessage InitBatchApiData()
		{
			StepCount = requestContext.BatchRequestModel?.StepCount;
			FirstStepIndex = requestContext.BatchRequestModel?.FirstMediatorIndex ?? 0;
			if (!requestContext.Request.BigRequest)
				GlobalInputBody = requestContext.BatchRequestModel?.MainRequestBody ?? requestContext.Request.BodyContent;

			GlobalExtra = requestContext.BatchRequestModel?.GlobalExtraValues ?? new List<Dictionary<string, object>>();
			GlobalResponses = requestContext.BatchRequestModel?.GlobalResponses ?? new List<IResponseMessage>();
			SameSessionPattern = RequestResponse.Module.RequestModuleApi.SameSessionPattern.ToSafeString();
			return this;
		}

		public bool IsRequestBigSize() => requestContext?.Request?.BigRequest ?? false;

		public DispatcherMessage ClearBatchData()
		{
			StepCount = null;
			FirstStepIndex = 0;
			SameSessionPattern = null;
			return this;
		}

		private void InitiateAppsettings(IRequestManager requestManager)
		{
			var moduleApiAppSettings = RequestResponse.Module.RequestModuleApi?.ModuleApiAppSettings;
			var encryptionKey = SystemSettings.PrivateKey;
			if (ApiOptions == null)
				ApiOptions = new Dictionary<string, string>();

			if (moduleApiAppSettings != null && moduleApiAppSettings.Any() && !string.IsNullOrEmpty(encryptionKey))
			{
				var mediatorOptions = requestManager.GetMediatorServiceOptions().Result;
				foreach (var item in moduleApiAppSettings)
				{
					ApiOptions.Add(item.Key, item.IsEncrypted ? Decrypt(encryptionKey, item.Value) : item.Value);

					if (SystemSettings.RequestManagerOptions.UseConfigSettings)
						if (mediatorOptions.ContainsKey(item.Key))
							ApiOptions[item.Key] = mediatorOptions[item.Key];
				}
			}

		}

		public DispatcherMessage(RequestContext requestContext, IRequestManager requestManager, ILogger logger,
			TransactionStorageTemporaryManager transactionStorageTemporaryManager)
		{
			_logger = logger;
			this.transactionStorageTemporaryManager = transactionStorageTemporaryManager;
			_requestManager = requestManager;

			#region InitProps
			RequestResponse = (RequestResponseModel)requestContext.RequestResponse;
			this.requestContext = requestContext;
			moduleApiInlineOperationSteps = RequestResponse.Module.RequestModuleApi.ModuleApiInlineOperationSteps;
			StartTime = DateTime.Now;
			Id = Guid.NewGuid().ToString("N");
			ClientIp = RequestResponse.RequestSenderIp;
			HttpMethod = RequestResponse.HttpMethod;
			ContentType = RequestResponse.ContentType;
			InputContentType = RequestResponse.ContentType;
			AcceptEncoding = RequestResponse.AcceptEncoding;
			ContentEncoding = RequestResponse.ContentEncoding;
			BodyBytes = requestContext.Request.Body;

			ExtraValues = requestContext.BatchRequestModel?.ExtraValues ?? new Dictionary<string, object>();

			RequestHeaders = RequestResponse.RequestHeaders?.ToDictionary(a => a.Key, b => b.Value);
			RecordStepDataRequestHeader = GetRecordStepHeaderValue();
			EndPointModel = RequestResponse.SubscriptionApi?.EndPoints?.FirstOrDefault() ?? new EndPointModel();
			ModuleType = RequestResponse.Module.ModuleType;
			SoapTargetNamespace = RequestResponse.Module.SoapTargetNamespace;
			SoapOutputTag = RequestResponse.Module.RequestModuleApi.SoapOutputTag;
			SoapModuleApiReplaceItems = RequestResponse.Module.RequestModuleApi.SoapModuleApiReplaceItems;
			ModuleSection = RequestResponse.Module.ModuleSection;
			ESBConnectionType = RequestResponse.Module.ESBConnectionType;
			OutPutTransformHeaders = RequestResponse.Module.TransformHeaders?.Where(h => h.HeaderType == HeaderType.Output).ToList();
			Client = RequestResponse.Client;
			ApiKey = RequestResponse.Client.ApiKey;
			ClientId = RequestResponse.Client.Id;
			MediatorNamespace = RequestResponse.Module.RequestModuleApi.MediatorNamespace;
			FlowState = true;
			AuthSchema = RequestResponse.Module.AuthenticationSchema;
			SkipFailedReverse = RequestResponse.Module.RequestModuleApi.SkipFailedReverse;
			RequestResponse = RequestResponse;
			ModuleApiRegexs = RequestResponse.Module.RequestModuleApi.ModuleApiRegexes;
			IrreversibleMediator = RequestResponse.Module.RequestModuleApi.IrreversibleMediator;
			IrReversibleByClient = RequestResponse.Module.RequestModuleApi.IrReversibleByClient;
			RequestId = RequestResponse.RequestId;
			RequestZone = RequestResponse.Module.RequestModuleApi.Zone;
			RequestTimeout = RequestResponse.Module.RequestModuleApi.RequestTimeout;
			ValidAccounts = RequestResponse.Client.ValidAccounts;
			LargFilePaths = requestContext.Request.LargeFilePaths;
			IsServiceLevelTransaction = requestContext.IsServiceLevelTransaction;
            TransactionQueue = RequestResponse.Module.RequestModuleApi.TransactionQueue;
            #endregion

            #region InitObject

            ClearSteps();

			ResponseMessages = new List<ResponseMessage>();
			//SmallReqResModel = new SmallRequestResponseModel();
			ApiOptions = new Dictionary<string, string>();
			StaticValues = new Dictionary<string, string>();

			#endregion
			ApiProps = RequestResponse.Module.RequestModuleApi.ModuleApiProps?.ToDictionary(a => a.Name, a => (object)a.DefaultValue);

			InitiateAppsettings(requestManager);

			StaticValues = RequestResponse.StaticValues;

			if (SystemSettings.DispatcherOptions.AllowMock)
				ImportCustomeOptionFromHeader(RequestResponse);



			if (ContentType.ToLower().StartsWith("multipart/form-data;") && !requestContext.Request.BigRequest)
			{
				MultipartContents = GetMultipartContents().Result;
				ContentType = "multipart/form-data";
			}
			else if (ContentType.ToLower().Contains("urlencoded"))
				if (GetUrlEncodedContents())
					ContentType = "application/x-www-form-urlencoded";


			//no Change location 
			Transactions = new CustomList<Transaction>(this, transactionStorageTemporaryManager);
			if (requestContext.IsServiceLevelTransaction && requestContext.ServiceLevelTransactions.Count > 0)
			{
				Transactions.AddRange(requestContext.ServiceLevelTransactions.Select(m => (Transaction)m));
				TransactionId = Transactions.FirstOrDefault().TransactionId;
			}
		}

		public DispatcherMessage(RequestResponseModel requestResponse, IRequestManager requestManager, RuleEngineModel ruleEngineModel, TransactionStorageTemporaryManager transactionStorageTemporaryManager, RequestContext requestContext)
		{
			_requestManager = requestManager;
			this.requestContext = requestContext;
			RequestResponse = requestResponse;

			var steps = new List<ModuleApiStepModel>();
			foreach (var item in ruleEngineModel.MediatorSteps)
				steps.Add(ModuleApiStepModel.Create(item));
			if (steps.Count > 0)
				RequestResponse.Module.RequestModuleApi.ModuleApiSteps = steps;

			InitiateAppsettings(requestManager);

			#region InitProps

			StartTime = DateTime.Now;
			Id = Guid.NewGuid().ToString("N");
			ClientIp = RequestResponse.RequestSenderIp;
			HttpMethod = RequestResponse.HttpMethod;
			ContentType = RequestResponse.ContentType;
			InputContentType = RequestResponse.ContentType;
			AcceptEncoding = RequestResponse.AcceptEncoding;
			ContentEncoding = RequestResponse.ContentEncoding;
			RequestHeaders = RequestResponse.RequestHeaders.ToDictionary(a => a.Key, b => b.Value); ;
			Client = RequestResponse.Client;
			ApiKey = RequestResponse.Client.ApiKey;
			ClientId = RequestResponse.Client.Id;
			FlowState = true;
			RequestId = RequestResponse.RequestId;
			ValidAccounts = RequestResponse.Client.ValidAccounts;
			Body = ruleEngineModel.JsonRequest;
			ESBConnectionType = ESBConnectionType.PassThrough;
			IsServiceLevelTransaction = requestContext.IsServiceLevelTransaction;
			#endregion

			#region InitObject

			MediatorNamespaces = new List<string>();
			RequestZones = new List<QueueExecutorZone>();
			MediadtorEndPoints = new List<string>();
			EndPointThumbPrints = new List<string>();
			EndPointIncludeCerts = new List<bool>();
			MediatorRegexs = new List<List<MediatorRegexSmallModel>>();
			SkipProviderErrors = new List<int>();
			RequestTimeouts = new List<TimeSpan>();
			Irreversibles = new List<int>();
			ExtraValues = new Dictionary<string, object>();
			GlobalExtra = new List<Dictionary<string, object>>();
			ResponseMessages = new List<ResponseMessage>();
			//SmallReqResModel = new SmallRequestResponseModel();
			EndPointModel = new EndPointModel();

			#endregion
			//ApiProps = RequestResponse.Module.RequestModuleApi.ModuleApiProps.ToDictionary(a => a.Name, a => (object)a.DefaultValue);


			CreateRequestLists(ruleEngineModel.MediatorSteps);


			//no Change location 
			Transactions = new CustomList<Transaction>(this, transactionStorageTemporaryManager);
			if(requestContext.IsServiceLevelTransaction && requestContext.ServiceLevelTransactions.Count > 0)
			{
				Transactions.AddRange(requestContext.ServiceLevelTransactions.Select(m => (Transaction)m));
				TransactionId = Transactions.FirstOrDefault().TransactionId;
			}
		}

		#endregion

		#region Methods       

		public (object, object) GetProviderAndScope()
		{
			return (requestContext.RequestServices, requestContext.Scope);
		}

		private string Decrypt(string encryptKey, string txt)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(txt) && !String.IsNullOrEmpty(encryptKey))
			{
				var csp = new RSACryptoServiceProvider();
				csp.FromXmlString(encryptKey);

				var bytesCypherText = Convert.FromBase64String(txt);
				var bytesPlainTextData = csp.Decrypt(bytesCypherText, false);

				result = Encoding.UTF8.GetString(bytesPlainTextData);
			}
			return result;
		}

		private void CreateRequestLists(string data)
		{
			_logger.LogWarning($"Bad service Definition!!!");
			try
			{
				var items = data.SplitString(";");
				if (items.Any())
				{
					MediatorNamespaces = items
						.Select(a => a.SplitString(",").Length < 1 ? null : a.SplitString(",")[0])
						.ToList();

					//@todo
					//RequestZones = items
					//    .Select(a => a.SplitString(",").Length < 2 ? ActiveMqQueueName.Dmz : (ActiveMqQueueName)int.Parse(a.SplitString(",")[1]))
					//    .ToList();

					MediadtorEndPoints = items
						.Select(a => a.SplitString(",").Length < 3 ? "" : a.SplitString(",")[2])
						.ToList();

					SkipProviderErrors = items
					  .Select(a => a.SplitString(",").Length < 4 ? 0 : int.Parse(a.SplitString(",")[3]))
					  .ToList();
				}
			}

			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private void CreateRequestLists(List<ModuleApiStepModel> models)
		{
			//for asmx methodname must be empty
			if (EndPointModel != null)
				EndPointModel.MethodName = "";

			if (StepCount != null)
				models = models.Skip(FirstStepIndex).Take(StepCount.Value).ToList();

			MediatorNamespaces = models.Select(s => s.NameSpace).ToList();
			RequestZones = models.Select(s => s.Zone).ToList();
			MediadtorEndPoints = models.Select(s => s.UseSimulator && SystemSettings.DispatcherOptions.AllowMock ? (SystemSettings.DispatcherOptions.SimulatorUrl.Trim('/') + '/' + (s.EndPoint.Url != "/" ? new Uri(s.EndPoint.Url).AbsolutePath.Trim('/') : s.EndPoint.Url)).Trim('/') : s.EndPoint.Url).ToList();
			EndPointThumbPrints = models.Select(s => s.EndPoint.ThumbPrint).ToList();
			EndPointIds = models.Select(s => s.EndPoint.Id.ToString()).ToList();
			EndPointIncludeCerts = models.Select(s => s.EndPoint.IncludeCertificate).ToList();
			SkipProviderErrors = models.Select(s => s.SkipProviderErrors).ToList();
			MediatorRegexs = models.Select(s => s.MediatorRegexs).ToList();
			Irreversibles = models.Select(s => s.Reversible).ToList();
			RequestTimeouts = models.Select(s => s.RequestTimeout).ToList();
		}

		private void CreateRequestLists(List<BusinessRuleTemplateMediatorModel> models)
		{
			//for asmx methodname must be empty
			if (EndPointModel != null)
				EndPointModel.MethodName = "";

			if (StepCount != null)
				models = models.Skip(FirstStepIndex).Take(StepCount.Value).ToList();

			MediatorNamespaces = models.Select(s => s.NameSpace).ToList();
			RequestZones = models.Select(s => s.Zone).ToList();
			MediadtorEndPoints = models.Select(s => s.EndPoint?.Url).ToList();
			EndPointIds = models.Select(s => s.EndPoint?.Id.ToString()).ToList();
			EndPointThumbPrints = models.Select(s => s.EndPoint?.ThumbPrint).ToList();
			EndPointIncludeCerts = models.Select(s => s.EndPoint?.IncludeCertificate ?? false).ToList();
			SkipProviderErrors = models.Select(s => s.SkipProviderErrors).ToList();
			MediatorRegexs = models.Select(s => s.MediatorRegexs).ToList();
			Irreversibles = models.Select(s => s.Reversible).ToList();
			RequestTimeouts = models.Select(s => s.RequestTimeout).ToList();
		}

		public string GetMediatorName()
		{
			if ((MediatorNamespaces == null || !MediatorNamespaces.Any()) && string.IsNullOrWhiteSpace(MediatorNamespace))
				return "";

			return MediatorNamespaces.AnyNotNull() ? MediatorNamespaces[MediatorIndex].ToUpperInvariant() : MediatorNamespace.ToUpperInvariant();
		}

		public string GetMediatorUsingVersion()
		{
			string usingVer = null;

			usingVer = RequestResponse.RequestHeaders.FirstOrDefault(m => m.Key.ToLower() == "using-version").Value?.FirstOrDefault();
			try
			{
				var splitedMediators = usingVer?.Split(",");
				if (splitedMediators != null)
					foreach (var item in splitedMediators)
					{
						var splitedVersions = item?.Trim()?.Split(":");
						if (splitedVersions[0] == MediatorIndex.ToString())
							usingVer = splitedVersions[1];
					}
			}
			catch
			{
			}

			if (ModuleApiSteps.AnyNotNull())
			{
				if (string.IsNullOrEmpty(usingVer))
					usingVer = ModuleApiSteps[MediatorIndex]?.UsingVersion;

				if (string.IsNullOrEmpty(usingVer))
					usingVer = ModuleApiSteps[MediatorIndex]?.Mediator?.UsingVersion;
			}

			return usingVer;
		}

		public QueueExecutorZone GetMediatorZone()
		{
			RequestZone = RequestZones.AnyNotNull() ? RequestZones[MediatorIndex] : RequestZone;
			return RequestZone;
		}

		public bool CheckStepUseHttpRequestQueue()
		{
			if (ModuleApiSteps.AnyNotNull())
				return ModuleApiSteps[MediatorIndex].UseHttpRequestQueue;
			else
				return true;
		}

		public void SetSendAckConfigBasedOnApiAndStep()
		{
			if (ModuleApiSteps.AnyNotNull())
				SendAckBeforeProcess = ModuleApiSteps[MediatorIndex].SendAckBeforeProcess;
			else
				SendAckBeforeProcess = RequestResponse.Module.RequestModuleApi.SendAckBeforeProcess;
		}

		public void SetSendAckConfigBasedOnApi()
		{
			SendAckBeforeProcess = RequestResponse.Module.RequestModuleApi.SendAckBeforeProcess;
		}


		string FillParameters(string generatedPattern, string output, string src)
		{
			var matches = System.Text.RegularExpressions.Regex
				.Matches(src, generatedPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);

			if (matches == null || matches.Count == 0)
				return output;

			if (matches[0].Groups == null || matches[0].Groups.Count < 2)
				return output;

			var gValue = matches[0].Groups;

			var valueParams = gValue.Values.Skip(1);
			var reg = new System.Text.RegularExpressions.Regex("{}");
			foreach (var item in valueParams)
				output = reg
						.Replace(output, item.Value, 1);

			return output;
		}



		string FillQueryStringParameters(string generatedPattern, string output, string src)
		{
			var tempGeneratedPattern = $"{generatedPattern}&".Replace("?", "").Replace("&", "");
			var patternParts = tempGeneratedPattern.Split("={}").ToList();
			patternParts.RemoveAt(patternParts.Count - 1);
			var tempSrc = src.Replace("?", "");
			var srcParts = tempSrc.Split("&").ToList();
			var qsKeyAndValues = srcParts.Select(e => e.Split("=")).ToList();

			qsKeyAndValues.RemoveAll(e => !patternParts.Contains(e[0]));
			string qs = "?";
			int maxQsPart = qsKeyAndValues.Count;
			for (int i = 0; i < maxQsPart; i++)
			{
				if (i == (maxQsPart - 1))
				{
					if (qsKeyAndValues[i].Count() > 1)
						qs += $"{qsKeyAndValues[i][0].ToSafeString()}={string.Join("=", qsKeyAndValues[i][1..])}";
					else
						qs += $"{qsKeyAndValues[i][0].ToSafeString()}";
				}

				else
				{
					if (qsKeyAndValues[i].Count() > 1)
						qs += $"{qsKeyAndValues[i][0].ToSafeString()}={string.Join("=", qsKeyAndValues[i][1..])}&";
					else
						qs += $"{qsKeyAndValues[i][0].ToSafeString()}&";
				}
			}
			output = output.Replace(generatedPattern, qs);
			return output;
		}


		public void SetEndPoint()
		{
			if (MediadtorEndPoints.AnyNotNull())
				EndPointModel.EndPointUri = string.IsNullOrWhiteSpace(MediadtorEndPoints[MediatorIndex]) ? EndPointModel.EndPointUri : MediadtorEndPoints[MediatorIndex];

			var endpointUrl = EndPointModel.EndPointUri;
			if (string.IsNullOrWhiteSpace(endpointUrl))
				return;

			if (EndPointModel.EndPointUri.Contains("{}"))
			{
				var generatedPattern = RequestResponse.Module.RequestModuleApi.ApiUrl.Replace("{}", "(.*)");

				EndPointModel.EndPointUri = FillParameters(generatedPattern, EndPointModel.EndPointUri.Split('?')[0], RequestResponse.RequestUri.AbsolutePath) +
					(EndPointModel.EndPointUri.Split('?').Length > 1 ? "?" + EndPointModel.EndPointUri.Split('?')[1] : "");
			}

			if (EndPointModel.EndPointUri.IndexOf("?") != -1)
			{
				var queryPart = endpointUrl.Substring(endpointUrl.IndexOf("?"));
				if (queryPart.Contains("{}"))
				{
					//var generatedPattern = queryPart.Replace("{}", "(.*)");
					EndPointModel.EndPointUri = FillQueryStringParameters(queryPart, EndPointModel.EndPointUri, RequestResponse.RequestUri.Query);
				}
			}

		}

		public void SetEndPoint(string uri, bool append = false)
		{
			if (ModuleApiSteps.AnyNotNull())
			{
				if (append)
				{
					ModuleApiSteps[MediatorIndex].EndPoint.Url = ModuleApiSteps[MediatorIndex].EndPoint.Url.Trim('/') + '/' + uri.Trim('/');
					EndPointModel.EndPointUri = EndPointModel.EndPointUri.Trim('/') + '/' + uri.Trim('/');
				}
				else
				{
					ModuleApiSteps[MediatorIndex].EndPoint.Url = uri;
					EndPointModel.EndPointUri = uri;
				}
			}
		}

		public string GetEndPoint()
		{
			if (MediadtorEndPoints.AnyNotNull())
				return string.IsNullOrWhiteSpace(MediadtorEndPoints[MediatorIndex]) ? EndPointModel.EndPointUri : MediadtorEndPoints[MediatorIndex];
			return EndPointModel.EndPointUri;
		}

		public string GetEndPointThumbPrint()
		{
			return EndPointThumbPrints.AnyNotNull() ? EndPointThumbPrints[MediatorIndex] : string.Empty;
		}

		public string GetEndPointId()
		{
			return EndPointIds.AnyNotNull() ? EndPointIds[MediatorIndex] : string.Empty;
		}

		public bool GetEndPointIncludeCert()
		{
			return EndPointIncludeCerts.AnyNotNull() && EndPointIncludeCerts[MediatorIndex];
		}

		public int GetSkipProviderErrors()
		{
			return SkipProviderErrors.AnyNotNull() ? SkipProviderErrors[MediatorIndex] : 0;
		}

		public List<MediatorRegexSmallModel> GetMediatorRegexs()
		{
			return MediatorRegexs.AnyNotNull() ? MediatorRegexs[MediatorIndex] : null;
		}

		public TimeSpan GetRequestTimeout()
		{
			RequestTimeout = RequestTimeouts.AnyNotNull() ? RequestTimeouts[MediatorIndex] : RequestTimeout;
			return RequestTimeout;
		}

		public bool GetIrreversible()
		{
			Irreversible = IrreversibleMediator?.ToUpperInvariant() == GetMediatorName();
			Irreversible = Irreversibles.AnyNotNull() ? Irreversibles[MediatorIndex] > 0 || Irreversible : Irreversible;
			return Irreversible;
		}

		public bool UseSimulator()
		{
			if (ModuleApiSteps.AnyNotNull() && MediatorIndex < ModuleApiSteps.Count())
				return ModuleApiSteps[MediatorIndex]?.UseSimulator ?? false;

			return false;
		}

		public void CalcRequestMode()
		{
			if (QueueRequest != null)
				RequestMode = ProxyReqKind.QueueRequest;
			else if (DbRequest != null)
				RequestMode = ProxyReqKind.DbRequest;
			else if (FtpRequest != null)
				RequestMode = ProxyReqKind.FtpRequest;
			else if (MailRequest != null)
				RequestMode = ProxyReqKind.MailRequest;
			else if (SftpRequest != null)
				RequestMode = ProxyReqKind.SftpRequest;
			else if (KafkaRequest != null)
				RequestMode = ProxyReqKind.KafkaRequest;
			else
				RequestMode = ProxyReqKind.HttpRequest;
		}

		public void CalcExtraInfo()
		{
			ExtraInfo = new ExtraInfo()
			{
				ModuleId = RequestResponse.Module.Id,
				ModuleName = RequestResponse.Module.Name,
				ModuleApiId = RequestResponse.Module.RequestModuleApi.Id,
				ModuleApiName = RequestResponse.Module.RequestModuleApi.Name,
				MediatorName = GetMediatorName(),
				Zone = RequestResponse.Module.RequestModuleApi.Zone.ToString(),
				RequestAddress = RequestResponse.RequestUri.ToString(),
				EndPointUri = EndPointModel.EndPointUri,
				MediatorIndex = MediatorIndex,
			};
		}

		//public Type GetMediator(IMemoryCache _memoryCache)
		//{
		//    return _memoryCache.Get<Type>(GetMediatorName());
		//}

		public T GetExtraValue<T>(string key)
		{
			return (!ExtraValues.ContainsKey(key)) ? default : (T)ExtraValues[key];
		}

		public Dictionary<string, object> GetExtraValues() => ExtraValues;

		public void SetExtraValue(string key, object value)
		{
			ExtraValues[key] = value;
		}

		public async Task<T> GetTransactionObject<T>(IBackendCacheService cacheService) where T : ITransactionObject
		{
			var transactionKey = GetExtraValue<string>("transactionKey");
			var transaction = await cacheService.GetTransaction<DepositIssueTransactionType>(transactionKey);
			return (T)transaction.TransactionObject;
		}

		public void SetReverseActivation()
		{
			if (Transactions.Any())
				ReverseActivation = true;
		}

		public void ClearInMediatorSteps()
		{
			//LastEndPointResponse = string.IsNullOrWhiteSpace(EndPointResponse) ?
			//                    LastEndPointResponse : EndPointResponse;

			if (MediatorIndex != 0 &&
				(ModuleApiSteps[MediatorIndex].MediatorStepKind == MediatorStepKind.Standard || ModuleApiSteps[MediatorIndex].MediatorStepKind == MediatorStepKind.SelfCallEsb) &&
				GetMediatorName() != "MEDIATOR.EMPTY")
			{
				UrlEncodeParams = null;
				SecondaryBodyBytes = null;
				X_Www_Form_Urlencoded_Content = string.Empty;
				EndPointResponse = string.Empty;
				QueueRequest = null;
				DbRequest = null;
				MultipartContents = null;
				ResponseHeaders = null;
				if (EndPointModel.QueryStrings.Any())
					EndPointModel.QueryStrings.Clear();
			}

			FlowState = true;
			IsPreMediationStep = false;
		}


		public async Task<GetTranasctionModel> GetTransactionId(string transactionId = null, TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null)
		{
			using var activity = ObservabilityHelper.AddToTrace("GetTransactionId", ActivityKind.Consumer, ActivityPriority.Medium);

			activity.SetActivityTag("mediatorIndex", MediatorIndex);
			activity.SetActivityTag("requestId", RequestId);

			if (MediatorIndex == ReqIdMedIndex)
				return _transactionResult;

			ReqIdMedIndex = MediatorIndex;

			if (_transactionResult == null)
			{
				if (string.IsNullOrEmpty(transactionId))
				{
					try
					{
						var model = Body.JsonDeserialize<TransactionInputJsonModel>();
						if (model != null)
							transactionId = !string.IsNullOrEmpty(model.TransactionId) ? model.TransactionId.Trim() : model.UID.Trim();
					}
					catch
					{
					}
				}

				transactionStorageTemporaryManager.InsertTransaction(new ContradictionTransactionHeader(
						transactionId,
						ClientId,
						RequestZone,
						RequestResponse.RequestUrl,
						RequestResponse.Module.Id,
						RequestResponse.Module.RequestModuleApi.Id,
						DateTime.Now,
						RequestNodeKey,
						new List<object>())
					, transactionId);

				var trackerId = "";
				if (RequestHeaders.Any(a => a.Key.ToLower() == "asynctrackerid"))
					trackerId = RequestHeaders.FirstOrDefault(a => a.Key.ToLower() == "asynctrackerid").Value.First();

				_transactionResult = await _requestManager.InsertTransactionId(
					Client,
					RequestId,
					false,
					RequestResponse.Module.RequestModuleApi.Id,
					RequestNodeKey,
					RequesterNodeStartDateTime,
					transactionId,
					state,
					insertDateTime,
					null,
					null,
					Body.Length > 4000 ? Body.Substring(0, 3990) + "..." : Body,
					RequestResponse.Module.Id,
					RequestResponse.RequestUrl,
					requestContext.UserClaim,
					GetBypassTrxDate(),
					trackerId,
					irReversibleByClient: IrReversibleByClient);
			}

			if (_transactionResult.IsSuccess)
			{
				TransactionId = _transactionResult.TransactionId;
				var tempIndex = _transactionResult.Response.TrxExtraPartStartIndex + Transactions.Count;
				_transactionResult.RequestTransactionId = $"{_transactionResult.TransactionId}{(tempIndex > 0 ? $"-{tempIndex}" : "")}";
			}
			else
			{
				if (_transactionResult.HttpStatusCode == 408 || _transactionResult.HttpStatusCode.ToSafeString().StartsWith("5"))
					Transactions = new CustomList<Transaction>(new List<Transaction>() { new Transaction<ReverseTransactionModel>(_transactionResult.TransactionId, ClientId, null, TransactionKind.ReverseInProgressTransaction) });

				_transactionResult.RsCode = new[] { 1644, 0 }.Contains(_transactionResult.RsCode) ? _transactionResult.RsCode : 1056;
			}
			return _transactionResult;
		}

		public async Task<GetTranasctionModel> GetTransactionIdVer02(string transactionId = null, TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string reqUrl = "")
		{
			if (MediatorIndex == ReqIdMedIndex)
				return _transactionResult;

			ReqIdMedIndex = MediatorIndex;

			if (_transactionResult == null)
			{
				if (string.IsNullOrEmpty(transactionId))
				{
					try
					{
						var model = Body.JsonDeserialize<TransactionInputJsonModel>();
						if (model != null)
							transactionId = !string.IsNullOrEmpty(model.TransactionId) ? model.TransactionId.Trim() : model.UID.Trim();
					}
					catch
					{
					}
				}

				string TrxKindStep = null;
				if (StaticValues != null && StaticValues.Any(a => a.Key == "TransactionKindStep"))
					TrxKindStep = StaticValues["TransactionKindStep"];

				transactionStorageTemporaryManager.InsertTransaction(new ContradictionTransactionHeader(
						transactionId,
						ClientId,
						RequestZone,
						RequestResponse.RequestUrl,
						RequestResponse.Module.Id,
						RequestResponse.Module.RequestModuleApi.Id,
						DateTime.Now,
						RequestNodeKey,
						new List<object>())
					, transactionId);

				var trackerId = "";
				if (RequestHeaders.Any(a => a.Key.ToLower() == "asynctrackerid"))
					trackerId = RequestHeaders.FirstOrDefault(a => a.Key.ToLower() == "asynctrackerid").Value.First();

				if (RequestHeaders.Any(a => a.Key.ToLower() == "accesstoken"))
				{
					if (string.IsNullOrEmpty(requestContext.UserClaim))
					{
						var token = RequestHeaders.FirstOrDefault(a => a.Key.ToLower() == "accesstoken").Value.First();
						requestContext.UserClaim = new { AccessToken = token }.ToJson();
					}
				}

				_transactionResult = await _requestManager.InsertTransactionId(
					Client,
					RequestId,
					true,
					RequestResponse.Module.RequestModuleApi.Id,
					RequestNodeKey,
					RequesterNodeStartDateTime,
					transactionId,
					state,
					insertDateTime,
					string.IsNullOrEmpty(reqUrl) ? SystemSettings.RequestManagerOptions.BtsTrxGetOrInsertVer02Url : reqUrl,
					TrxKindStep,
					Body.Length > 4000 ? Body.Substring(0, 3990) + "..." : Body,
					RequestResponse.Module.Id,
					RequestResponse.RequestUrl,
					requestContext.UserClaim,
					GetBypassTrxDate(),
					trackerId,
					Irreversible,
					IrReversibleByClient);

				if (_transactionResult.Response.State == TransactionState.Success)
				{
					requestContext.UserClaim = _transactionResult.UserClaim;
					throw new MediatorException("DuplicateTrx", 1735, "DuplicateTrxResponse", _transactionResult.Response.Body, "GetTrxIdResult", _transactionResult);
				}

			}

			if (_transactionResult.IsSuccess)
			{
				TransactionId = _transactionResult.TransactionId;

				var tempIndex = _transactionResult.Response.TrxExtraPartStartIndex + Transactions.Count;
				if (Irreversible)
					_transactionResult.RequestTransactionId = $"{_transactionResult.TransactionId}{(Transactions.Count > 0 ? $"-{Transactions.Count}" : "")}";
				else
					_transactionResult.RequestTransactionId = $"{_transactionResult.TransactionId}{(tempIndex > 0 ? $"-{tempIndex}" : "")}";

			}
			else if (_transactionResult.HttpStatusCode == 408 || _transactionResult.HttpStatusCode.ToSafeString().StartsWith("5"))
				Transactions = new CustomList<Transaction>(new List<Transaction>() { new Transaction<ReverseTransactionModel>(_transactionResult.TransactionId, ClientId, null, TransactionKind.ReverseInProgressTransaction) { RequestZone = RequestZones[MediatorIndex], SenderNodeKey = RequestNodeKey } });

			return _transactionResult;
		}

		private bool GetBypassTrxDate()
		{
			bool bypassTrxDate = false;
			if (StaticValues != null && StaticValues.Any(a => a.Key == "BypassTrxDate"))
				bypassTrxDate = bool.TryParse(StaticValues["BypassTrxDate"], out bool bypassVal) ? bypassVal : false;

			return bypassTrxDate;
		}

		public async Task<HttpContent> GetHttpContent()
		{
			var bodyStream = new MemoryStream(BodyBytes);
			var content = (HttpContent)new StreamContent(bodyStream);
			content.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse(ContentType);
			var multipartProvider = new MultipartMemoryStreamProvider();
			var multipartContent = await content.ReadAsMultipartAsync(multipartProvider);
			var resultContent = multipartContent.Contents.FirstOrDefault();
			return resultContent;
		}

		private async Task<Dictionary<string, MultipartContent>> GetMultipartContents()
		{
			var bodyStream = new MemoryStream(BodyBytes);
			var content = (HttpContent)new StreamContent(bodyStream);
			content.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse(ContentType);
			var multipartProvider = new MultipartMemoryStreamProvider();
			var multipartContent = await content.ReadAsMultipartAsync(multipartProvider);
			var resultContent = multipartContent.Contents
				.Select(async a => new
				{
					content = new MultipartContent
					{
						FileName = a.Headers?.ContentDisposition?.FileName?.Replace(@"\", "").Replace("\"", "").ToLower(),
						Content = await a.ReadAsByteArrayAsync(),
						FileType = a.Headers.ContentType,
						PropType = a.Headers?.ContentDisposition?.FileName == null ? MultipartPropType.Text : MultipartPropType.File
					},
					PropName = a.Headers?.ContentDisposition?.Name?.Replace(@"\", "").Replace("\"", "").ToLower(),
				}).Select(a => a.Result)
				.ToDictionary(a => a.PropName, a => a.content);

			return resultContent;
		}

		private bool GetUrlEncodedContents()
		{
			var result = true;
			try
			{
				if (!Body.Contains("&") && !Body.Contains("="))
					return false;

				var splitedBodyBytes = Body.SplitString("&");
				UrlEncodeParams = new List<KeyValuePair<string, string>>();

				foreach (var item in splitedBodyBytes)
				{
					var keyValue = item.SplitString("=");
					if (keyValue.Length > 0)
						UrlEncodeParams.Add(new KeyValuePair<string, string>(keyValue.FirstOrDefault() ?? "Undefined", keyValue.LastOrDefault()));
				}
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Invalid ContentType UrlEncoded");
				result = false;
			}
			return result;
		}

		public async Task<T> DeserializeBody<T>()
		{
			var result = Body.JsonDeserialize<T>();

			switch (result)
			{
				case CoreEdghamRequest coreEdghamRequest:
					{
						if (string.IsNullOrWhiteSpace(coreEdghamRequest.UID))
							coreEdghamRequest.UID = await _requestManager.GenerateNewTid(Client);
						break;
					}
				case TransactionalRequestModel transactionalRequestModel:
					{
						transactionalRequestModel.TransactionId = await _requestManager.GenerateNewTid(Client);
						break;
					}
				default:
					break;
			}
			return result;
		}

		public T TransactionObject<T>() where T : ITransactionObject
		{
			return (T)Transaction.TransactionObject;
		}

		private void ImportCustomeOptionFromHeader(RequestResponseModel RequestResponse)
		{
			if (ModuleApiSteps.AnyNotNull())
			{
				var disableSimulator = RequestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "DisableSimulator").Value?.FirstOrDefault();
				if (disableSimulator != null && disableSimulator == "true")
					foreach (var item in ModuleApiSteps)
						ModuleApiSteps[item.Step].UseSimulator = false;

				var simulatorState = RequestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "SimulatorState").Value?.FirstOrDefault();
				if (simulatorState != null && simulatorState.Any())
				{
					var simulatorStateList = simulatorState?.Trim().SplitString(",");
					if (simulatorStateList != null)
						foreach (var item in simulatorStateList)
						{
							var splitedIndex = item?.Trim()?.Split(":");
							if (ModuleApiSteps.Any(s => s.Step == splitedIndex[0].ToSafeInt()))
								ModuleApiSteps[item.SplitString(":")[0].ToSafeInt()].UseSimulator = splitedIndex[1].ToSafeBool();
						}
				}

				var timeout = RequestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "Timeout").Value?.FirstOrDefault();
				if (timeout != null && timeout.Any())
				{
					var timeoutList = timeout?.Trim().SplitString(",");
					if (timeoutList != null)
						foreach (var item in timeoutList)
						{
							var splitedIndex = item?.Trim()?.Split(":");
							if (ModuleApiSteps.Any(s => s.Step == splitedIndex[0].ToSafeInt()))
								ModuleApiSteps[item.SplitString(":")[0].ToSafeInt()].RequestTimeout = TimeSpan.FromMilliseconds(splitedIndex[1].ToSafeDouble());
						}
				}
			}

			var apiOptionsHeader = RequestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "ApiOptions").Value?.FirstOrDefault();
			if (apiOptionsHeader != null && apiOptionsHeader.Any())
			{
				var optionsHeader = apiOptionsHeader.JsonDeserialize<Dictionary<string, string>>();
				foreach (var item in optionsHeader)
					if (ApiOptions.ContainsKey(item.Key))
						ApiOptions[item.Key] = optionsHeader[item.Key];
			}

			var ignoreApiOptionsHeader = RequestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "IgnoreApiOptions").Value?.FirstOrDefault();
			if (ignoreApiOptionsHeader != null && ignoreApiOptionsHeader.Any())
			{
				foreach (var item in ignoreApiOptionsHeader.SplitString(","))
					if (ApiOptions.ContainsKey(item))
						ApiOptions.Remove(item);
			}

			var staticValuesHeader = RequestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "StaticValues").Value?.FirstOrDefault();
			if (staticValuesHeader != null && staticValuesHeader.Any())
			{
				var staticValueHeader = staticValuesHeader.JsonDeserialize<Dictionary<string, string>>();
				foreach (var item in staticValueHeader)
					if (StaticValues.ContainsKey(item.Key))
						StaticValues[item.Key] = staticValueHeader[item.Key];
			}

			var ignoreStaticValuesHeader = RequestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "IgnoreStaticValues").Value?.FirstOrDefault();
			if (ignoreStaticValuesHeader != null && ignoreStaticValuesHeader.Any())
			{
				foreach (var item in ignoreStaticValuesHeader.SplitString(","))
					if (StaticValues.ContainsKey(item))
						StaticValues.Remove(item);
			}
		}

		#region Record Step Data Methods

		private string GetRecordStepHeaderValue()
			=> RequestHeaders.TryGetValue("RecordStepData", out var values) && values is { Length: > 0 }
				   ? values[0]?.Trim().ToLowerInvariant()
				   : null;

		public void RecordedStepsCounter()
		{
			if (_firstRecordStepCountCall == false)
				_firstRecordStepCountCall = true;
			else
				RecordlyApiStepDataIndex++;
		}

		public int GetApiStepOperationsCounter()
			=> ApiStepOperationsCounter;

		public void SetApiStepOperationsCounter()
			=> ApiStepOperationsCounter++;

		public void ResetApiStepOperationsCounter()
			=> ApiStepOperationsCounter = 0;

		public bool HasStepAnyRecordingOperationData(int stepIndex)
			=> ModuleApiSteps.Any(p => p.Step == stepIndex && !string.IsNullOrEmpty(p.RecordStepData));

		public void KeepStepData(ApiStepOperationKind stepOperationKind, int stepIndex)
		{
			if (string.IsNullOrWhiteSpace(RecordStepDataRequestHeader))
				return;

			var currentStep = ModuleApiSteps
				.FirstOrDefault(p => p.Step == stepIndex);

			if (!IsValidStep(currentStep))
				return;

			try
			{
				var recordingFlags = ParseRecordingFlags(currentStep.RecordStepData);
				if (!recordingFlags.Any())
					return;

				if (ShouldRecordFull(recordingFlags))
					AddStepData(stepOperationKind, currentStep.MediatorStepKind, GetApiStepOperationsCounter(), currentStep.NameSpace);
				else
					ProcessConditionalRecording(recordingFlags, stepOperationKind, currentStep.MediatorStepKind, GetApiStepOperationsCounter(), currentStep.NameSpace);

				SetApiStepOperationsCounter();
			}
			catch (Exception ex)
			{
				LogStepError(currentStep, ex);
			}
		}

		private bool IsValidStep(ModuleApiStepModel step)
			=> step != null && !string.IsNullOrWhiteSpace(step.RecordStepData);

		private List<int> ParseRecordingFlags(string recordStepData)
			=> recordStepData?
				.Split(',')
				.Select(x => int.TryParse(x.Trim(), out int num) ? num : 0)
				.Where(num => num != 0)
				.ToList() ?? new List<int>();

		private bool ShouldRecordFull(List<int> recordingFlags)
			=> Enum.GetValues(typeof(RecordStepData)).Length == recordingFlags.Count() ? true : false;

		private void AddStepData(
			ApiStepOperationKind operationKind,
			MediatorStepKind mediatorStepKind,
			int stepIndex,
			string mediatorNamespace)
		{
			var key = CurrentRecordStepCacheKey + "." + GenerateStepKey(operationKind, mediatorStepKind, stepIndex, mediatorNamespace);
			var value = RecordStepDataModel.RecordMediatorData(this, operationKind, stepIndex).ToJson();

			ModuleApiStepsData.Add((key, value));
		}

		public void RecordRequestDetailData()
			=> ModuleApiStepsData.Add(
			(
				"ModuleApiRequestDetail",
				ModuleApiRequestDataModel.Set(this).ToJson()
			));

		private string GenerateStepKey(ApiStepOperationKind operationKind, MediatorStepKind mediatorStepKind, int stepIndex, string mediatorNamespace)
		   => string.IsNullOrWhiteSpace(InnerOperationStepKind)
			 ? $"{operationKind.ToString()}-{mediatorNamespace}"
			 : $"{InnerOperationStepKind}-{operationKind}-{mediatorNamespace}";

		private void ProcessConditionalRecording(
			List<int> recordingFlags,
			ApiStepOperationKind operationKind,
			MediatorStepKind mediatorStepKind,
			int stepIndex,
			string mediatorNamespace)
		{
			var shouldRecord = operationKind switch
			{
				ApiStepOperationKind.InFlow => recordingFlags.Contains((int)RecordStepData.InFlow),
				ApiStepOperationKind.EndPoint => recordingFlags.Contains((int)RecordStepData.ExecuteRequest),
				ApiStepOperationKind.OutFlow => recordingFlags.Contains((int)RecordStepData.OutFlow),
				_ => false
			};

			if (shouldRecord)
				AddStepData(operationKind, mediatorStepKind, stepIndex, mediatorNamespace);
		}

		public void GenerateCurrentRecordStepCacheKey(int stepIndex)
		{
			if (CheckCacheKeyValidation())
				return;

			var apiStep = GetApiStep(stepIndex);
			if (apiStep == null)
				return;

			UpdateStepCounter();

			CurrentRecordStepCacheKey = GenerateCacheKey(apiStep);
		}

		private bool CheckCacheKeyValidation()
			=> !string.IsNullOrWhiteSpace(CurrentRecordStepCacheKey) && !string.IsNullOrWhiteSpace(InnerOperationStepKind);

		private ModuleApiStepModel GetApiStep(int stepIndex)
			=> ModuleApiSteps.FirstOrDefault(p => p.Step == stepIndex);

		private void UpdateStepCounter()
		{
			RecordedStepsCounter();
			ResetApiStepOperationsCounter();
		}

		private string GenerateCacheKey(ModuleApiStepModel apiStep)
		   => apiStep.OperationKind == ApiStepOperationKind.Standard ?
			  $"MainStep-{apiStep.NameSpace}" :
			  $"{apiStep.OperationKind}-{apiStep.NameSpace}";

		private void LogStepError(ModuleApiStepModel step, Exception ex)
			=> _logger.LogError(
					$"KeepStepData Error - Request: {RequestId}, " +
					$"Namespace: {step?.NameSpace}, " +
					$"Error: {ex.Message}",
					ex);

		#endregion

		public void Dispose()
		{
			Body = null;
			BodyBytes = null;
			SecondaryBodyBytes = null;
		}

		#endregion
	}
}