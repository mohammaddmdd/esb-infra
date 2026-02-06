using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Cms;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Digital.Test.Unit.Infrastructure;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;


using System;

using System.Threading.Tasks;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Mocks
{
    public class MockRequestManagerShareKeyId : MockRequestManager
    {
        public override async Task<EsbCacheItem> GetCachedRequest(string cacheKey)
        {
            return new EsbCacheItem();
        }

        public Task<string> GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string requestUrl = "")
        {
            throw new NotImplementedException();
        }

        public Task<bool> PublishEventMessage(string serverAddress, string TopicName, string message)
        {
            throw new NotImplementedException();
        }

        public Task<bool> PublishEventMessage(string serverAddress, string TopicName, string message, string TopicUserName, string TopicPassword)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendingRangeTrxToQueueAsync(IQueueSendRangeTrxMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendingRangeTrxToQueueSync(IQueueSendRangeTrxMessage model)
        {
            throw new NotImplementedException();
        }

        public async Task SetRequestCache(EsbCacheItemModel model)
        {
            var mocked = true;
        }
        public async Task SetRequestCache(EsbCacheItemModel model, DispatcherMessage dispatcherMessage = null)
        {
            var mocked = true;
        }


        //#region NotImplemented
        //Task<bool> IRequestManager.IsMatchClientAccountAndCifPasswordAsync(string accountNo, string password)
        //{
        //    throw new NotImplementedException();
        //}
        //Task<bool> IRequestManager.ChangeClientCifPassword(ClientModel client, string cifNicknamee, string oldPassword, string newPassword)
        //{
        //    throw new NotImplementedException();
        //}
        ////Task<bool> ChangeClientCifPassword(ClientModel client, string cifNicknamee, string oldPassword, string newPassword) 
        ////{
        ////    throw new NotImplementedException();
        ////}
        ////Task<bool> IsMatchClientAccountAndCifPasswordAsync(string accountNo, string password) 
        ////{
        ////    throw new NotImplementedException();
        ////}
        //Task IRequestManager.AddCIFSessionId(string sessionId, ClientModel client)
        //{
        //    throw new NotImplementedException();
        //}

        //Task IRequestManager.AddRequestCacheAsync(List<RequestCache> model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task IRequestManager.AddRequestCacheSync(List<RequestCache> model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task IRequestManager.AddRequestLogAsync(RequestLog requestLog)
        //{
        //    throw new NotImplementedException();
        //}

        //Task IRequestManager.AddRequestLogSync(RequestLog requestLog)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<bool> IRequestManager.CheckClientInfoServiceAccess(RequestResponseModel requestResponse, string gateType)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ModuleModel> IRequestManager.CheckRouting(RequestResponseModel requestResponse, RequestContext context)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<GetExistsTranasctionModel> IRequestManager.CheckTransactionIdExistanse(string tid, ClientModel client, string requestId)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<(bool IsSuccess, int rsCode)> IRequestManager.CheckTransactionIdFormat(string tid, ClientModel client)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<string> IRequestManager.CoreStatementMappings(string code)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<byte[]> IRequestManager.Decrypt(EncryptedMessage message, string rsaPrivateKey)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<BtmResponseIncludeHttpResponseModel<T>> IRequestManager.DirectBtmServiceCallAsync<T>(IBtmRequest model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<BtmResponseIncludeHttpResponseModel<T>> IRequestManager.DirectBtmServiceCallSync<T>(IBtmRequest model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<UtilityManagerResponseIncludeHttpResponseModel<T>> IRequestManager.DirectUtilityManagerServiceCallAsync<T>(IUtilityManagerRequest model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<UtilityManagerResponseIncludeHttpResponseModel<T>> IRequestManager.DirectUtilityManagerServiceCallSync<T>(IUtilityManagerRequest model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<EncOtpRequestData> IRequestManager.Encrypt(byte[] data, string publicKey)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<Dictionary<string, string[]>> IRequestManager.EsbSignRequest(Uri uri, byte[] requestBody, string apiKey)
        //{
        //    throw new NotImplementedException();
        //}

        //string IRequestManager.FillSoapActionHeaderIfEmpty(RequestContext context, byte[] requestBodyBytes)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<string> IRequestManager.GenerateJwt(string certificateFingerPrint, string payload, bool addCertificateHeader, Dictionary<string, object> extraHeaders, bool detachPayload)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<string> IRequestManager.GenerateNewTid(ClientModel client, bool isGenerateFourPartTrxId)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<(bool IsSuccess, string TrxId)> IRequestManager.GenerateTransactionIdBySpecialNumber(ClientModel client, string randNumber, DateTime? dateTime)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ClientModel> IRequestManager.GetBasicAuthClient(BasicAuthClientInfo clientInfo)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ClientModel> IRequestManager.GetBasicAuthClient(string username)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<(string billSerialNumber, string secondaryBillSerialNumber)> IRequestManager.GetBillSerialNumber(string depositNumber, string transferMoneyBillNumber, long amount)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ClientModel> IRequestManager.GetCIFClientByNicknameAndPasswordAsync(string nickname, string password)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ClientModel> IRequestManager.GetCIFSession(string sessionId)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ClientModel> IRequestManager.GetClientByApiKeyAsync(string apiKey)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ClientModel> IRequestManager.GetClientByIdAsync(int clientId)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ClientModel> IRequestManager.GetClientByIpAsync(string ipAddress)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ClientModel> IRequestManager.GetClientBySsoIdAsync(string SsoClientId)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<SubscriptionModel> IRequestManager.GetClientServiceAccess(RequestResponseModel requestResponseModel)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<SubscriptionModel> IRequestManager.GetClientServiceAccessOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes)
        //{
        //    throw new NotImplementedException();
        //}

        //IMapper IRequestManager.GetMapper()
        //{
        //    throw new NotImplementedException();
        //}

        //Task<string> IRequestManager.GetMediatorServiceOption(string key)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<Dictionary<string, string>> IRequestManager.GetMediatorServiceOptions()
        //{
        //    throw new NotImplementedException();
        //}

        //Task<Message> IRequestManager.GetMessageWithCmsResponse(string rsCode, string inputData)
        //{
        //    throw new NotImplementedException();
        //}

        //(string moduleSection, string pathAndQuery) IRequestManager.GetPathAndQuery(Uri uri)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<long> IRequestManager.GetRefNumber()
        //{
        //    throw new NotImplementedException();
        //}

        //Task IRequestManager.GetRequestManagerOptions()
        //{
        //    throw new NotImplementedException();
        //}

        //Task<GetTranasctionModel> IRequestManager.GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId, TransactionKind transactionKind, string requestUrl)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<Message> IRequestManager.GetResultMessageByRsCode(int rsCode)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<Message> IRequestManager.GetResultMessageByTitle(string title)
        //{
        //    throw new NotImplementedException();
        //}

        //string IRequestManager.GetSpecialNumberByTransactionId(ClientModel client, string transactionId)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<List<ThirdPartyMsgMappingModel>> IRequestManager.GetThirdPartyMsgByEsbRsCode(string sourceName, int esbRsCode)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<Message> IRequestManager.GetThirdPartyResultMessages(string sourceName, string sourceRsCode)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<string> IRequestManager.GetTransactionBySequenceDate(string sequenceNumber, string transactionDate)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<(bool IsSuccess, int rsCode)> IRequestManager.InsertNonEsbTransactionId(string tid)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<GetTranasctionModel> IRequestManager.InsertTransactionId(ClientModel client, string requestId, bool isGenerateFourPartTrxId, int moduleApiId, string tid, TransactionState state, DateTime? insertDateTime, string reqUrl)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<bool> IRequestManager.InsertTransactionMapping(string transactionId, string sequenceNumber, int clientId, string transactionDate, long internalRefnum, long internalSeqCounter)
        //{
        //    throw new NotImplementedException();
        //}

        //bool IRequestManager.IsPod(Dictionary<string, string> options, string iban, string accountNumber, string cardNumber)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<int> IRequestManager.MapRSCodeCMSToEdgham(ICmsBaseResponseObject item)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<int> IRequestManager.MapRSCodeCoreToEdgham(string coreRsCode)
        //{
        //    throw new NotImplementedException();
        //}

        //Task IRequestManager.RemoveCIFSessionId(string sessionId)
        //{
        //    throw new NotImplementedException();
        //}

        //Task IRequestManager.SendingEndpointLogToQueue(DispatcherMessage dispatcherMessage)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ResponseMessage> IRequestManager.SendingHttpRequestToProxyAsync(IQueueSendProxyMessage model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ResponseMessage> IRequestManager.SendingHttpRequestToProxySync(IQueueSendProxyMessage model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<bool> IRequestManager.SendingRangeTrxToQueueAsync(IQueueSendRangeTrxMessage model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<IQueueResponseModel> IRequestManager.SendingRequestToProxyAsync(IQueueSendProxyMessage model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<IQueueResponseModel> IRequestManager.SendingRequestToProxySync(IQueueSendProxyMessage model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<bool> IRequestManager.SendingTrxToQueue(IQueueSendTrxMessage model)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<ResponseMessage> IRequestManager.SendRequestAsync(HttpRequestMessage httpRequest, TimeSpan timeout, List<TransformHeaderModel> outputTransformHeaders)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<string> IRequestManager.SepahAccountTypeMappings(string code)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<SubscriptionModel> IRequestManager.SetClientServiceAccessByOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes)
        //{
        //    throw new NotImplementedException();
        //}

        //void IRequestManager.SetHarimSignature(DispatcherMessage dispatcherMessage, string privateKeyXml, string queryString, string[] exceptionHeaders)
        //{
        //    throw new NotImplementedException();
        //}



        //Task<string> IRequestManager.SignRsa(string key, byte[] dataToSign, string algorithm, string padding)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<string> IRequestManager.SignRsa(CspParameters key, byte[] dataToSign, string algorithm, string padding)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<(bool IsSuccess, int rsCode)> IRequestManager.UpdateClientPassword(int clientId, string sessionId, string oldPassword, string newPassword)
        //{
        //    throw new NotImplementedException();
        //}

        //bool IRequestManager.VerifyHarimSign(DispatcherMessage dispatcherMessage, string uri, string publicKey, string queryString)
        //{
        //    throw new NotImplementedException();
        //}

        //#endregion
    }
}
