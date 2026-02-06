using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Sayah.CustomerHasCommonShebaId.Models;
using Mediator.Ex.Sayah.CustomerHasCommonShebaId.Shared;
using Mediator.Ex.Sayah.CustomerHasCommonShebaId.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Sayah.CustomerHasCommonShebaId.Helpers.HeaderHelper;

//ESBEX-3765
namespace Mediator.Ex.Sayah.CustomerHasCommonShebaId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                var username = CommonHelper.GetApiOptionOrSataticValue(dispatcherMessage, MediatorConst.SayahUsername);
                var password = CommonHelper.GetApiOptionOrSataticValue(dispatcherMessage, MediatorConst.SayahPassword);
                CalculateHeaders(dispatcherMessage, username, password);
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

                var customerHasShebaIdResult = (response.Body?.CustomerHasCommonShebaIdResponse?.CustomerHasCommonShebaIdResult) ?? throw new MediatorException("CustomerHasCommonShebaIdResultIsNull", (int)RsCodeType.UnknownError);

                var rsCode = !customerHasShebaIdResult.HasError ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);

                Result result;
                if (rsCode == (int)RsCodeType.SuccessResult)
                    result = Result.Set(message, customerHasShebaIdResult);
                else
                {
                    var errorList = await GenerateErrorList(requestManager, customerHasShebaIdResult);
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string sayahUsername, string sayahPassword)
        {
            var auth = $"{sayahUsername}:{sayahPassword}";
            var authorization = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headersKeyValues = new Dictionary<string, string>
                {
                    { MediatorConst.SoapAction, MediatorConst.SoapActionValue},
                    { MediatorConst.Authorization, authorization }
                };

            HeaderHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                { nameof(InputRequest.AccountOwnerType) },
                { nameof(InputRequest.NationalId) },
                { nameof(InputRequest.LegalId) },
                { nameof(InputRequest.ShebaId) }
            };
        }

        private static async Task<List<ErrorItem>> GenerateErrorList(IRequestManager requestManager, CustomerHasCommonShebaIdResult response)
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