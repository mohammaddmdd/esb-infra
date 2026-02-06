using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Linq;

namespace Mediator.InquiryOtherBankIbanInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"DEPOSITIBANINQUIRYRECEIVE");
                if (string.IsNullOrWhiteSpace(body))
                    body = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestModel = body.JsonDeserialize<RequestModel>();

                if (IsBadRequest(requestModel))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    message.EnMessage = "UNSUCCESSFUL";
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    dispatcherMessage.SetExtraValue("Iban", requestModel.Iban);
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var userName = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                    var passWord = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                    var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                    var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                    var biccodesList = dispatcherMessage.ApiOptions["ApplicantBicCodes"];
                    var bankCode = dispatcherMessage.ApiOptions["BankId"].ToSafeInt().ToSafeString();

                    var swiftCode = biccodesList.SplitString(",").FirstOrDefault(i => i.Contains(bankCode)).SplitString(":").FirstOrDefault();
                    if (string.IsNullOrEmpty(swiftCode))
                        logger.LogWarning("ApplicantBicCodes and BankId  mapping not matched!");


                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                <list>
                                                                    <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                                                        <usecase usePattern=""true"" pattern=""deposit-iban-inquiry-send.txt"" subsystem=""deposit"" name=""deposit-iban-inquir-send"">
                                                                            <request no=""1"">
                                                                                <parameter key=""isGovernmentAccount"" value=""{requestModel.IsGovernmentAccount}"" type=""constant"" />
                                                                                <parameter key=""depositIBAN"" value=""{requestModel.Iban}"" type=""constant"" />
                                                                                <parameter key=""bankId"" value=""select b.id from Bank b where b.swiftCode='{swiftCode}'"" type=""query"" />
                                                                                <parameter key=""printErrorInResultPage"" value=""{requestModel.PrintErrorInResultPage.ToSafeString().ToLower()}"" type=""constant"" />
                                                                                <parameter key=""inquiryAmount"" value=""{requestModel.Amount}"" type=""constant"" />
                                                                                <parameter key=""billIdentification"" value=""{requestModel.PaymentId ?? ""}"" type=""constant"" />
                                                                            </request>
                                                                            <request no=""2"">
                                                                                <parameter key=""depositIBAN"" value=""{requestModel.Iban}"" type=""constant"" />
                                                                            </request>
                                                                        </usecase>
                                                                    </usecases>
                                                                </list>";
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Post;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            string result;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                result = FillFailedTemplateResult(message);
            }
            else
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                if (serializedResult is ResponseModel castModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);

                    if (message.RsCode == 1)
                    {
                        var iban = dispatcherMessage.GetExtraValue<string>("Iban");
                        result = FillSuccessTemplateResult(message, castModel, iban);
                    }
                    else
                    {
                        message.EnMessage = "UNSUCCESSFUL";
                        message.FaMessage = castModel.ErrorMessage;
                        result = FillFailedTemplateResult(message);
                    }
                }
                else
                {
                    var generalModel = (serializedResult as GeneralVO);
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    message.EnMessage = "UNSUCCESSFUL";
                    message.FaMessage = generalModel.errorMessage;
                    result = FillFailedTemplateResult(message);
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.SetExtraValue($"INQUIRYOTHERBANKIBANINFO", result);
            dispatcherMessage.ContentType = "application/json";

        }
        private bool IsBadRequest(RequestModel model)
        {
            return string.IsNullOrWhiteSpace(model.PaymentId) && model.PaymentId?.Length > 30;
        }
        private string FillSuccessTemplateResult(Message message, ResponseModel model, string iban)
        {
            long? paymentCode = string.IsNullOrEmpty(model.PaymentCode) || !model.PaymentCode.All(char.IsDigit) ? null : (long?)long.Parse(model.PaymentCode);
            var paymentCodeValid = model.PaymentCodeValid.ToLower() == "true" || model.PaymentCodeValid == "1" ? 1 : 0;
            return new
            {
                message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                referenceNumber = model.ReferenceNumber,
                accountNumber = model.AccountNumber,
                accountStatus = model.AccountStatus,
                accountComment = model.AccountComment,
                paymentCode,
                paymentCodeValid,
                iban,
                ibanAccountOwnerList = model.AccountOwner?.AccountOwnerVo?.Select(x =>
                        new {
                            firstName = x?.FirstName,
                            lastName = x?.LastName
                        }
                    )
            }.ToJson();
        }
        private string FillFailedTemplateResult(Message message)
        {
            return new
            {
                message.RsCode,
                Message = message.FaMessage,
                IsSuccess = false
            }.ToJson();
        }

    }
}
