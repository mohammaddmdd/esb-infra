using Polly;
using System.Net;
using System.Web;
using System.Text;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Macna.GetCode.Shares;
using Mediator.Ex.Macna.GetCode.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Macna.GetCode.Helpers.HeaderHelper;
using Newtonsoft.Json;

//ESBEX-3361
namespace Mediator.Ex.Macna.GetCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.UrlEncodeParams = outputRequest;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.UrlencodedType;
                CalculateHeader(dispatcherMessage, requestManager, logger, outputRequest);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                Response response = null;
                //Policy<Response>
                //    .Handle<Exception>()
                //    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnSuccessResponse>())
                //    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>());
                Policy<Response>
                   .Handle<Exception>()
                   .Fallback((cancellationToken) => response = JsonConvert.DeserializeObject<UnSuccessResponse>(dispatcherMessage.EndPointResponse))
                   .Execute(() => response = JsonConvert.DeserializeObject<SuccessResponse>(dispatcherMessage.EndPointResponse));

                if (response?.Status is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;

                switch (response)
                {
                    case SuccessResponse successResponse:
                        {
                            if (dispatcherMessage.IsSuccessStatusCode)
                            {
                                var rscode = successResponse.Status == (int)MacnaStatusType.Success && successResponse.Result != null
                                    ? (int)RsCodeType.SuccessResult
                                    : (int)RsCodeType.InvalidServerResponse;
                                message = await requestManager.GetResultMessageByRsCode(rscode);

                                if (rscode == (int)RsCodeType.SuccessResult)
                                    result = Result.Create(message, successResponse);
                                else
                                    result = Result.CreateUnsuccess(message);
                            }
                            else
                            {
                                int rscode = dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized ? (int)RsCodeType.InvalidSign : (int)RsCodeType.InvalidServerResponse;
                                message = await requestManager.GetResultMessageByRsCode(rscode);
                                result = Result.CreateUnsuccess(message);
                            }
                            break;
                        }
                    case UnSuccessResponse unsuccessResponse:
                        {
                            var errors = new List<ErrorItemWithValue>();
                            if (unsuccessResponse.Status == (int)MacnaStatusType.Unsuccess)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                errors = await GenerateErrorList(requestManager, unsuccessResponse);
                            }
                            else if (unsuccessResponse.Status == (int)MacnaStatusType.Unauthorize)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidSign);
                            else
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);

                            result = Result.CreateUnsuccess(message, errors);
                            break;
                        }
                    default:
                        {
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                            result = Result.CreateUnsuccess(message);
                            break;
                        }
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods
        private void CalculateHeader(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, List<KeyValuePair<string, string>> outputs)
        {
            var auth = $"{dispatcherMessage.ApiOptions[MediatorConst.MacnaUserName]}:{dispatcherMessage.ApiOptions[MediatorConst.MacnaPassword]}";
            string authorization = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headerKeyValues = new Dictionary<string, string>
            {
                {MediatorConst.Authorization, authorization},
                {MediatorConst.Host, dispatcherMessage.ApiOptions[MediatorConst.HostName]},
                {MediatorConst.ContentType, MediatorConst.UrlencodedType }
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headerKeyValues);

            var queryString = GetQueryString(outputs);
            var privateKey = dispatcherMessage.ApiOptions[MediatorConst.AcquirerPrivateKey];
            GenerateSignature(dispatcherMessage, logger, privateKey, queryString, new[] { MediatorConst.ClientIP, MediatorConst.AcceptVersion, MediatorConst.Authorization, MediatorConst.ContentType });
        }

        private string GetQueryString(List<KeyValuePair<string, string>> outputs)
        {
            var outputStringBuilder = new StringBuilder();
            foreach (var output in outputs)
            {
                outputStringBuilder.Append($"{output.Key}={output.Value}&");
            }
            var queryString = outputStringBuilder.Remove(outputStringBuilder.Length - 1, 1).ToSafeString();
            return queryString;
        }

        private void GenerateSignature(DispatcherMessage dispatcherMessage, ILogger logger, string privateKeyXml, string queryString = null, string[] exceptionHeaders = null)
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
                                        .Select(a => new { Key = a.Key.ToLower(), Value = a.Value.First().ToString().Trim().Replace(" ", string.Empty).Replace("  ", string.Empty).Replace("\t", string.Empty) })
                                        .OrderBy(a => a.Key)
                                        .Select(a => a.Key + ":" + a.Value)
                                        .Aggregate((a, b) => a + "\n" + b) + "\n";

            var signedHeaders = filteredHeaders.Select(a => a.Key.ToLower())
                .OrderBy(a => a)
                .Aggregate((a, b) => a + ";" + b);

            var canonicalRequestParams = new[] {
                dispatcherMessage.HttpMethod.ToString().ToUpper(),
                dispatcherMessage.ApiOptions[MediatorConst.MethodName],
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

            //dispatcherMessage.RequestHeaders.Add(MediatorConst.Signature, new[] { signedCanonicalReq });
            //dispatcherMessage.RequestHeaders.Add(MediatorConst.SignedHeaders, new[] { signedHeaders });
            var headers = new Dictionary<string, string>
            {
                { MediatorConst.Signature, signedCanonicalReq },
                { MediatorConst.SignedHeaders, signedHeaders }
            };
            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }
        private List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.Trace)}",
                $"{nameof(InputRequest.NationalCode)}",
                $"{nameof(InputRequest.BirthCertificate)}",
                $"{nameof(InputRequest.BirthCertificateSerial)}",
                $"{nameof(InputRequest.BirthCertificateSerie)}",
                $"{nameof(InputRequest.BirthCity)}",
                $"{nameof(InputRequest.BirthDate)}",
                $"{nameof(InputRequest.BirthIssueCity)}",
                $"{nameof(InputRequest.BranchCode)}",
                $"{nameof(InputRequest.CardType)}",
                $"{nameof(InputRequest.DrivingLicence)}",
                $"{nameof(InputRequest.FatherName)}",
                $"{nameof(InputRequest.FirstName)}",
                $"{nameof(InputRequest.LastName)}",
                $"{nameof(InputRequest.Passport)}",
                $"{nameof(InputRequest.PostalCode)}",
                $"{nameof(InputRequest.RequestedCredit)}",
                $"{nameof(InputRequest.Sex)}",
            };
        }

        private async Task<List<ErrorItemWithValue>> GenerateErrorList(IRequestManager requestManager, UnSuccessResponse response)
        {
            if (response.Result is null || !response.Result.Any())
                return null;

            var errors = new List<ErrorItemWithValue>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in response.Result)
            {
                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, error.Code.ToSafeString(), (int)RsCodeType.InvalidServerResponse, (int)RsCodeType.UnknownError);
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0);

                var prop = propPath ?? null;
                var errorItem = new ErrorItemWithValue
                {
                    Code = message.RsCode,
                    Desc = message.FaMessage,
                    ParamName = error.Param,
                    ParamPath = !string.IsNullOrWhiteSpace(prop) ? prop : error.Param,
                    Values = error.Values != null ? new List<object> { error.Values } : null
                };
                errors.Add(errorItem);
            }

            return errors;
        }
        #endregion
    }
}