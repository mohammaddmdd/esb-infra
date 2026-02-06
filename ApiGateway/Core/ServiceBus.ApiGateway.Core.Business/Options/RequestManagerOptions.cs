using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class RequestManagerOptions
	{
		#region Filed

		private string _btsTrxGetOrInsertVer01Path = "Transaction/GetOrInsertVer01";
		private string _btsTrxGetOrInsertVer02Path = "Transaction/GetOrInsertVer02";
		private string _btsCheckExistsByTrxIdPath = "Transaction/CheckExistsById";
		private string _btsAsyncRequestInsertPath = "AsyncRequest/GetOrInsertAsyncReq";
		private string _btsAsyncInquiryInsertPath = "AsyncInquiry/InsertReq";

		#endregion

		#region Properties

		public string AllApisCharacter { get; set; }
		public string NoApiCharacter { get; set; }
		public string CacheExpiryInSecond { get; set; }
		public string TidExpiryInMinutes { get; set; }
		public string CIFSessionCacheExpiryInMinutes { get; set; }
		public string EncryptionPrivateKeyFileUriPrefix { get; set; }
		public string RequestQueueName { get; set; }
		public bool UseQueueForSyncRequest { get; set; }
		public bool SupportAsyncRequest { get; set; }
		public bool SupportAsyncInquiryRequest { get; set; }
		public int MaxAsyncTryTime { get; set; }//second
		public int AsyncInquiryStepCount { get; set; }//تعداد قابل برداشت برای اجرای درخواست
		public string CompanyCode { get; set; }
		public string CompanyInitial { get; set; }
		/// <summary>
		/// آدرس سرویس دریافت لیست خطاهای مشترک
		/// </summary>
		public string ResultMessagesServiceUrl { get; set; }
		public string EsbSecurityServiceAddress { get; set; }
		public double EsbSecurityServiceTimeOut { get; set; }
		public Dictionary<string, string> MediatorOptions { get; set; } = new Dictionary<string, string>();
		public EsbRequestPattern UseHttpRequestQueue { get; set; }
		public string AccountTypePattern { get; set; }
		public string DepositTypePattern { get; set; }
		public string IBANTypePattern { get; set; }
		public string MediatorFileDirectory { get; set; }
		public int MediatorWatcherInterval { get; set; }
		public DateTime MediatorWatcherStartTime { get; set; }
		public bool MediatorWatcherEnabled { get; set; }
		public bool EnableSHA1OnPassword { get; set; }
		public bool TestModeEnable { get; set; }
		public int SystemSettingsJobInterval { get; set; }
		public DateTime SystemSettingsJobStartTime { get; set; }
		public bool SystemSettingsJobEnabled { get; set; }
		public bool ThrottleJobEnabled { get; set; }
		public string ThrottleJobCronExpression { get; set; }
		public bool ThrottleDatabaseBackupDaily { get; set; }
		public bool AlwaysIncrementDailyThrottle { get; set; }
		public string RefNumberPrefix { get; set; }
		public bool LogInputBody { get; set; }
		public string ValidOAuthHeaders { get; set; }
		public string BtsTrxGetOrInsertVer01Url
		{
			get
			{
				return BtsUrl + _btsTrxGetOrInsertVer01Path;
			}
			set
			{
				_btsTrxGetOrInsertVer01Path = value;
			}
		}
		public string BtsTrxGetOrInsertVer02Url
		{
			get
			{
				return BtsUrl + _btsTrxGetOrInsertVer02Path;
			}
			set
			{
				_btsTrxGetOrInsertVer02Path = value;
			}
		}
		public string BtsCheckExistsByTrxIdUrl
		{
			get
			{
				return BtsUrl + _btsCheckExistsByTrxIdPath;
			}
			set
			{
				_btsCheckExistsByTrxIdPath = value;
			}
		}
		public string BtsAsyncRequestInsertUrl
		{
			get
			{
				return BtsUrl + _btsAsyncRequestInsertPath;
			}
			set
			{
				_btsAsyncRequestInsertPath = value;
			}
		}

		public string BtsAsyncInquiryRequestInsertUrl
		{
			get
			{
				return BtsUrl + _btsAsyncInquiryInsertPath;
			}
			set
			{
				_btsAsyncInquiryInsertPath = value;
			}
		}
		public string BtmZone { get; set; }
		public string ForwardIpHeader { get; set; }
		public bool LogRequestAsync { get; set; }
		public bool PersistRequestCacheAsync { get; set; }
		public bool EsbEnableCaching { get; set; }
		public string AsyncRequestListenQueueName { get; set; }
		public int AsyncRequestConcurrentConsumers { get; set; }
		public int AsyncRequestAcknowledgementMode { get; set; }
		public int AsyncRequestHttpRequestTimeout { get; set; }
		public string EsbSymmetricKey { get; set; }
		public string AsyncRequestSenderIps { get; set; }
		public string StaticTransformInputHeaders { get; set; }
		public string AsyncRequestTrackerIdHeaderName { get; set; }
		public string AsyncRequestCallBackUrlHeaderName { get; set; }
		public string CurrentEsbUrl { get; set; }
		public bool ActiveErrorList { get; set; }
		public bool CheckThrottleLimitations { get; set; }
		public bool NormalizeDatetimeOnJson { get; set; }
		public string DatetimeFormat { get; set; }
		public bool UseConfigSettings { get; set; }
		public string GroupServiceAccpetRsCode { get; set; }
		public bool UseFormUrlEncodedContent { get; set; }
		public bool EnableBatchRequestLogging { get; set; }
		public int RequestLoggingBatchCount { get; set; }
		public string DbType { get; set; }
		public bool ValidateTransactionIdDate { get; set; }
		public string AcceptableAsyncRsCodes { get; set; }
		public string RetryableRsCodes { get; set; }
		public string BtsUrl { get; set; }
		public bool EnableNewHeaderStrategy { get; set; }
		public string AcceptableFileTypes { get; set; }
		public int RampUpTime { get; set; }
		public int RampUpRequestCount { get; set; }
		public bool UseSplitQuery { get; set; }
		public bool UseConcurrentDictionaryForApiInputType { get; set; }

		#region CircuitBreaker
		public bool CircuitBreakerActivation { get; set; }
		public int CircuitBreakerFailureTreshhold { get; set; }
		public int CircuitBreakeTimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds { get; set; }
		public string CircuitBreakeFailureHttpStatusCodes { get; set; }
		public bool CircuitBreakeUseConnectionPool { get; set; }
		public bool CircuitBreakerLogInfoActivation { get; set; }
		public int CircuitBreakeNumberOfAccumulatedHistoriesToPersist { get; set; }
		public int CircuitBreakeTimerForPersistHistoryInSeconds { get; set; }
		#endregion

		public string SwitchSymmetricKey { get; set; }
		public string FtpDownloadAllowMaximumFileLength { get; set; }
		public string FtpDownloadBufferSize { get; set; }
		public bool GrantAccessAutomatically { get; set; }
		public string ParametricModules { get; set; }
		public bool LoadMediatorsFromDB { get; set; }
		public string ServicesWithBigFiles { get; set; } = "";
		public string ServicesWithBigFilesWithDigitalSign { get; set; } = "";
		public long? MaxIncommingRequestLength { get; set; }
		public DateTime? TrxArchiveDateTime { get; set; }
		public bool EnableBuiltInProxy { get; set; }
		public string RefNumberJobCronExpression { get; set; }
		public bool RefNumberJobEnabled { get; set; }
		#endregion

		public string LargeFileSftpPath { get; set; }
		public int LargeFileSftpPort { get; set; }
		public string LargeFileSftpAddress { get; set; }
		public string LargeFileSftpUsername { get; set; }
		public string LargeFileSftpPassword { get; set; }
		public bool EnableAmq { get; set; }
		public bool EnableAutoContradiction { get; set; }
		public bool EnableEmbededActiveMq { get; set; }
		public string EmbededActiveMqHealthCheckUrl { get; set; }
		public int EmbededActiveMqHealthCheckTimeout { get; set; }
		public string EmbededActiveMqUiUsername { get; set; }
		public string EmbededActiveMqUiPassword { get; set; }
		public string ClientIdsWithoutOrgCheck { get; set; }
		public int ResponseBodyLogPartSize { get; set; }
        public double RecordStepDataTTL { get; set; }

        public void Update(RequestManagerOptions options)
		{
			AllApisCharacter = options.AllApisCharacter;
			NoApiCharacter = options.NoApiCharacter;
			CacheExpiryInSecond = options.CacheExpiryInSecond;
			TidExpiryInMinutes = options.TidExpiryInMinutes;
			CIFSessionCacheExpiryInMinutes = options.CIFSessionCacheExpiryInMinutes;
			EncryptionPrivateKeyFileUriPrefix = options.EncryptionPrivateKeyFileUriPrefix;
			RequestQueueName = options.RequestQueueName;
			UseQueueForSyncRequest = options.UseQueueForSyncRequest;
			SupportAsyncRequest = options.SupportAsyncRequest;
			SupportAsyncInquiryRequest = options.SupportAsyncInquiryRequest;
			MaxAsyncTryTime = options.MaxAsyncTryTime;
			AsyncInquiryStepCount = options.AsyncInquiryStepCount;
			CompanyCode = options.CompanyCode;
			CompanyInitial = options.CompanyInitial;
			ResultMessagesServiceUrl = options.ResultMessagesServiceUrl;
			EsbSecurityServiceAddress = options.EsbSecurityServiceAddress;
			EsbSecurityServiceTimeOut = options.EsbSecurityServiceTimeOut;
			MediatorOptions = options.MediatorOptions;
			UseHttpRequestQueue = options.UseHttpRequestQueue;
			AccountTypePattern = options.AccountTypePattern;
			DepositTypePattern = options.DepositTypePattern;
			IBANTypePattern = options.IBANTypePattern;
			MediatorFileDirectory = options.MediatorFileDirectory;
			MediatorWatcherInterval = options.MediatorWatcherInterval;
			MediatorWatcherStartTime = options.MediatorWatcherStartTime;
			MediatorWatcherEnabled = options.MediatorWatcherEnabled;
			EnableSHA1OnPassword = options.EnableSHA1OnPassword;
			TestModeEnable = options.TestModeEnable;
			SystemSettingsJobInterval = options.SystemSettingsJobInterval;
			SystemSettingsJobStartTime = options.SystemSettingsJobStartTime;
			SystemSettingsJobEnabled = options.SystemSettingsJobEnabled;
			ThrottleJobEnabled = options.ThrottleJobEnabled;
			ThrottleJobCronExpression = options.ThrottleJobCronExpression;
			ThrottleDatabaseBackupDaily = options.ThrottleDatabaseBackupDaily;
			AlwaysIncrementDailyThrottle = options.AlwaysIncrementDailyThrottle;
			RefNumberPrefix = options.RefNumberPrefix;
			LogInputBody = options.LogInputBody;
			ValidOAuthHeaders = options.ValidOAuthHeaders;
			BtmZone = options.BtmZone;
			ForwardIpHeader = options.ForwardIpHeader;
			LogRequestAsync = options.LogRequestAsync;
			PersistRequestCacheAsync = options.PersistRequestCacheAsync;
			EsbEnableCaching = options.EsbEnableCaching;
			AsyncRequestListenQueueName = options.AsyncRequestListenQueueName;
			AsyncRequestConcurrentConsumers = options.AsyncRequestConcurrentConsumers;
			AsyncRequestAcknowledgementMode = options.AsyncRequestAcknowledgementMode;
			AsyncRequestHttpRequestTimeout = options.AsyncRequestHttpRequestTimeout;
			EsbSymmetricKey = options.EsbSymmetricKey;
			AsyncRequestSenderIps = options.AsyncRequestSenderIps;
			StaticTransformInputHeaders = options.StaticTransformInputHeaders;
			AsyncRequestTrackerIdHeaderName = options.AsyncRequestTrackerIdHeaderName;
			AsyncRequestCallBackUrlHeaderName = options.AsyncRequestCallBackUrlHeaderName;
			CurrentEsbUrl = options.CurrentEsbUrl;
			ActiveErrorList = options.ActiveErrorList;
			CheckThrottleLimitations = options.CheckThrottleLimitations;
			NormalizeDatetimeOnJson = options.NormalizeDatetimeOnJson;
			DatetimeFormat = options.DatetimeFormat;
			UseConfigSettings = options.UseConfigSettings;
			GroupServiceAccpetRsCode = options.GroupServiceAccpetRsCode;
			UseFormUrlEncodedContent = options.UseFormUrlEncodedContent;
			EnableBatchRequestLogging = options.EnableBatchRequestLogging;
			RequestLoggingBatchCount = options.RequestLoggingBatchCount;
			DbType = options.DbType;
			ValidateTransactionIdDate = options.ValidateTransactionIdDate;
			AcceptableAsyncRsCodes = options.AcceptableAsyncRsCodes;
			RetryableRsCodes = options.RetryableRsCodes;
			BtsUrl = options.BtsUrl;
			EnableNewHeaderStrategy = options.EnableNewHeaderStrategy;
			AcceptableFileTypes = options.AcceptableFileTypes;
			RampUpTime = options.RampUpTime;
			RampUpRequestCount = options.RampUpRequestCount;
			UseSplitQuery = options.UseSplitQuery;
			UseConcurrentDictionaryForApiInputType = options.UseConcurrentDictionaryForApiInputType;
			CircuitBreakerActivation = options.CircuitBreakerActivation;
			CircuitBreakerFailureTreshhold = options.CircuitBreakerFailureTreshhold;
			CircuitBreakeTimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds = options.CircuitBreakeTimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds;
			CircuitBreakeFailureHttpStatusCodes = options.CircuitBreakeFailureHttpStatusCodes;
			CircuitBreakeUseConnectionPool = options.CircuitBreakeUseConnectionPool;
			CircuitBreakerLogInfoActivation = options.CircuitBreakerLogInfoActivation;
			CircuitBreakeNumberOfAccumulatedHistoriesToPersist = options.CircuitBreakeNumberOfAccumulatedHistoriesToPersist;
			CircuitBreakeTimerForPersistHistoryInSeconds = options.CircuitBreakeTimerForPersistHistoryInSeconds;
			SwitchSymmetricKey = options.SwitchSymmetricKey;
			FtpDownloadAllowMaximumFileLength = options.FtpDownloadAllowMaximumFileLength;
			FtpDownloadBufferSize = options.FtpDownloadBufferSize;
			GrantAccessAutomatically = options.GrantAccessAutomatically;
			ParametricModules = options.ParametricModules;
			LoadMediatorsFromDB = options.LoadMediatorsFromDB;
			ServicesWithBigFiles = options.ServicesWithBigFiles;
			ServicesWithBigFilesWithDigitalSign = options.ServicesWithBigFilesWithDigitalSign;
			MaxIncommingRequestLength = options.MaxIncommingRequestLength;
			TrxArchiveDateTime = options.TrxArchiveDateTime;
			EnableBuiltInProxy = options.EnableBuiltInProxy;
			RefNumberJobCronExpression = options.RefNumberJobCronExpression;
			RefNumberJobEnabled = options.RefNumberJobEnabled;
			LargeFileSftpPath = options.LargeFileSftpPath;
			LargeFileSftpPort = options.LargeFileSftpPort;
			LargeFileSftpAddress = options.LargeFileSftpAddress;
			LargeFileSftpUsername = options.LargeFileSftpUsername;
			LargeFileSftpPassword = options.LargeFileSftpPassword;
			EnableAmq = options.EnableAmq;
			EnableAutoContradiction = options.EnableAutoContradiction;
			EnableEmbededActiveMq = options.EnableEmbededActiveMq;
			EmbededActiveMqHealthCheckUrl = options.EmbededActiveMqHealthCheckUrl;
			EmbededActiveMqHealthCheckTimeout = options.EmbededActiveMqHealthCheckTimeout;
			EmbededActiveMqUiUsername = options.EmbededActiveMqUiUsername;
			EmbededActiveMqUiPassword = options.EmbededActiveMqUiPassword;
			ClientIdsWithoutOrgCheck = options.ClientIdsWithoutOrgCheck;
			ResponseBodyLogPartSize = options.ResponseBodyLogPartSize;
			RecordStepDataTTL = options.RecordStepDataTTL;
		}
	}
}


