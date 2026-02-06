using Polly;
using System.Web;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Macna.PersonCreditInfo.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Macna.PersonCreditInfo.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2305, ESBEX-3361, ESBEX-3513
namespace Mediator.Ex.Macna.PersonCreditInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var traceId = (await cacheService.QueuePopAsync<long>("MacnaPersonCreditInfo"));
                dispatcherMessage.SetExtraValue("TraceIdKey", traceId);

                var outputRequest = OutputRequest.Create(inputRequest, traceId);

                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
                CalculateHeader(dispatcherMessage, logger, outputRequest);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", 4129);

                var traceId = dispatcherMessage.GetExtraValue<long>("TraceIdKey");

                BaseResponse response = null;
                //Policy<BaseResponse>
                //    .Handle<Exception>()
                //    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnSuccessResponse>())
                //    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>());

                Policy<BaseResponse>
                   .Handle<Exception>()
                   .Fallback((cancellationToken) => response = JsonConvert.DeserializeObject<UnSuccessResponse>(dispatcherMessage.EndPointResponse))
                   .Execute(() => response = JsonConvert.DeserializeObject<SuccessResponse>(dispatcherMessage.EndPointResponse));

                if (response?.Status is null)
                    throw new MediatorException("ResponseIsNull", 4129);

                Result result;
                Message message;

                switch (response)
                {
                    case SuccessResponse successResponse:
                        {
                            if (dispatcherMessage.IsSuccessStatusCode)
                            {
                                var rscode = successResponse.Status == 0
                                    ? successResponse.Result != null ? 1 : 1122
                                    : 4129;
                                message = await requestManager.GetResultMessageByRsCode(rscode);
                                if (rscode == 1 || rscode == 1122)
                                    result = Result.CreateSuccess(message, successResponse.Result, traceId);
                                else
                                    result = Result.CreateUnsuccess(message, traceId);

                            }
                            else
                            {
                                var rscode = dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized ? 1115 : 4129;
                                message = await requestManager.GetResultMessageByRsCode(rscode);
                                result = Result.CreateUnsuccess(message, traceId);
                            }
                            break;
                        }
                    case UnSuccessResponse unsuccessResponse:
                        {
                            var errors = new List<ErrorItemWithValue>();
                            if (unsuccessResponse.Status == 1)
                            {
                                message = await requestManager.GetResultMessageByRsCode(4129);
                                errors = await GenerateErrorList(requestManager, unsuccessResponse);
                            }
                            else if (unsuccessResponse.Status == 401)
                                message = await requestManager.GetResultMessageByRsCode(1115);
                            else
                                message = await requestManager.GetResultMessageByRsCode(4129);

                            result = Result.CreateUnsuccess(message, traceId, errors);
                            break;
                        }
                    default:
                        {
                            message = await requestManager.GetResultMessageByRsCode(4129);
                            result = Result.CreateUnsuccess(message, traceId);
                            break;
                        }
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void CalculateHeader(DispatcherMessage dispatcherMessage, ILogger logger, Dictionary<string, string> outputs)
        {
            var auth = $"{dispatcherMessage.ApiOptions["Ex-Macna-UserName"]}:{dispatcherMessage.ApiOptions["Ex-Macna-Password"]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headerKeyValues = new Dictionary<string, string>
            {
                {"Authorization", authBasic},
                {"Content-Type", "text/plain" },
                {"host", dispatcherMessage.ApiOptions["Ex-Macna-HostName"]},
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValues);

            var queryString = GetQueryString(outputs);
            var privateKey = dispatcherMessage.ApiOptions["Ex-Macna-AcquirerPrivateKey"];
            var methodName = dispatcherMessage.ApiOptions["Ex-Macna-PersonCreditInfo-MethodName"];

            GenerateSignature(dispatcherMessage, logger, privateKey, methodName, queryString, new[] { "ClientIP", "Accept-Version", "Authorization", "Content-Type" });
        }

        private string GetQueryString(Dictionary<string, string> outputs)
        {
            var outputStringBuilder = new StringBuilder();
            foreach (var output in outputs)
            {
                outputStringBuilder.Append($"{output.Key}={output.Value}&");
            }
            var queryString = outputStringBuilder.Remove(outputStringBuilder.Length - 1, 1).ToSafeString();
            return queryString;
        }

        private void GenerateSignature(DispatcherMessage dispatcherMessage, ILogger logger, string privateKeyXml, string methodName, string queryString = null, string[] exceptionHeaders = null)
        {
            var requestParameters = !string.IsNullOrWhiteSpace(queryString) ?
                queryString.Split('&')
                    .Select(a => new
                    {
                        Key = HttpUtility.UrlEncode(a.Split('=')[0]),
                        Value = HttpUtility.UrlEncode(a.Split('=').Length == 2 ? a.Split('=')[1] : string.Empty)
                    })
                    .OrderBy(a => a.Key)
                    .Select(a => a.Key + "=" + a.Value)
                    .Aggregate((a, b) => a + "&" + b) : string.Empty;

            var canonicalHeaders = "\n";

            IEnumerable<KeyValuePair<string, string[]>> filteredHeaders = dispatcherMessage.RequestHeaders;
            if (exceptionHeaders != null && exceptionHeaders.Any())
                filteredHeaders = dispatcherMessage.RequestHeaders
                    .Where(a => !exceptionHeaders.Contains(a.Key));

            if (filteredHeaders.Any())
                canonicalHeaders = filteredHeaders
                                        .Select(a => new { Key = a.Key.ToLower(), Value = a.Value.First().ToString().Trim().Replace(" ", "").Replace("  ", string.Empty).Replace("\t", string.Empty) })
                                        .OrderBy(a => a.Key)
                                        .Select(a => a.Key + ":" + a.Value)
                                        .Aggregate((a, b) => a + "\n" + b) + "\n";

            var signedHeaders = filteredHeaders.Select(a => a.Key.ToLower())
                .OrderBy(a => a)
                .Aggregate((a, b) => a + ";" + b);

            var canonicalRequestParams = new[] {
                dispatcherMessage.HttpMethod.ToString().ToUpper(),
                methodName,
                requestParameters,
                canonicalHeaders,
                signedHeaders
            };

            var canonicalRequestString = canonicalRequestParams.Aggregate((a, b) => a + "\n" + b);
            logger.LogInformation($"canonicalRequestString: {canonicalRequestString}");

            var canonicalRequestHash = canonicalRequestString.ToSha256();

            logger.LogInformation($"canonicalRequestHash: {canonicalRequestHash}");
            var signedCanonicalReq = canonicalRequestHash.SignWithRsa(privateKeyXml);

            logger.LogInformation($"signedCanonicalReq: {signedCanonicalReq}");

            //dispatcherMessage.RequestHeaders.Add("Signature", new[] { signedCanonicalReq });
            //dispatcherMessage.RequestHeaders.Add("SignedHeaders", new[] { signedHeaders });

            var headers = new Dictionary<string, string>
            {
                { "Signature", signedCanonicalReq },
                { "SignedHeaders", signedHeaders }
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.Trace)}",
                $"{nameof(InputRequest.NationalCode)}"
            };
        }

        private async Task<List<ErrorItemWithValue>> GenerateErrorList(IRequestManager requestManager, UnSuccessResponse response)
        {
            if (response?.Result is null || !response.Result.Any())
                return null;

            var errors = new List<ErrorItemWithValue>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in response.Result)
            {
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0);
                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("ExMacna", error.Code.ToSafeString(), 4129, 0);

                var propertyPath = propPath ?? null;
                errors.Add(ExceptionHelper.GenerateError(message.RsCode, error.Param, error.Values, propertyPath, message.FaMessage));
            }

            return errors;
        }

        #endregion
    }
}
