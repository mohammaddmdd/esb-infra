using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.MessageQueue
{
    public interface IDispatcherMessage
    {
        TimeSpan? TotalApiProgressTimeOut
        {
            get;
            set;
        }
        List<KeyValuePair<string, string>> UrlEncodeParams { get; set; }
        DateTime StartTime { get; set; }
        string RequestId { get; set; }
        string Id { get; set; }
        HttpMethodType HttpMethod { get; set; }
        string InputContentType { get; set; }
        string ContentType { get; set; }
        HttpStatusCode StatusCode { get; set; }
        bool IsSuccessStatusCode { get; set; }
        string AcceptEncoding { get; set; }
        string ContentEncoding { get; set; }
        byte[] BodyBytes { get; set; }
        byte[] SecondaryBodyBytes { get; set; }
        string EndPointResponse { get; set; }
        Dictionary<string, string[]> RequestHeaders { get; set; }
        Dictionary<string, string[]> ResponseHeaders { get; set; }
        List<Cookie> ResponseCookies { get; set; }
        EndPointModel EndPointModel { get; set; }
        ModuleType ModuleType { get; set; }
        string SoapTargetNamespace { get; set; }
        string SoapOutputTag { get; set; }
        List<SoapModuleApiReplaceItemModel> SoapModuleApiReplaceItems { get; set; }
        string ModuleSection { get; set; }
        ESBConnectionType ESBConnectionType { get; set; }
        List<TransformHeaderModel> OutPutTransformHeaders { get; set; }
        string ApiKey { get; set; }
        int ClientId { get; set; }
        string MediatorNamespace { get; set; }
        string X_Www_Form_Urlencoded_Content { get; set; }
        LogOptions LogOptions { get; set; }
        //private Dictionary<string, object> ExtraValues { get; set; }
        Transaction Transaction { get; set; }
        string ValidAccounts { get; set; }
        bool FlowState { get; set; }   //For Continue Mediators Loop
        CustomList<Transaction> Transactions { get; set; }
        List<string> MediatorNamespaces { get; set; }
        List<QueueExecutorZone> RequestZones { get; set; }
        List<string> MediadtorEndPoints { get; set; }
        List<ResponseMessage> ResponseMessages { get; set; }
        List<int> SkipProviderErrors { get; set; }
        List<TimeSpan> RequestTimeouts { get; set; }
        List<int> Irreversibles { get; set; }
        List<List<MediatorRegexSmallModel>> MediatorRegexs { get; set; }
        List<ModuleApiRegexSmallModel> ModuleApiRegexs { get; set; }
        bool IsPreMediationStep { get; set; }
        int MediatorIndex { get; set; }
        bool RepeatMediatorStep { get; set; }
        string IrreversibleMediator { get; set; }
        bool Irreversible { get; set; }
        QueueExecutorZone RequestZone { get; set; }
        string AuthSchema { get; set; }
        string TransactionId { get; set; }
        TimeSpan RequestTimeout { get; set; }
        bool SkipFailedReverse { get; set; }
        int PaymentTimeout { get; set; }
        string CallBackMediator { get; set; }
        string GetMediatorName();
        string GetMediatorUsingVersion();
        QueueExecutorZone GetMediatorZone();
        void SetEndPoint();
        int GetSkipProviderErrors();
        List<MediatorRegexSmallModel> GetMediatorRegexs();
        TimeSpan GetRequestTimeout();
        bool GetIrreversible();
        //Type GetMediator(IMemoryCache _memoryCache);
        T GetExtraValue<T>(string key);
        Dictionary<string, object> GetExtraValues();
        void SetExtraValue(string key, object value);
        Task<T> GetTransactionObject<T>(IBackendCacheService cacheService) where T : ITransactionObject;
        Task<GetTranasctionModel> GetTransactionId(string transactionId = null, TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null);
        Task<GetTranasctionModel> GetTransactionIdVer02(string transactionId = null, TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string reqUrl = "");
        Task<HttpContent> GetHttpContent();
        Task<T> DeserializeBody<T>();
        //Task GetExceptionFromAuth(string message, int rscode, string data);
        T TransactionObject<T>() where T : ITransactionObject;
        public bool AllowUpdateTranactionState { get; set; } 

    }
}
