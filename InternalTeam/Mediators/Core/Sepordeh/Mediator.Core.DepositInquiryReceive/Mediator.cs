using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;
using System;
using System.Linq;
using System.Collections.Generic;

namespace Mediator.Core.DepositInquiryReceive
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var ExternalInquiryIbanRequest = dispatcherMessage.GetExtraValue<string>("InquiryIbanRequest");
            try
            {
                var requestModel = string.IsNullOrEmpty(ExternalInquiryIbanRequest) ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>() : ExternalInquiryIbanRequest.JsonDeserialize<RequestModel>();
                CheckValidation(requestModel);

                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                dispatcherMessage.SetExtraValue("Iban", requestModel.Iban);
                var inquiryList = requestModel.InquiryList != null && requestModel.InquiryList.Any() ? string.Join("#", requestModel.InquiryList) : "";
                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<list version=""2"">
                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                   <usecase name=""new-deposit-inquiry-receive"">
                        <parameter key=""iban"" value=""{requestModel.Iban}"" type=""constant""/>
                        <parameter key=""paymentCode"" value=""{requestModel.PaymentCode}"" type=""constant""/>
                        <parameter key=""codeType"" value=""{requestModel.CodeType}"" type=""constant""/>
                        <parameter key=""inquiryList"" value=""{inquiryList}"" type=""constant""/>
                    </usecase>
                </usecases>
                </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException ex)
            {

                if (string.IsNullOrWhiteSpace(ExternalInquiryIbanRequest))
                    throw;
                else
                    logger.LogWarning(ex, ex.Message);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                if (string.IsNullOrWhiteSpace(ExternalInquiryIbanRequest))
                    throw new MediatorException(ex.Message, 0);
                else
                    dispatcherMessage.IsPreMediationStep = true;

            }
        }

        private void CheckValidation(RequestModel requestModel)
        {
            List<ErrorItem> errorItems = new List<ErrorItem>();

            string[] codeTypeList = { "01", "02", "03", "04", "05" };
            if (!string.IsNullOrEmpty(requestModel.CodeType) && !codeTypeList.Contains(requestModel.CodeType))
            {
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "CodeType" });
            }
            if (!string.IsNullOrEmpty(requestModel.CodeType) &&  (requestModel.InquiryList == null || !requestModel.InquiryList.Any()))
            {
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "InquiryList" });
            }

            if (requestModel.Iban.Length != 26 || !requestModel.Iban.Remove(0, 2).All(char.IsDigit) || !requestModel.Iban.ToLower().StartsWith("ir"))
            {
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "Iban" });
            }
            if (errorItems is not null && errorItems.Any())
            {
                throw new MediatorException("Invalid input", 1038, errorItems);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = string.Empty;
            if (dispatcherMessage.IsSuccessStatusCode)
            {
                try
                {
                    dynamic deserializedResult = null;

                    await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                    if (deserializedResult is ResponseModel responseModel)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("core", responseModel.RsCode);
                        if (message.RsCode == 1)
                            endPointResponse = new
                            {
                                IsSuccess = true,
                                message.RsCode,
                                Message = message.FaMessage,
                                ResultData = new
                                {
                                    responseModel.DepositTitle,
                                    responseModel.PaymentCodeValid,
                                    responseModel.PaymentCode,
                                    responseModel.AccountStatus,
                                    responseModel.DepositNumber,
                                    responseModel.AccountComment,
                                    Iban = dispatcherMessage.GetExtraValue<string>("Iban"),
                                    responseModel.AccountType,
                                    responseModel.CodeType,
                                    responseModel.InquiryValid,
                                    InquiryList = responseModel.InquiryList?.IBANInquiryList,
                                    SharedCustomers = responseModel.SharedCustomers?.SharedCustomer?.Select(x => new
                                    {
                                        x.AdvertisementDate,
                                        x.BirthDateOrRegisterDate,
                                        x.BirthLocation,
                                        x.BirthCountry,
                                        x.Person?.BirthCertificateNumber,
                                        x.Person?.BirthCertificateSerialNumber,
                                        x.CertificateNumberOrRegisterationNumber,
                                        x.CertificateSerialOrRegisterationSerial,
                                        x.ContactNumber,
                                        x.CustomerNumber,
                                        x.EconomicalCode,
                                        x.FatherNameOrCompanyType,
                                        x.FirstName,
                                        HomeAddresses = x.HomeAddresses?.SharedAddress?.Select(a => new
                                        {
                                            a.Id,
                                            a.Address,
                                            a.PhoneNumber,
                                            a.CellphoneNo,
                                            a.Fax,
                                            a.Email,
                                            a.PostalCode,
                                            a.MainStreet,
                                            a.Plaque,
                                            a.Floor,
                                            a.Unit
                                        }),
                                        x.Id,
                                        x.LastName,
                                        x.LiveStatus,
                                        x.NationalCode,
                                        x.Nationality,
                                        x.NationalCodeSerialNumber,
                                        x.OfficialPaperDate,
                                        x.OfficialPaperNumber,
                                        x.PractitionerCount,
                                        x.RegisterLocation,
                                        x.RegisterLocationCode,
                                        x.Sex,
                                        x.ShahabServiceCode,
                                        x.State,
                                        x.Surname,
                                        x.Title,
                                        WorkAddresses = x.WorkAddresses?.SharedAddress?.Select(a => new
                                        {
                                            a.Id,
                                            a.Address,
                                            a.PhoneNumber,
                                            a.CellphoneNo,
                                            a.Fax,
                                            a.Email,
                                            a.PostalCode,
                                            a.MainStreet,
                                            a.Plaque,
                                            a.Floor,
                                            a.Unit
                                        })
                                    })
                                }
                            }.ToJson();
                        else
                        {
                            endPointResponse = SetUnsuccessResult(message.RsCode, responseModel.ErrorMessage);

                            dispatcherMessage.SetExtraValue("AccountStatus", responseModel.AccountStatus);
                            dispatcherMessage.SetExtraValue("PaymentCode", responseModel.PaymentCode);
                            dispatcherMessage.SetExtraValue("PaymentCodeValid", responseModel.PaymentCodeValid);
                        }
                    }
                    else
                    {
                        var response = deserializedResult as GeneralVO;
                        var message = await requestManager.GetThirdPartyResultMessages("core", response.rsCode);
                        endPointResponse = SetUnsuccessResult(message.RsCode, response.errorMessage);
                    }
                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch("outfowExc", ex);
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.GetExtraValue<string>("InquiryIbanRequest")))
                        throw new MediatorException("outfowExc", 0);
                }
            }
            dispatcherMessage.SetExtraValue("InquiryIbanResponse", endPointResponse);
            dispatcherMessage.EndPointResponse = endPointResponse;
            dispatcherMessage.ContentType = "application/json";
        }
        private string SetUnsuccessResult(int rsCode, string message)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message,
            }.ToJson();
        }
    }
}
