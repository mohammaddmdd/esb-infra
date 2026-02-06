using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Cbi.AcquirerInquiryIban.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Cbi.AcquirerInquiryIban.Models;
using Mediator.Ex.Cbi.AcquirerInquiryIban.Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;

//ESBEX-2959, 3909, 4042, 4074, 4086 , 4109, 4172, 4215
namespace Mediator.Ex.Cbi.AcquirerInquiryIban
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var acquirerInquiryIsGovernmentIban = dispatcherMessage.GetExtraValue<bool>(MediatorConst.AcquirerInquiryIsGovernmentIban).ToSafeBool();
                logger.LogInformation($"IsGov From ExtraData: {acquirerInquiryIsGovernmentIban}");

                var govIbanPatterns = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GovIbanPaterns, "010")?.SplitString(",");
                bool isGovernmentIbanPattern = govIbanPatterns.Any(a => a.Equals(inputRequest.Iban.Substring(4, 3), StringComparison.OrdinalIgnoreCase));
                dispatcherMessage.SetExtraValue("IsGovernmentIbanPattern", isGovernmentIbanPattern);

                bool isGovernmentIban = false;
                if (acquirerInquiryIsGovernmentIban)
                {
                    isGovernmentIban = isGovernmentIbanPattern && !string.IsNullOrWhiteSpace(inputRequest.PaymentCode);
                }

                var bankBicCode = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BankBicCode);
                if (bankBicCode.ToLower() != inputRequest.ApplicantBicCode.ToLower())
                    inputRequest.ApplicantBicCode = bankBicCode;

                var outputRequest = OutputRequest.Create(inputRequest, isGovernmentIban);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue(MediatorConst.OriginalKey, inputRequest.OriginalKey);

                var path = isGovernmentIban
                  ? CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IbanPathGov, "/IBANSpecEnquiry/rest/api/EISInquiry/PaymentIDInquiry")
                  : CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IbanPath, "/IBANSpecEnquiry/rest/api/v1/EISInquiry/ibanInquiry");

                dispatcherMessage.SetEndPoint(path, true);

                logger.LogInformation($"IsGov: {isGovernmentIban} Path: {path} Uri: {dispatcherMessage.GetEndPoint()}");
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnKnownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>()) ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnKnownError);

                var isGovernmentIbanPattern = dispatcherMessage.GetExtraValue<bool>("IsGovernmentIbanPattern");
                var showIsGovernmentIban = CommonHelper.IsAllowedClient(dispatcherMessage.ApiKey, CommonHelper.GetConfig(dispatcherMessage, MediatorConst.AllowedApiKeys));
                var acquirerInquiryIsGovernmentIban = dispatcherMessage.GetExtraValue<bool>(MediatorConst.AcquirerInquiryIsGovernmentIban).ToSafeBool();
                var acquirerInquiryIbanResponse = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.AcquirerInquiryIban}");

                Result nonGovermentalResponse = null;
                if (acquirerInquiryIsGovernmentIban && !string.IsNullOrWhiteSpace(acquirerInquiryIbanResponse))
                {
                    nonGovermentalResponse = acquirerInquiryIbanResponse?.JsonDeserialize<Result>();
                }

                var message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, response.ErrorCode);
                if (message.RsCode == 1)
                {
                    var originalKey = dispatcherMessage.GetExtraValue<string>(MediatorConst.OriginalKey);
                    dispatcherMessage.EndPointResponse = ResultSuccess.Create(message, response, nonGovermentalResponse, originalKey, acquirerInquiryIsGovernmentIban, showIsGovernmentIban, isGovernmentIbanPattern).ToJson();
                }
                else
                {
                    List<ErrorItem> errors = null;
                    if (message.RsCode == (int)RsCodeType.InvalidIBANNumber || message.RsCode == (int)RsCodeType.InvalidBankBicCode)
                    {
                        var errorParamName = message.RsCode == (int)RsCodeType.InvalidIBANNumber ? "Iban" : "ApplicantBicCode";
                        errors = CreateErrorList(message, errorParamName);
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                    }

                    var sameOutput = false;
                    var matchingHeaderKey = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(key => key.Equals(MediatorConst.SameOutput, StringComparison.OrdinalIgnoreCase));
                    if (!string.IsNullOrEmpty(matchingHeaderKey))
                        sameOutput = dispatcherMessage.RequestHeaders[matchingHeaderKey].First().ToSafeBool();

                    if (sameOutput)
                    {
                        var originalKey = dispatcherMessage.GetExtraValue<string>(MediatorConst.OriginalKey);
                        dispatcherMessage.EndPointResponse = ResultFailed.Create(message, response, nonGovermentalResponse, originalKey, acquirerInquiryIsGovernmentIban, showIsGovernmentIban, isGovernmentIbanPattern, errors).ToJson();
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = ResultFailed.Create(message, errors).ToJson();
                    }

                    var showNonGovernmentalResponse = CommonHelper.GetConfig(dispatcherMessage, "ShowNonGovernmentalResponse", "false").ToSafeBool();
                    if (acquirerInquiryIsGovernmentIban && showNonGovernmentalResponse)
                    {
                        acquirerInquiryIbanResponse = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.AcquirerInquiryIban}");
                        dispatcherMessage.EndPointResponse = acquirerInquiryIbanResponse;
                    }
                }
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnKnownError);
            }
        }

        #region PrivateMethods

        private static List<ErrorItem> CreateErrorList(Message message, string param)
        {
            return new List<ErrorItem>()
                    {
                        new ErrorItem()
                        {
                             Code = message.RsCode,
                             Desc = message.FaMessage,
                             ParamName = param,
                             ParamPath = param
                        }
                    };
        }

        #endregion
    }
}
