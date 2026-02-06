using Mediator.In.Core.UpdateRealCustomer.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.UpdateRealCustomer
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

        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list>
                                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/initialization"">
                                                <usecase pattern=""pattern/customer/update-real-customer-for-service.txt"" subsystem=""customer"" name=""update-real-customer-for-service"">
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

            if (!string.IsNullOrWhiteSpace(requestModel.RegisterZoneNumber))
                optionalTags.Append($@"<parameter key=""registerZoneNumber"" value=""{requestModel.RegisterZoneNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Title))
                optionalTags.Append($@"<parameter key=""title"" value=""{requestModel.Title}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Marriage))
                optionalTags.Append($@"<parameter key=""marriage"" value=""{requestModel.Marriage}"" type=""constant""/>");

            if (requestModel.GrowthOrder != null)
                optionalTags.Append($@"<parameter key=""growthOrder"" value=""{requestModel.GrowthOrder}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.RegisterLocation))
                optionalTags.Append($@"<parameter key=""registerLocation"" value=""{requestModel.RegisterLocation}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.CustomerGroup))
                optionalTags.Append($@"<parameter key=""customerGroup"" value=""{requestModel.CustomerGroup}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ResidentialStatus))
                optionalTags.Append($@"<parameter key=""residentialStatus"" value=""{requestModel.ResidentialStatus}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Religion))
                optionalTags.Append($@"<parameter key=""religion"" value=""{requestModel.Religion}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Education))
                optionalTags.Append($@"<parameter key=""education"" value=""{requestModel.Education}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Surname))
                optionalTags.Append($@"<parameter key=""surname"" value=""{requestModel.Surname}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ContactNumber))
                optionalTags.Append($@"<parameter key=""contactNumber"" value=""{requestModel.ContactNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.MobileNumber))
                optionalTags.Append($@"<parameter key=""cellPhoneNumber"" value=""{requestModel.MobileNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.EconomicalCode))
                optionalTags.Append($@"<parameter key=""economicalCode"" value=""{requestModel.EconomicalCode}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.MarriageDate))
                optionalTags.Append($@"<parameter key=""marriageDate"" value=""{requestModel.MarriageDate}"" type=""constant""/>");

            if (requestModel.IsPolitical != null)
                optionalTags.Append($@"<parameter key=""isPolitical"" value=""{requestModel.IsPolitical}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.LegalPresenceFromDate))
                optionalTags.Append($@"<parameter key=""legalPresencePeriodFromDate"" value=""{requestModel.LegalPresenceFromDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.LegalPresenceToDate))
                optionalTags.Append($@"<parameter key=""legalPresencePeriodToDate"" value=""{requestModel.LegalPresenceToDate}"" type=""constant""/>");

            if (requestModel.IsIntroductionLetter != null)
                optionalTags.Append($@"<parameter key=""isIntroductionLetter"" value=""{requestModel.IsIntroductionLetter}"" type=""constant""/>");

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

            if (!string.IsNullOrWhiteSpace(requestModel.IdentificationInfoNumber))
                optionalTags.Append($@"<parameter key=""identificationInfoNumber"" value=""{requestModel.IdentificationInfoNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.IssueDate))
                optionalTags.Append($@"<parameter key=""issueDate"" value=""{requestModel.IssueDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ToDate))
                optionalTags.Append($@"<parameter key=""toDate"" value=""{requestModel.ToDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.NewCustomerLevel))
                optionalTags.Append($@"<parameter key=""newCustomerLevelSelect"" value=""{requestModel.NewCustomerLevel}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.MemberShip))
                optionalTags.Append($@"<parameter key=""membership"" value=""select id from ConstantCategoryElement as ce where ce.code = '{requestModel.MemberShip}'"" type=""query""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.FirstNameLatin))
                optionalTags.Append($@"<parameter key=""firstNameLatin"" value=""{requestModel.FirstNameLatin}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.LastNameLatin))
                optionalTags.Append($@"<parameter key=""lastNameLatin"" value=""{requestModel.LastNameLatin}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.GrandFatherNameLatin))
                optionalTags.Append($@"<parameter key=""grandFatherNameLatin"" value=""{requestModel.GrandFatherNameLatin}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.FatherNameLatin))
                optionalTags.Append($@"<parameter key=""fatherNameLatin"" value=""{requestModel.FatherNameLatin}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.MotherNameLatin))
                optionalTags.Append($@"<parameter key=""motherNameLatin"" value=""{requestModel.MotherNameLatin}"" type=""constant""/>");

            return optionalTags.ToString();
        }
    }
}
