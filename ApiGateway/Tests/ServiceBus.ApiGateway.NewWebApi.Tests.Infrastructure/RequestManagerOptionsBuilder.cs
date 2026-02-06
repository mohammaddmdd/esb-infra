using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class RequestManagerOptionsBuilder
    {
        #region properties & constructors

        private string _allApisCharacter = "x";
        private string _noApiCharacter = "-";
        private string _cacheExpiryInSecond = "1200";
        private string _tidExpiryInMinutes = "10";
        private string _cIFSessionCacheExpiryInMinutes = "300000";
        private string _encryptionPrivateKeyFileUriPrefix = "E:\\";
        private string _requestQueueName = "test";
        private bool _useQueueForSyncRequest = false;
        private bool _supportAsyncRequest = true;
        private int _maxAsyncTryTime = 7200;
        private string _companyCode = "1000";
        private string _companyInitial = "C";
        private string _resultMessagesServiceUrl = "http://10.100.8.22:12003/utility/EsbMessages";
        private string _esbSecurityServiceAddress = "http://10.100.8.22:8085/security";
        private double _esbSecurityServiceTimeOut = 10000;
        private Dictionary<string, string> _mediatorOptions = new Dictionary<string, string>();
        private bool _useHttpRequestQueue = true;
        private string _accountTypePattern = "(\\d{1})-(\\w+)-(\\w+)-(\\w{3})-(\\d+)";
        private string _depositTypePattern = "^[0-9]*$";
        private string _iBANTypePattern = "^IR[0-9]*$";
        private string _mediatorFileDirectory = "D:\\Mediators";
        private int _mediatorWatcherInterval = 10000;
        private DateTime _mediatorWatcherStartTime = new DateTime();
        private bool _mediatorWatcherEnabled = false;
        private bool _enableSHA1OnPassword = false;
        private bool _testModeEnable = false;
        private int _systemSettingsJobInterval = 60000;
        private DateTime _systemSettingsJobStartTime = new DateTime();
        private bool _systemSettingsJobEnabled = false;
        private string _refNumberPrefix = "10";
        private bool _logInputBody = true;
        private string _btsTrxGetOrInsertVer01Url = "http://10.100.8.22:12007/BTS/Transaction/GetOrInsertVer01";
        private string _btsTrxGetOrInsertVer02Url = "http://10.100.8.22:12007/BTS/Transaction/GetOrInsertVer02";
        private string _btsCheckExistsByTrxIdUrl = "http://10.100.8.22:12007/BTS/Transaction/CheckExistsById";
        private string _btsAsyncRequestInsertUrl = "http://10.100.8.22:12007/BTS/AsyncRequest/GetOrInsertAsyncReq";
        //todo: incomplete
        //private int _btmZone = 0;
        private string _forwardIpHeader = "HTTP_X_FORWARDED_FOR";
        private bool _logRequestAsync = true;
        private bool _persistRequestCacheAsync = true;
        private bool _esbEnableCaching = true;
        private string _asyncRequestListenQueueName = "EsbAsyncRequest?consumer.prefetchSize=1000";
        private int _asyncRequestConcurrentConsumers = 1;
        private int _asyncRequestAcknowledgementMode = 2;
        private int _asyncRequestHttpRequestTimeout = 30000000;
        private string _esbSymmetricKey = "3EE67EC3-FF27-4A86-853E-8617B0C9D4D2";
        private string _asyncRequestSenderIps = "::1";
        private string _staticTransformInputHeaders = "Accept-Version,AsyncTrackerId,AsyncCallBackUrl,UseCache,CacheKey,ExpireTime,AcceptResponse";
        private string _asyncRequestTrackerIdHeaderName = "AsyncTrackerId";
        private string _asyncRequestCallBackUrlHeaderName = "AsyncCallBackUrl";
        private string _currentEsbUrl = "http://localhost:12000";
        private bool _activeErrorList = true;
        private bool _checkThrottleLimitations = false;
        private bool _normalizeDatetimeOnJson = true;
        private string _datetimeFormat = "MM/dd/yyyy HH:mm:ss.fff";
        private bool _useConfigSettings = false;
        private string _groupServiceAccpetRsCode = "1,1735";
        private bool _useFormUrlEncodedContent = false;
        private bool _enableBatchRequestLogging = false;
        private int _requestLoggingBatchCount = 1;
        private string _dbType = "sql";
        private bool _validateTransactionIdDate = true;
        private string _acceptableAsyncRsCodes = "1";
        private string _btsUrl = "http://10.100.8.22:12007/BTM/";

        #endregion

        #region method

        public RequestManagerOptionsBuilder WithAllApisCharacter(string allApisCharacter)
        {
            _allApisCharacter = allApisCharacter;
            return this;
        }

        public RequestManagerOptionsBuilder WithNoApiCharacter(string noApiCharacter)
        {
            _noApiCharacter = noApiCharacter;
            return this;
        }

        public RequestManagerOptionsBuilder WithCacheExpiryInSecond(string cacheExpiryInSecond)
        {
            _cacheExpiryInSecond = cacheExpiryInSecond;
            return this;
        }

        public RequestManagerOptionsBuilder WithTidExpiryInMinutes(string tidExpiryInMinutes)
        {
            _tidExpiryInMinutes = tidExpiryInMinutes;
            return this;
        }

        public RequestManagerOptionsBuilder WithCIFSessionCacheExpiryInMinutes(string cIFSessionCacheExpiryInMinutes)
        {
            _cIFSessionCacheExpiryInMinutes = cIFSessionCacheExpiryInMinutes;
            return this;
        }

        public RequestManagerOptionsBuilder WithEncryptionPrivateKeyFileUriPrefix(string encryptionPrivateKeyFileUriPrefix)
        {
            _encryptionPrivateKeyFileUriPrefix = encryptionPrivateKeyFileUriPrefix;
            return this;
        }

        public RequestManagerOptionsBuilder WithRequestQueueName(string requestQueueName)
        {
            _requestQueueName = requestQueueName;
            return this;
        }

        public RequestManagerOptionsBuilder WithUseQueueForSyncRequest(bool useQueueForSyncRequest)
        {
            _useQueueForSyncRequest = useQueueForSyncRequest;
            return this;
        }

        public RequestManagerOptionsBuilder WithSupportAsyncRequest(bool supportAsyncRequest)
        {
            _supportAsyncRequest = supportAsyncRequest;
            return this;
        }

        public RequestManagerOptionsBuilder WithMaxAsyncTryTime(int maxAsyncTryTime)
        {
            _maxAsyncTryTime = maxAsyncTryTime;
            return this;
        }

        public RequestManagerOptionsBuilder WithCompanyCode(string companyCode)
        {
            _companyCode = companyCode;
            return this;
        }

        public RequestManagerOptionsBuilder WithCompanyInitial(string companyInitial)
        {
            _companyInitial = companyInitial;
            return this;
        }

        public RequestManagerOptionsBuilder WithResultMessagesServiceUrl(string resultMessagesServiceUrl)
        {
            _resultMessagesServiceUrl = resultMessagesServiceUrl;
            return this;
        }

        public RequestManagerOptionsBuilder WithEsbSecurityServiceAddress(string esbSecurityServiceAddress)
        {
            _esbSecurityServiceAddress = esbSecurityServiceAddress;
            return this;
        }

        public RequestManagerOptionsBuilder WithEsbSecurityServiceTimeOut(double esbSecurityServiceTimeOut)
        {
            _esbSecurityServiceTimeOut = esbSecurityServiceTimeOut;
            return this;
        }

        public RequestManagerOptionsBuilder WithMediatorOptions(Dictionary<string, string> mediatorOptions)
        {
            _mediatorOptions = mediatorOptions;
            return this;
        }

        public RequestManagerOptionsBuilder WithUseHttpRequestQueue(bool useHttpRequestQueue)
        {
            _useHttpRequestQueue = useHttpRequestQueue;
            return this;
        }

        public RequestManagerOptionsBuilder WithAccountTypePattern(string accountTypePattern)
        {
            _accountTypePattern = accountTypePattern;
            return this;
        }

        public RequestManagerOptionsBuilder WithDepositTypePattern(string depositTypePattern)
        {
            _depositTypePattern = depositTypePattern;
            return this;
        }

        public RequestManagerOptionsBuilder WithIBANTypePattern(string iBANTypePattern)
        {
            _iBANTypePattern = iBANTypePattern;
            return this;
        }

        public RequestManagerOptionsBuilder WithMediatorFileDirectory(string mediatorFileDirectory)
        {
            _mediatorFileDirectory = mediatorFileDirectory;
            return this;
        }

        public RequestManagerOptionsBuilder WithMediatorWatcherInterval(int mediatorWatcherInterval)
        {
            _mediatorWatcherInterval = mediatorWatcherInterval;
            return this;
        }

        public RequestManagerOptionsBuilder WithMediatorWatcherStartTime(DateTime mediatorWatcherStartTime)
        {
            _mediatorWatcherStartTime = mediatorWatcherStartTime;
            return this;
        }

        public RequestManagerOptionsBuilder WithMediatorWatcherEnabled(bool mediatorWatcherEnabled)
        {
            _mediatorWatcherEnabled = mediatorWatcherEnabled;
            return this;
        }

        public RequestManagerOptionsBuilder WithEnableSHA1OnPassword(bool enableSHA1OnPassword)
        {
            _enableSHA1OnPassword = enableSHA1OnPassword;
            return this;
        }

        public RequestManagerOptionsBuilder WithTestModeEnabled(bool testModeEnable)
        {
            _testModeEnable = testModeEnable;
            return this;
        }

        public RequestManagerOptionsBuilder WithSystemSettingsJobInterval(int systemSettingsJobInterval)
        {
            _systemSettingsJobInterval = systemSettingsJobInterval;
            return this;
        }

        public RequestManagerOptionsBuilder WithSystemSettingsJobStartTime(DateTime systemSettingsJobStartTime)
        {
            _systemSettingsJobStartTime = systemSettingsJobStartTime;
            return this;
        }

        public RequestManagerOptionsBuilder WithSystemSettingsJobEnabled(bool systemSettingsJobEnabled)
        {
            _systemSettingsJobEnabled = systemSettingsJobEnabled;
            return this;
        }

        public RequestManagerOptionsBuilder WithRefNumberPrefix(string refNumberPrefix)
        {
            _refNumberPrefix = refNumberPrefix;
            return this;
        }

        public RequestManagerOptionsBuilder WithLogInputBody(bool logInputBody)
        {
            _logInputBody = logInputBody;
            return this;
        }

        public RequestManagerOptionsBuilder WithBtsTrxGetOrInsertVer01Url(string btsTrxGetOrInsertVer01Url)
        {
            _btsTrxGetOrInsertVer01Url = btsTrxGetOrInsertVer01Url;
            return this;
        }

        public RequestManagerOptionsBuilder WithBtsTrxGetOrInsertVer02Url(string btsTrxGetOrInsertVer02Url)
        {
            _btsTrxGetOrInsertVer02Url = btsTrxGetOrInsertVer02Url;
            return this;
        }

        public RequestManagerOptionsBuilder WithBtsCheckExistsByTrxIdUrl(string btsCheckExistsByTrxIdUrl)
        {
            _btsCheckExistsByTrxIdUrl = btsCheckExistsByTrxIdUrl;
            return this;
        }

        public RequestManagerOptionsBuilder WithBtsAsyncRequestInsertUrl(string btsAsyncRequestInsertUrl)
        {
            _btsAsyncRequestInsertUrl = btsAsyncRequestInsertUrl;
            return this;
        }

        //public RequestManagerOptionsBuilder WithBtmZone(int btmZone)
        //{
        //    _btmZone = btmZone;
        //    return this;
        //}

        public RequestManagerOptionsBuilder WithForwardIpHeader(string forwardIpHeader)
        {
            _forwardIpHeader = forwardIpHeader;
            return this;
        }

        public RequestManagerOptionsBuilder WithLogRequestAsync(bool logRequestAsync)
        {
            _logRequestAsync = logRequestAsync;
            return this;
        }

        public RequestManagerOptionsBuilder WithPersistRequestCacheAsync(bool persistRequestCacheAsync)
        {
            _persistRequestCacheAsync = persistRequestCacheAsync;
            return this;
        }

        public RequestManagerOptionsBuilder WithEsbEnableCaching(bool esbEnableCaching)
        {
            _esbEnableCaching = esbEnableCaching;
            return this;
        }

        public RequestManagerOptionsBuilder WithAsyncRequestListenQueueName(string asyncRequestListenQueueName)
        {
            _asyncRequestListenQueueName = asyncRequestListenQueueName;
            return this;
        }

        public RequestManagerOptionsBuilder WithAsyncRequestConcurrentConsumers(int asyncRequestConcurrentConsumers)
        {
            _asyncRequestConcurrentConsumers = asyncRequestConcurrentConsumers;
            return this;
        }

        public RequestManagerOptionsBuilder WithAsyncRequestAcknowledgementMode(int asyncRequestAcknowledgementMode)
        {
            _asyncRequestAcknowledgementMode = asyncRequestAcknowledgementMode;
            return this;
        }

        public RequestManagerOptionsBuilder WithAsyncRequestHttpRequestTimeout(int asyncRequestHttpRequestTimeout)
        {
            _asyncRequestHttpRequestTimeout = asyncRequestHttpRequestTimeout;
            return this;
        }

        public RequestManagerOptionsBuilder WithEsbSymmetricKey(string esbSymmetricKey)
        {
            _esbSymmetricKey = esbSymmetricKey;
            return this;
        }

        public RequestManagerOptionsBuilder WithAsyncRequestSenderIps(string asyncRequestSenderIps)
        {
            _asyncRequestSenderIps = asyncRequestSenderIps;
            return this;
        }

        public RequestManagerOptionsBuilder WithStaticTransformInputHeaders(string staticTransformInputHeaders)
        {
            _staticTransformInputHeaders = staticTransformInputHeaders;
            return this;
        }

        public RequestManagerOptionsBuilder WithAsyncRequestTrackerIdHeaderName(string asyncRequestTrackerIdHeaderName)
        {
            _asyncRequestTrackerIdHeaderName = asyncRequestTrackerIdHeaderName;
            return this;
        }

        public RequestManagerOptionsBuilder WithAsyncRequestCallBackUrlHeaderName(string asyncRequestCallBackUrlHeaderName)
        {
            _asyncRequestCallBackUrlHeaderName = asyncRequestCallBackUrlHeaderName;
            return this;
        }

        public RequestManagerOptionsBuilder WithCurrentEsbUrl(string currentEsbUrl)
        {
            _currentEsbUrl = currentEsbUrl;
            return this;
        }

        public RequestManagerOptionsBuilder WithActiveErrorList(bool activeErrorList)
        {
            _activeErrorList = activeErrorList;
            return this;
        }

        public RequestManagerOptionsBuilder WithCheckThrottleLimitations(bool checkThrottleLimitations)
        {
            _checkThrottleLimitations = checkThrottleLimitations;
            return this;
        }

        public RequestManagerOptionsBuilder WithNormalizeDatetimeOnJson(bool normalizeDatetimeOnJson)
        {
            _normalizeDatetimeOnJson = normalizeDatetimeOnJson;
            return this;
        }

        public RequestManagerOptionsBuilder WithDatetimeFormat(string datetimeFormat)
        {
            _datetimeFormat = datetimeFormat;
            return this;
        }
        public RequestManagerOptionsBuilder WithUseConfigSettings(bool useConfigSettings)
        {
            _useConfigSettings = useConfigSettings;
            return this;
        }

        public RequestManagerOptionsBuilder WithGroupServiceAccpetRsCode(string groupServiceAccpetRsCode)
        {
            _groupServiceAccpetRsCode = groupServiceAccpetRsCode;
            return this;
        }

        public RequestManagerOptionsBuilder WithUseFormUrlEncodedContent(bool useFormUrlEncodedContent)
        {
            _useFormUrlEncodedContent = useFormUrlEncodedContent;
            return this;
        }
        public RequestManagerOptionsBuilder WithEnableBatchRequestLogging(bool enableBatchRequestLogging)
        {
            _enableBatchRequestLogging = enableBatchRequestLogging;
            return this;
        }

        public RequestManagerOptionsBuilder WithRequestLoggingBatchCount(int requestLoggingBatchCount)
        {
            _requestLoggingBatchCount = requestLoggingBatchCount;
            return this;
        }

        public RequestManagerOptionsBuilder WithDbType(string dbType)
        {
            _dbType = dbType;
            return this;
        }
        public RequestManagerOptionsBuilder WithValidateTransactionIdDate(bool validateTransactionIdDate)
        {
            _validateTransactionIdDate = validateTransactionIdDate;
            return this;
        }

        public RequestManagerOptionsBuilder WithAcceptableAsyncRsCodes(string acceptableAsyncRsCodes)
        {
            _acceptableAsyncRsCodes = acceptableAsyncRsCodes;
            return this;
        }

        public RequestManagerOptionsBuilder WithBtsUrl(string btsUrl)
        {
            _btsUrl = btsUrl;
            return this;
        }

        public RequestManagerOptions Build()
        {
            return new RequestManagerOptions
            {
                AcceptableAsyncRsCodes = _acceptableAsyncRsCodes,
                AccountTypePattern = _accountTypePattern,
                ActiveErrorList = _activeErrorList,
                AsyncRequestAcknowledgementMode = _asyncRequestAcknowledgementMode,
                AsyncRequestCallBackUrlHeaderName = _asyncRequestCallBackUrlHeaderName,
                AsyncRequestConcurrentConsumers = _asyncRequestConcurrentConsumers,
                AsyncRequestHttpRequestTimeout = _asyncRequestHttpRequestTimeout,
                AsyncRequestListenQueueName = _asyncRequestListenQueueName,
                AsyncRequestSenderIps = _asyncRequestSenderIps,
                AsyncRequestTrackerIdHeaderName = _asyncRequestTrackerIdHeaderName,
                BtsAsyncRequestInsertUrl = _btsAsyncRequestInsertUrl,
                BtsCheckExistsByTrxIdUrl = _btsCheckExistsByTrxIdUrl,
                BtsTrxGetOrInsertVer01Url = _btsTrxGetOrInsertVer01Url,
                BtsTrxGetOrInsertVer02Url = _btsTrxGetOrInsertVer02Url,
                //BtmZone = _btmZone,
                BtsUrl = _btsUrl,
                CacheExpiryInSecond = _cacheExpiryInSecond,
                CheckThrottleLimitations = _checkThrottleLimitations,
                CompanyCode = _companyCode,
                CurrentEsbUrl = _currentEsbUrl,
                DatetimeFormat = _datetimeFormat,
                DepositTypePattern = _depositTypePattern,
                EnableBatchRequestLogging = _enableBatchRequestLogging,
                EnableSHA1OnPassword = _enableSHA1OnPassword,
                EncryptionPrivateKeyFileUriPrefix = _encryptionPrivateKeyFileUriPrefix,
                ForwardIpHeader = _forwardIpHeader,
                CompanyInitial = _companyInitial,
                AllApisCharacter = _allApisCharacter,
                CIFSessionCacheExpiryInMinutes = _cIFSessionCacheExpiryInMinutes,
                DbType = _dbType,
                EsbEnableCaching = _esbEnableCaching,
                EsbSecurityServiceTimeOut = _esbSecurityServiceTimeOut,
                LogInputBody = _logInputBody,
                LogRequestAsync = _logRequestAsync,
                MediatorFileDirectory = _mediatorFileDirectory,
                MediatorWatcherEnabled = _mediatorWatcherEnabled,
                MediatorOptions = _mediatorOptions,
                MediatorWatcherInterval = _mediatorWatcherInterval,
                GroupServiceAccpetRsCode = _groupServiceAccpetRsCode,
                EsbSymmetricKey = _esbSymmetricKey,
                MediatorWatcherStartTime = _mediatorWatcherStartTime,
                MaxAsyncTryTime = _maxAsyncTryTime,
                NoApiCharacter = _noApiCharacter,
                NormalizeDatetimeOnJson = _normalizeDatetimeOnJson,
                IBANTypePattern = _iBANTypePattern,
                PersistRequestCacheAsync = _persistRequestCacheAsync,
                RefNumberPrefix = _refNumberPrefix,
                RequestLoggingBatchCount = _requestLoggingBatchCount,
                RequestQueueName = _requestQueueName,
                EsbSecurityServiceAddress = _esbSecurityServiceAddress,
                ResultMessagesServiceUrl = _resultMessagesServiceUrl,
                StaticTransformInputHeaders = _staticTransformInputHeaders,
                SupportAsyncRequest = _supportAsyncRequest,
                SystemSettingsJobEnabled = _systemSettingsJobEnabled,
                SystemSettingsJobInterval = _systemSettingsJobInterval,
                SystemSettingsJobStartTime = _systemSettingsJobStartTime,
                TestModeEnable = _testModeEnable,
                TidExpiryInMinutes = _tidExpiryInMinutes,
                UseConfigSettings = _useConfigSettings,
                UseFormUrlEncodedContent = _useFormUrlEncodedContent,
                UseHttpRequestQueue = _useHttpRequestQueue,
                UseQueueForSyncRequest = _useQueueForSyncRequest,
                ValidateTransactionIdDate = _validateTransactionIdDate
            };
        }

        #endregion
    }
}
