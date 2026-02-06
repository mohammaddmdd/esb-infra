
using Polly;
using System;
using System.Web;
using System.Net;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Macna.BillInfo.Models;
using Mediator.Ex.Macna.BillInfo.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

//ESBEX-3361
namespace Mediator.Ex.Macna.BillInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeader(dispatcherMessage, logger, outputRequest);
                dispatcherMessage.UrlEncodeParams = outputRequest;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                Message message ;

                switch (response)
                {
                    case SuccessResponse successResponse:
                        {
                            if (dispatcherMessage.IsSuccessStatusCode)
                            {
                                var rscode = successResponse.Status == 0 && successResponse.Result != null ? 1 : 4129;

                                message = await requestManager.GetResultMessageByRsCode(rscode);
                                if (rscode == 1)
                                    result = Result.CreateSuccess(message, successResponse.Result);
                                else
                                    result = Result.CreateUnsuccess(message);

                            }
                            else
                            {
                                var rscode = dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized ? 1115 : 4129;
                                message = await requestManager.GetResultMessageByRsCode(rscode);
                                result = Result.CreateUnsuccess(message);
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

                            result = Result.CreateUnsuccess(message, errors);
                            break;
                        }
                    default:
                        {
                            message = await requestManager.GetResultMessageByRsCode(4129);
                            result = Result.CreateUnsuccess(message);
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

        private static List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.Trace)}",
                $"{nameof(InputRequest.RequestDate)}",
                $"{nameof(InputRequest.FunctionCode)}",
                $"{nameof(InputRequest.BillingPeriod)}",
                $"{nameof(InputRequest.MacnaCode)}",
                $"{nameof(InputRequest.Pan)}",
                $"{nameof(InputRequest.BillDate)}",
                $"{nameof(InputRequest.PaymentDue)}",
                $"{nameof(InputRequest.MinimumPayment)}",
                $"{nameof(InputRequest.UsedCredit)}",
                $"{nameof(InputRequest.LineOfCredit)}",
                $"{nameof(InputRequest.DebitPurchase)}",
                $"{nameof(InputRequest.DebitInterest)}",
                $"{nameof(InputRequest.DebitPenalty)}",
                $"{nameof(InputRequest.DebitCharge)}",
                $"{nameof(InputRequest.DebitFee)}",
                $"{nameof(InputRequest.PaidPurchase)}",
                $"{nameof(InputRequest.PaidInterest)}",
                $"{nameof(InputRequest.PaidPenalty)}",
                $"{nameof(InputRequest.PaidCharge)}",
                $"{nameof(InputRequest.PaidFee)}",
                $"{nameof(InputRequest.Discount)}",
                $"{nameof(InputRequest.TransactionsCount)}",
                $"{nameof(InputRequest.TotalPurchase)}",
                $"{nameof(InputRequest.DebitSuspended)}",
                $"{nameof(InputRequest.DebitPostponed)}",
                $"{nameof(InputRequest.DebitDoubtful)}",
                $"{nameof(InputRequest.RefundPeriod)}",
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
                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("ExMacna", error.Code.ToSafeString(), 4129, 0);

                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0);
                var propertyPath = propPath ?? null;
                errors.Add(ExceptionHelper.GenerateError(message.RsCode, error.Param, error.Values, propertyPath, message.FaMessage));
            }

            return errors;
        }
        
        private static void CalculateHeader(DispatcherMessage dispatcherMessage, ILogger logger, List<KeyValuePair<string, string>> outputs)
        {
            var auth = $"{dispatcherMessage.ApiOptions["Ex-Macna-UserName"]}:{dispatcherMessage.ApiOptions["Ex-Macna-Password"]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headerKeyValues = new Dictionary<string, string>
            {
                {"Authorization", authBasic},
                {"Content-Type", "application/x-www-form-urlencoded" },
                {"host", dispatcherMessage.ApiOptions["Ex-Macna-HostName"]},
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValues);

            var queryString = GetQueryString(outputs);
            var privateKey = dispatcherMessage.ApiOptions["Ex-Macna-AcquirerPrivateKey"];            
            var methodName = dispatcherMessage.ApiOptions["Ex-Macna-BillInfo-MethodName"];

            GenerateSignature(dispatcherMessage, logger, privateKey, methodName, queryString, new[] { "ClientIP", "Accept-Version", "Authorization", "Content-Type" });
        }

        private static string GetQueryString(List<KeyValuePair<string, string>> outputs)
        {
            var outputStringBuilder = new StringBuilder();
            foreach (var output in outputs)
            {
                outputStringBuilder.Append($"{output.Key}={output.Value}&");
            }
            var queryString = outputStringBuilder.Remove(outputStringBuilder.Length - 1, 1).ToSafeString();
            return queryString;
        }

        private static void GenerateSignature(DispatcherMessage dispatcherMessage, ILogger logger, string privateKeyXml, string methodName, string queryString = null, string[] exceptionHeaders = null)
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
        
        #endregion
    }
}
