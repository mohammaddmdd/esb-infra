using Mediator.In.Core.UpdateLegalCustomer.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.UpdateLegalCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializeResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());
                if (serializeResult is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    if (!string.IsNullOrEmpty(responseModel.ErrorMessage) && responseModel.RsCode != "CU_61")
                        message.FaMessage = responseModel.ErrorMessage;
                    dispatcherMessage.EndPointResponse = message.RsCode == 1
                        ? ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel.CustomerNumber)
                        : ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, string.IsNullOrEmpty(model?.errorMessage) ? message.FaMessage : model.errorMessage, message.RsCode);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }

        #region private methods
        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list>
                                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/initialization"">
                                                <usecase pattern=""pattern/customer/update-legal-customer-for-service.txt"" subsystem=""customer"" name=""update-legal-customer-for-service"">
                                                    <request no=""1"">
                                                        <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                                                        {AddOptionalTags(requestModel)}
                                                    </request>
                                                </usecase>
                                            </usecases>
                                        </list>";
        }

        private string AddOptionalTags(RequestModel requestModel)
        {
            var optionalTags = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(requestModel.AdvertisementDate))
                optionalTags.Append($@"<parameter key=""advertisementDate"" value=""{requestModel.AdvertisementDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.OfficialPaperDate))
                optionalTags.Append($@"<parameter key=""officialPaperDate"" value=""{requestModel.OfficialPaperDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.AdvertisingNumber))
                optionalTags.Append($@"<parameter key=""adNumber"" value=""{requestModel.AdvertisingNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.OfficialPaperNumber))
                optionalTags.Append($@"<parameter key=""officialPaperNumber"" value=""{requestModel.OfficialPaperNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ExpirationDate))
                optionalTags.Append($@"<parameter key=""expirationDate"" value=""{requestModel.ExpirationDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.CustomerGroup))
                optionalTags.Append($@"<parameter key=""customerGroup"" value=""{requestModel.CustomerGroup}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.RegistrationLocation))
                optionalTags.Append($@"<parameter key=""city"" value=""{requestModel.RegistrationLocation}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.EconomicalSection))
                optionalTags.Append($@"<parameter key=""economicalSection"" value=""{requestModel.EconomicalSection}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.EconomicalCode))
                optionalTags.Append($@"<parameter key=""economicalCode"" value=""{requestModel.EconomicalCode}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ResidentialStatus))
                optionalTags.Append($@"<parameter key=""residentialStatus"" value=""{requestModel.ResidentialStatus}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ContactNumber))
                optionalTags.Append($@"<parameter key=""contactNumber"" value=""{requestModel.ContactNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.MobileNumber))
                optionalTags.Append($@"<parameter key=""cellPhoneNumber"" value=""{requestModel.MobileNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.RegisteredCapital))
                optionalTags.Append($@"<parameter key=""registeredCapital"" value=""{requestModel.RegisteredCapital}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Assets))
                optionalTags.Append($@"<parameter key=""assets"" value=""{requestModel.Assets}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.EmployedCount))
                optionalTags.Append($@"<parameter key=""practitionerCount"" value=""{requestModel.EmployedCount}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.SalesAmount))
                optionalTags.Append($@"<parameter key=""salesAmount"" value=""{requestModel.SalesAmount}"" type=""constant""/>");

            if (requestModel.IsPolitical != null)
                optionalTags.Append($@"<parameter key=""isPolitical"" value=""{requestModel.IsPolitical}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.LegalPresenceFromDate))
                optionalTags.Append($@"<parameter key=""legalPresencePeriodFromDate"" value=""{requestModel.LegalPresenceFromDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.LegalPresenceToDate))
                optionalTags.Append($@"<parameter key=""legalPresencePeriodToDate"" value=""{requestModel.LegalPresenceToDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.NewCustomerLevel))
                optionalTags.Append($@"<parameter key=""newCustomerLevelSelect"" value=""{requestModel.NewCustomerLevel}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Membership))
                optionalTags.Append($@"<parameter key=""membership"" value=""select id from ConstantCategoryElement as ce where ce.code = '{requestModel.Membership}'"" type=""query""/>");

            if (requestModel.IsIntroductionLetter != null)
                optionalTags.Append($@"<parameter key=""isIntroductionLetter"" value=""{requestModel.IsIntroductionLetter}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.EstablishmentType))
                optionalTags.Append($@"<parameter key=""establishmentType"" value=""{requestModel.EstablishmentType}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.FinancialEstablishmentType))
                optionalTags.Append($@"<parameter key=""financialEstablishmentType"" value=""{requestModel.FinancialEstablishmentType}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.StockStatus))
                optionalTags.Append($@"<parameter key=""stockStatus"" value=""{requestModel.StockStatus}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Address))
                optionalTags.Append($@"<parameter key=""address"" value=""{requestModel.Address}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.YearlySalary))
                optionalTags.Append($@"<parameter key=""yearlySalary"" value=""{requestModel.YearlySalary}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ActivityLevelValue))
                optionalTags.Append($@"<parameter key=""activityLevelValue"" value=""{requestModel.ActivityLevelValue}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ActivityLevelSelect))
                optionalTags.Append($@"<parameter key=""activityLevelSelect"" value=""{requestModel.ActivityLevelSelect}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.CardNumber))
                optionalTags.Append($@"<parameter key=""cardNumber"" value=""{requestModel.CardNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.EndDate))
                optionalTags.Append($@"<parameter key=""endDate"" value=""{requestModel.EndDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.CardRegisterLocation))
                optionalTags.Append($@"<parameter key=""cardRegisterLocation"" value=""{requestModel.CardRegisterLocation}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Picture))
                optionalTags.Append($@"<parameter key=""picture"" value=""{requestModel.Picture}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Description))
                optionalTags.Append($@"<parameter key=""description"" value=""{requestModel.Description}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.RelatedCustomerNumber))
                optionalTags.Append($@"<parameter key=""relatedCustomerNumber"" value=""{requestModel.RelatedCustomerNumber}"" type=""constant""/>");
            
            if (!string.IsNullOrWhiteSpace(requestModel.LatinAddress))
                optionalTags.Append($@"<parameter key=""latinAddress"" value=""{requestModel.LatinAddress}"" type=""constant""/>");
           
            if (!string.IsNullOrWhiteSpace(requestModel.LatinName))
                optionalTags.Append($@"<parameter key=""latinName"" value=""{requestModel.LatinName}"" type=""constant""/>");

            return optionalTags.ToString();
        }
        #endregion
    }
}
