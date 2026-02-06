using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sayah.GetNumberOfAccounts.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Sayah.GetNumberOfAccounts.Models;
using Mediator.Ex.Sayah.GetNumberOfAccounts.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Microsoft.Extensions.Logging;

//ESBEX-4107
namespace Mediator.Ex.Sayah.GetNumberOfAccounts
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                var username = CommonHelper.GetApiOptionOrSataticValue(dispatcherMessage, MediatorConst.SayahUsername);
                var password = CommonHelper.GetApiOptionOrSataticValue(dispatcherMessage, MediatorConst.SayahPassword);
                var soapAction = CommonHelper.GetApiOptionOrSataticValue(dispatcherMessage, MediatorConst.SoapActionValue);

                CalculateHeaders(dispatcherMessage,username, password, soapAction);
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
                    throw new MediatorException("SayahResponseIsEmpty", (int)RsCodeType.UnknownError);

                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>() ?? throw new MediatorException("SayahResponseIsNull", (int)RsCodeType.UnknownError);

                var getNumberOfAccountsResult = (response.Body?.GetNumberOfAccountsResponse?.GetNumberOfAccountsResult) ?? throw new MediatorException("GetNumberOfAccountsResultIsNull", (int)RsCodeType.UnknownError);

                var rsCode = !getNumberOfAccountsResult.HasError ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);

                Result result;
                if (rsCode == (int)RsCodeType.SuccessResult)
                    result = Result.Set(message, getNumberOfAccountsResult);
                else
                {
                    var errorList = await GenerateErrorList(requestManager, getNumberOfAccountsResult);
                    result = Result.Set(message, errors: errorList);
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string sayahUsername, string sayahPassword, string soapAction)
        {
            var auth = $"{sayahUsername}:{sayahPassword}";
            var authorization = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headersKeyValues = new Dictionary<string, string>
                {
                    { MediatorConst.SoapAction, soapAction},
                    { MediatorConst.Authorization, authorization }
                };

            Helpers.HeaderHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                { nameof(InputRequest.NationalOrLegalId) },
                { nameof(InputRequest.CustomerType) }
            };
        }

        private static async Task<List<ErrorItem>> GenerateErrorList(IRequestManager requestManager, GetNumberOfAccountsResult response)
        {
            var errorResponseList = new List<ErrorItem>();
            var InputProperties = ExtractInputProperties();

            foreach (var error in response.Errors?.Error)
            {
                var errorDsc = error.ErrorDsc?.Trim();
                var message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, error.ErrorCd);
                var propPath = InputProperties.FirstOrDefault(f => f.IndexOf(errorDsc, StringComparison.OrdinalIgnoreCase) >= 0);
                if (propPath != null)
                {
                    errorResponseList.Add(new ErrorItem
                    {
                        Desc = message.FaMessage,
                        Code = message.RsCode,
                        ParamName = errorDsc,
                        ParamPath = propPath
                    });
                }
                else
                {
                    errorResponseList.Add(new ErrorItem
                    {
                        Desc = errorDsc,
                        Code = message.RsCode,
                    });
                }
            }

            return errorResponseList;
        }

        #endregion
    }
}
