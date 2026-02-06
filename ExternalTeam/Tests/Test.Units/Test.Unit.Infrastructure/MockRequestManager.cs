using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Cms;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Security.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Xml;
using Test.Unit.Shared.Resources;
using System.Collections;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using Test.Unit.Shared.Generators;
using System.Web;
using ServiceBus.ApiGateway.Core.Business.Interfaces.FtpRequest;

namespace Test.Unit.Infrastructure
{

    public class MockRequestManager : IRequestManager
    {
        public IMediatorHandler MediatorHandler { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        //public static RequestManager Initialize()
        //{

        //    var logRequestManager = new Mock<ILogger<RequestManager>>().Object;

        //    // Initialize Imapper  
        //    var mockMapper = new MapperConfiguration(cfg =>
        //    {

        //    });
        //    var mapper = mockMapper.CreateMapper();

        //    return new RequestManager(
        //        MockServiceContext.Initialize(),
        //        MockSubscriptionThrottleService.Initialize(),
        //        new MockBackendCacheService(),
        //        new FakeClientKeyStore(),
        //        logRequestManager,
        //        new LogOptions(),
        //        mapper,
        //        MockCryptographyService.Initialize(),
        //        new MockQueueConfiguration(),
        //       //MockActiveMQueueAddQueue.Initialize(),
        //       new MockHttpClientFactory(),
        //       new MockRequestCacheService(),
        //       null,
        //       MockActiveMqDynamicHandler.Initialize(),
        //       //null,
        //       MockEventBusHandler.Initialize(), null,null,null
        //       );
        //}


        public Task AddRequestLogSync(RequestLog requestLog)
        {
            throw new NotImplementedException();
        }

        public Task AddRequestLogAsync(RequestLog requestLog)
        {
            throw new NotImplementedException();
        }

        public Task<SubscriptionModel> GetClientServiceAccess(RequestResponseModel requestResponseModel)
        {
            throw new NotImplementedException();
        }

        public Task<SubscriptionModel> SetClientServiceAccessByOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes)
        {
            throw new NotImplementedException();
        }

        public Task<bool> CheckClientInfoServiceAccess(RequestResponseModel requestResponse, string gateType)
        {
            throw new NotImplementedException();
        }
        

        public Task<ClientModel> GetClientByApiKeyAsync(string apiKey)
        {
            throw new NotImplementedException();
        }

        public async Task<ClientModel> GetClientByIdAsync(int clientId)
        {
            var client = new ClientModel();
            client.Id = clientId;
            client.PublicKey = "Mock public key";
            client.CryptographyResponsePublicKey = @"<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
            return client;
        }

        public (string moduleSection, string pathAndQuery) GetPathAndQuery(Uri uri)
        {
            throw new NotImplementedException();
        }

        public async Task<Message> GetResultMessageByRsCode(int rsCode)
        {
            var name = GetResxNameByValue(rsCode.ToString());

            return new Message()
            {
                RsCode = rsCode,
                FaMessage = ReadResourceComment(name),
                EnMessage = name,
                Title = name
            };
        }

        public async Task<Message> GetMessageWithCmsResponse(string rsCode, string inputData)
        {
            System.Resources.ResourceManager rm = new System.Resources.ResourceManager($"Test.Unit.Shared.Resources.ThirdParty.Cms", System.Reflection.Assembly.GetAssembly(typeof(RsCodeResource)));

            var esbRsCode = rm.GetResourceSet(System.Threading.Thread.CurrentThread.CurrentCulture, true, true)
                  .OfType<DictionaryEntry>()
                  .FirstOrDefault(e => e.Key.ToString() == $"{rsCode}-{inputData}".Trim('-')).Value.ToSafeString();

            return await GetResultMessageByRsCode(esbRsCode.ToSafeInt());
        }

        public async Task<Message> GetResultMessageByTitle(string title)
        {
            try
            {
                var value = GetResxValueByName(title);

                return new Message()
                {
                    RsCode = value.ToSafeInt(),
                    FaMessage = ReadResourceComment(title),
                    EnMessage = title,
                    Title = title
                };
            }
            catch (Exception ex)
            {
                return new Message();
            }
        }

        public Task<ClientModel> GetCIFClientByNicknameAndPasswordAsync(string nickname, string password)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetBasicAuthClient(BasicAuthClientInfo clientInfo)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetBasicAuthClient(string username)
        {
            throw new NotImplementedException();
        }

        public Task AddCIFSessionId(string sessionId, ClientModel client)
        {
            throw new NotImplementedException();
        }

        public Task RemoveCIFSessionId(string sessionId)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetCIFSession(string sessionId)
        {
            throw new NotImplementedException();
        }

        public Task<(string billSerialNumber, string secondaryBillSerialNumber)> GetBillSerialNumber(string depositNumber, string transferMoneyBillNumber, long amount)
        {
            throw new NotImplementedException();
        }

        public async Task<Message> GetThirdPartyResultMessages(string sourceName, string sourceRsCode)
        {
            System.Resources.ResourceManager rm = new System.Resources.ResourceManager($"Test.Unit.Shared.Resources.ThirdParty.{sourceName}", System.Reflection.Assembly.GetAssembly(typeof(RsCodeResource)));
            string esbRsCode;
            try
            {
                esbRsCode = rm.GetResourceSet(System.Threading.Thread.CurrentThread.CurrentCulture, true, true)
                .OfType<DictionaryEntry>()
                .FirstOrDefault(e => e.Key.ToString() == sourceRsCode).Value.ToSafeString();
            }
            catch (Exception)
            {
                esbRsCode = "0";
            }

            return await GetResultMessageByRsCode(esbRsCode.ToSafeInt());
        }

        public async Task<Dictionary<string, string>> GetMediatorServiceOptions()
        {
            return await Task.FromResult(SystemSettings.RequestManagerOptions.MediatorOptions);
        }

        public async Task<(bool IsSuccess, int rsCode)> CheckTransactionIdFormat(string tid, ClientModel client)
        {
            if (client == null)
                return await Task.FromResult((false, 1644));

            var res = (true, 1635);
            try
            {
                var tidParts = tid.Split('-');

                if (tidParts.Any(string.IsNullOrWhiteSpace))
                    return await Task.FromResult((false, 1418));

                if (tidParts.Length != 3 && tidParts.Length != 4)
                    return await Task.FromResult((false, 1418));

                if (!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToSafeString() && tidParts[0] != client.Id.ToSafeString())
                    return await Task.FromResult((false, 1418));

                if (tidParts.Length == 3)
                {
                    if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
                        return await Task.FromResult((false, 1418));
                }

                if (tidParts.Length == 4)
                {
                    if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
                        return await Task.FromResult((false, 1418));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult((false, 0));
            }

            return await Task.FromResult(res);
        }

        public async Task<string> GetMediatorServiceOption(string key)
        {

            return await (!SystemSettings.RequestManagerOptions.MediatorOptions.ContainsKey(key) ?
                        Task.FromResult(string.Empty) :
                        Task.FromResult(SystemSettings.RequestManagerOptions.MediatorOptions[key]));

        }

        public Task GetRequestManagerOptions()
        {
            throw new NotImplementedException();
        }

        public async Task<int> MapRSCodeCoreToEdgham(string coreRsCode)
        {
            switch (coreRsCode)
            {
                case "LO_01":
                    return 1;
                default:
                    return 0;
            }

        }

        public Task<string> CoreStatementMappings(string code)
        {
            throw new NotImplementedException();
        }

        public Task<string> SepahAccountTypeMappings(string code)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<EncOtpRequestData> Encrypt(byte[] data, string publicKey)
        {
            return new EncOtpRequestData();
        }

        public virtual Task<byte[]> Decrypt(EncryptedMessage message, string rsaPrivateKey)
        {
            throw default;
        }

        public bool VerifyHarimSign(DispatcherMessage dispatcherMessage, string uri, string publicKey, string queryString = null)
        {
            throw new NotImplementedException();
        }

        public void SetHarimSignature(DispatcherMessage dispatcherMessage, string privateKeyXml, string queryString = null,
            string[] exceptionHeaders = null)
        {
            var requestParameters = !string.IsNullOrWhiteSpace(queryString) ?
                 queryString.Split('&')
                     .Select(a => new
                     {
                         Key = HttpUtility.UrlEncode(a.Split('=')[0]),
                         Value = HttpUtility.UrlEncode(a.Split('=').Length == 2 ? a.Split('=')[1] : "")
                     })
                     .OrderBy(a => a.Key)
                     .Select(a => a.Key + "=" + a.Value)
                     .Aggregate((a, b) => a + "&" + b) : "";

            var canonicalHeaders = "\n";

            IEnumerable<KeyValuePair<string, string[]>> filteredHeaders = dispatcherMessage.RequestHeaders;
            if (exceptionHeaders != null && exceptionHeaders.Any())
                filteredHeaders = dispatcherMessage.RequestHeaders
                    .Where(a => !exceptionHeaders.Contains(a.Key));

            if (filteredHeaders.Any())
                canonicalHeaders = filteredHeaders
                                        .Select(a => new { Key = a.Key.ToLower(), Value = a.Value.First().ToString().Trim().Replace(" ", "").Replace("  ", "").Replace("\t", "") })
                                        .OrderBy(a => a.Key)
                                        .Select(a => a.Key + ":" + a.Value)
                                        .Aggregate((a, b) => a + "\n" + b) + "\n";

            var signedHeaders = filteredHeaders.Select(a => a.Key.ToLower())
                .OrderBy(a => a)
                .Aggregate((a, b) => a + ";" + b);

            var canonicalRequestParams = new[] {
                dispatcherMessage.HttpMethod.ToString().ToUpper(),
                dispatcherMessage.EndPointModel.MethodName,
                requestParameters,
                canonicalHeaders,
                signedHeaders,
                dispatcherMessage.SecondaryBodyBytes.ConvertToString().ToSha256()
            };
            var canonicalRequestString = canonicalRequestParams.Aggregate((a, b) => a + "\n" + b);
            var canonicalRequestHash = canonicalRequestString.ToSha256();
            var signedCanonicalReq = canonicalRequestHash.SignWithRsa(privateKeyXml);
            dispatcherMessage.RequestHeaders.Add("Signature", new[] { signedCanonicalReq });
            dispatcherMessage.RequestHeaders.Add("SignedHeaders", new[] { signedHeaders });
        }

        public Task<int> MapRSCodeCMSToEdgham(ICmsBaseResponseObject item)
        {
            throw new NotImplementedException();
        }

        public IMapper GetMapper()
        {
            throw new NotImplementedException();
        }

        public Task<string> GenerateNewTid(ClientModel client, bool isGenerateFourPartTrxId = false)
        {
            string trxId;
            var code = 'C' + client.Id.ToString();
            var guid = Guid.NewGuid().ToString().Replace("-", "");
            if (isGenerateFourPartTrxId)
            {
                var date = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                trxId = $"{code}-E{guid}-{date}-{("E" + code + guid + date).GetStringCheckSum()}";
            }
            else
                trxId = $"{code}-E{guid}-{("E" + code + guid).GetStringCheckSum()}";

            return Task.FromResult(trxId);
        }

        public Task<string> GenerateTransactionIdBySpecialNumber(ClientModel client, string randNumber)
        {
            var code = 'C' + client?.Id.ToString();
            var randomPart = randNumber.Replace("-", "").Replace("_", "").Replace(".", "").Replace(":", "");
            var id = $"{code}-E{randomPart}-{("E" + code + randomPart).Sum(x => x)}";

            return Task.FromResult(id);
        }

        public string GetSpecialNumberByTransactionId(ClientModel client, string transactionId)
        {
            throw new NotImplementedException();
        }

        public async Task<GetTranasctionModel> InsertTransactionId(ClientModel client, string requestId, bool isGenerateFourPartTrxId, int moduleApiId, string tid = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string reqUrl = "")
        {
            var result = new GetTranasctionModel();

            if (client == null)
                result.RsCode = 1644;
            else
            {
                if (string.IsNullOrWhiteSpace(tid))
                    tid = await GenerateNewTid(client, isGenerateFourPartTrxId);
                else
                {
                    var tidParts = tid.Split('-');

                    if (tidParts.Any(string.IsNullOrWhiteSpace))
                        result.RsCode = 1644;

                    else if (tidParts.Length != 3 && tidParts.Length != 4)
                        result.RsCode = 1644;

                    else if (!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToSafeString() && tidParts[0] != client.Id.ToSafeString())
                        result.RsCode = 1644;

                    if (tidParts.Length == 3)
                    {
                        if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
                            result.RsCode = 1644;
                    }

                    if (tidParts.Length == 4)
                    {
                        if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
                            result.RsCode = 1644;
                    }
                }

                if (result.RsCode == 0)
                {
                    result.TransactionId = tid;
                    result.RsCode = 1;
                    result.IsSuccess = result.RsCode == 1;
                    result.Response = new TransactionSmallViewModel();
                }

            }

            return result;

        }

        public virtual async Task<GetExistsTranasctionModel> CheckTransactionIdExistanse(string tid, ClientModel client, string requestId)
        {

            var result = new GetExistsTranasctionModel { TransactionId = tid };

            if (client == null)
                result.RsCode = 1644;

            if (string.IsNullOrWhiteSpace(tid))
                result.RsCode = 1635;

            var tidParts = tid.Split('-');

            if (tidParts.Any(string.IsNullOrWhiteSpace))
                result.RsCode = 1644;

            if (tidParts.Length != 3 && tidParts.Length != 4)
                result.RsCode = 1644;

            if (!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToSafeString() && tidParts[0] != client.Id.ToSafeString())
                result.RsCode = 1644;

            if (tidParts.Length == 3)
            {
                if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
                    result.RsCode = 1644;
            }

            if (tidParts.Length == 4)
            {
                if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
                    result.RsCode = 1644;
            }

            if (result.RsCode == 0)
            {
                result.RsCode = 1;
                result.IsSuccess = result.RsCode == 1;
                result.IsExists = result.RsCode != 1055;
                result.Response = new TransactionSmallViewModel();
            }

            return await Task.FromResult<GetExistsTranasctionModel>(result);

        }

        public Task<(bool IsSuccess, int rsCode)> InsertNonEsbTransactionId(string tid)
        {
            throw new NotImplementedException();
        }

        public Task<(bool IsSuccess, int rsCode)> UpdateClientPassword(int clientId, string sessionId, string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }

        public string FillSoapActionHeaderIfEmpty(HttpContext context, byte[] requestBodyBytes)
        {
            throw new NotImplementedException();
        }

        public Task<bool> InsertTransactionMapping(string transactionId, string sequenceNumber, int clientId, string transactionDate,
            long internalRefnum = 0, long internalSeqCounter = 0)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetTransactionBySequenceDate(string sequenceNumber, string transactionDate)
        {
            throw new NotImplementedException();
        }

        public async Task<long> GetRefNumber()
        {
            var randomNumber = new Random().Next(100, 2147483647);
            var refNumber = (SystemSettings.RequestManagerOptions.RefNumberPrefix + randomNumber.ToString()).ToSafeLong();
            return refNumber;
        }

        public Task<ResponseMessage> SendRequestAsync(HttpRequestMessage httpRequest, TimeSpan timeout, List<TransformHeaderModel> outputTransformHeaders = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendingRangeTrxToQueue(IQueueSendRangeTrxMessage model)
        {
            throw new NotImplementedException();
        }


        public Task<ClientModel> GetClientBySsoIdAsync(string SsoClientId)
        {
            throw new NotImplementedException();
        }

        public Task<string> GenerateJwt(string certificateFingerPrint, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            return Task.FromResult(payload);
        }

        public Task<string> SignRsa(string key, byte[] dataToSign, string algorithm, string padding)
        {
            throw new NotImplementedException();
        }

        public Task<string> SignRsa(CspParameters key, byte[] dataToSign, string algorithm, string padding = null)
        {
            throw new NotImplementedException();
        }

        public Task<Dictionary<string, string[]>> EsbSignRequest(Uri uri, byte[] requestBody, string apiKey)
        {
            var header = new Dictionary<string, string[]>
            {
                { "Signature", new[] { "wQrOTDJCiH1dnURPxy9tPIzuu8w5B06Lu9sxuccsAIXAu6nwvxFpE88rewDAXNka28LDaa4g6i7KRdUfStZkOQ1i1VyxKBt9j5xwdgONpb5EW3nY3uCNQDePQWnVErIi5qNfig3f7/1umBapllcMwG16MfYFEcUNW424r57vYI0=" } },
                { "ApiKey",new[]{ "11111111-1111-1111-1111-111111111111" } },
                { "Accept-version",new[]{"2"} }
            };
            return Task.FromResult(header);
        }

        public Task<GetTranasctionModel> InsertTransactionId(ClientModel client, string requestId, string tid = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string reqUrl = "")
        {

            var result = new GetTranasctionModel();
            result.IsSuccess = true;

            return Task.FromResult<GetTranasctionModel>(result);

        }

        public virtual Task<(bool IsSuccess, string TrxId)> GenerateTransactionIdBySpecialNumber(ClientModel client, string randNumber, DateTime? dateTime = null)
        {
            var result = (true, "");

            return Task.FromResult<(bool, string)>(result);

        }

        public Task<ClientModel> GetClientByIpAsync(string ipAddress)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseMessage> SendingHttpRequestToProxySync(IQueueSendProxyMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseMessage> SendingHttpRequestToProxyAsync(IQueueSendProxyMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<IQueueResponseModel> SendingRequestToProxySync(IQueueSendProxyMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<IQueueResponseModel> SendingRequestToProxyAsync(IQueueSendProxyMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<ModuleModel> CheckRouting(RequestResponseModel requestResponse, HttpContext context = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendingTrxToQueue(IQueueSendTrxMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<BtmResponseIncludeHttpResponseModel<T>> DirectBtmServiceCallSync<T>(IBtmRequest model) where T : new()
        {
            throw new NotImplementedException();
        }

        public Task<List<ThirdPartyMsgMappingModel>> GetThirdPartyMsgByEsbRsCode(string sourceName, int esbRsCode)
        {
            throw new NotImplementedException();
        }

        public Task<SubscriptionModel> GetClientServiceAccessOauth(RequestResponseModel requestResponseModel, List<string> tokenScopes)
        {
            throw new NotImplementedException();
        }

        public Task<BtmResponseIncludeHttpResponseModel<T>> DirectBtmServiceCallAsync<T>(IBtmRequest model) where T : new()
        {
            throw new NotImplementedException();
        }


        public Task SetRequestCache(EsbCacheItemModel model, DispatcherMessage dispatcherMessage = null, bool disableDb = false)
        {
            return Task.FromResult(true);
        }

        public virtual Task<EsbCacheItem> GetCachedRequest(string cacheKey, bool disableDb = false)
        {
            var result = new EsbCacheItem();
            result.Response = null;

            return Task.FromResult<EsbCacheItem>(result);
        }

        public Task AddRequestCacheSync(List<RequestCache> model)
        {
            throw new NotImplementedException();
        }

        public Task AddRequestCacheAsync(List<RequestCache> model)
        {
            throw new NotImplementedException();
        }

        public Task AddRequestCache(List<RequestCache> model)
        {
            throw new NotImplementedException();
        }

        public Task SetRequestCache(EsbCacheItemModel model, DispatcherMessage dispatcherMessage = null)
        {
            return Task.FromResult(true);
        }

        public async Task<string> GetEncryptionKey()
        {
            var guid = Guid.NewGuid().ToString();
            return guid;
        }

        public static string ReadResourceComment(string FieldName)
        {
            string appDir = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string sResxPath = System.IO.Path.Combine(appDir, @"..\..\..\..\..\Test.Unit.Shared\Resources\RsCodeResource.resx");

            XmlDocument doc = new XmlDocument();
            doc.Load(sResxPath);

            if (doc != null && !string.IsNullOrEmpty(doc.InnerXml))
            {
                return doc.SelectSingleNode("root/data[@name='" + FieldName + "']")["comment"].InnerText;
            }

            return string.Empty;
        }

        public static string ReadResourceCommentByValue(string FieldName)
        {
            string appDir = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string sResxPath = System.IO.Path.Combine(appDir, @"..\..\..\..\..\Test.Unit.Shared\Resources\RsCodeResource.resx");

            XmlDocument doc = new XmlDocument();
            doc.Load(sResxPath);

            if (doc != null && !string.IsNullOrEmpty(doc.InnerXml))
            {
                var root = doc.SelectNodes("root/data");
                foreach (XmlNode item in root)
                {
                    if (item["value"].InnerText == FieldName)
                        return item["comment"].InnerText;
                    else
                        continue;
                }
            }

            return string.Empty;
        }

        private static string GetResxNameByValue(string value)
        {
            System.Resources.ResourceManager rm = new System.Resources.ResourceManager(typeof(RsCodeResource));

            var entry = rm.GetResourceSet(System.Threading.Thread.CurrentThread.CurrentCulture, true, true)
                  .OfType<DictionaryEntry>()
                  .FirstOrDefault(e => e.Value.ToString() == value);

            var key = entry.Key.ToString();
            return key;
        }

        private static string GetResxValueByName(string name)
        {
            string value;
            try
            {
                System.Resources.ResourceManager rm = new System.Resources.ResourceManager(typeof(RsCodeResource));

                var entry = rm.GetResourceSet(System.Threading.Thread.CurrentThread.CurrentCulture, true, true)
                      .OfType<DictionaryEntry>()
                      .FirstOrDefault(e => e.Key.ToString() == name);

                value = entry.Value.ToString();
                return value;
            }
            catch (Exception ex)
            {
                value = "0";
            }
            return value;
        }

        public Task<ModuleModel> CheckRouting(RequestResponseModel requestResponse, RequestContext context = null)
        {
            throw new NotImplementedException();
        }

        public string FillSoapActionHeaderIfEmpty(RequestContext context, byte[] requestBodyBytes)
        {
            throw new NotImplementedException();
        }

        public async Task SendingEndpointLogToQueue(DispatcherMessage dispatcherMessage)
        {

        }

        public Task<bool> IsPod(Dictionary<string, string> options, string iban = null, string accountNumber = null, string cardNumber = null)
        {
            throw new NotImplementedException();
        }

        bool IRequestManager.IsPod(Dictionary<string, string> options, string iban, string accountNumber, string cardNumber)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string requestUrl = "", string requestBody = "", int? moduleId = null, string reqUrl = "")
        {
            throw new NotImplementedException();
        }

        public Task<GetTranasctionModel> GetRequestTransactionId(DispatcherMessage dispatcherMessage, string transactionId, TransactionKind transactionKind, string requestUrl = "")
        {
            throw new NotImplementedException();
        }

        public Task<bool> PublishEventMessage(string serverAddress, string TopicName, string message)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendingRangeTrxToQueueAsync(IQueueSendRangeTrxMessage model)
        {
            return Task.FromResult(true);
        }

        public Task<bool> SendingRangeTrxToQueueSync(IQueueSendRangeTrxMessage model)
        {
            return Task.FromResult(true);
        }

        public Task<bool> PublishEventMessage(string serverAddress, string TopicName, string message, string TopicUserName, string TopicPassword)
        {
            return Task.FromResult(true);
        }

        public Task<bool> IsMatchClientAccountAndCifPasswordAsync(string accountNo, string password)
        {
            return Task.FromResult(true);
        }

        public Task<bool> ChangeClientCifPassword(ClientModel client, string cifNicknamee, string oldPassword, string newPassword)
        {
            return Task.FromResult(true);
        }

        public async Task<Message> GetThirdPartyResultMessagesOrSelectRsCode(string sourceName, string sourceRsCode, int selectRsCode = 4129, int rsCodeDef = 0)
        {
            var result = await GetThirdPartyResultMessages(sourceName, sourceRsCode);
            if (result.RsCode == rsCodeDef)
                result = await GetResultMessageByRsCode(selectRsCode);
            return result;
        }

        public Task<GetTranasctionModel> InsertTransactionId(ClientModel client, string requestId, bool isGenerateFourPartTrxId, int moduleApiId, string tid = "", TransactionState state = TransactionState.InProgress, DateTime? insertDateTime = null, string reqUrl = "", string TransactionKindStep = "", string requestBody = "", int? moduleId = null, string requestUrl = "")
        {
            var tranasctionModel = new GetTranasctionModel() { IsSuccess = true };
            return Task.FromResult(tranasctionModel);
        }

        public Task RemoveRequestCached(string cacheKey)
        {
            return Task.FromResult(cacheKey);
        }

        public Task UpdateAsyncRequest(RequestResponseModel requestResponse, string responseBody, int? forcedToState = null)
        {
            throw new NotImplementedException();
        }

        public Task<(bool IsSuccess, string Message, object response)> CallGlobalFunction(string FuncName, params object[] inputs)
        {
            throw new NotImplementedException();
        }

        public Task<(bool IsSuccess, string Message, object response)> CallGlobalFunction(string FuncName, DispatcherMessage dispatcherMessage, params object[] inputs)
        {
            throw new NotImplementedException();
        }

        public Task<FtpResponseModel> ReadFileFromFtp(IFtpRequestModel ftpRequestModel)
        {
            throw new NotImplementedException();
        }

        public Task<long> GetFileSizeFromFtp(FtpRequestModel request)
        {
            throw new NotImplementedException();
        }

        public Task<(bool, BatchTransaction)> SendingRangeTrxToQueueWithBatchTransactionReturnModelAsync(IQueueSendRangeTrxMessage model)
        {
            throw new NotImplementedException();
        }

        public Task<(bool, BatchTransaction)> SendingRangeTrxToQueueWithBatchTransactionReturnModelSync(IQueueSendRangeTrxMessage model)
        {
            throw new NotImplementedException();
        }

        public Task SaveTransactionsToDataBase(string transactions, string transactionId, string requestId, string kinds, string executerZone, string correlationId)
        {
            throw new NotImplementedException();
        }

        public Task GrantIpAccessAutomatically(int clientId, string ip)
        {
            throw new NotImplementedException();
        }

        public Task GrantAccessAutomatically(ClientModel client, ModuleModel module, string ip)
        {
            throw new NotImplementedException();
        }

        public Task AddIpAddressForClient(ClientModel client, ModuleModel module, string ip)
        {
            throw new NotImplementedException();
        }
    }
}