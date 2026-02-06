using Xunit;
using System;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Mediator.Ex.In.Ahkam.AccountInquiry.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Models;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.In.Ahkam.AccountInquiry.Order.Mediator>
    {
        public MediateInFlow()
        {
            SetConfiguration();
        }

        [Theory]
        [MemberData(nameof(Organization.InvalidModel), MemberType = typeof(Organization))]
        public async Task MediateInFlow_GenerateInvalidOrganization_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var resultMessage = await RequestManager.GetThirdPartyResultMessages(AccountInquiryConsts.Ahkam, ((int)AhkamRscodeType.InvalidOrganization).ToString());
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(resultMessage.FaMessage, actual.Message);
                Assert.Equal((int)AhkamRscodeType.InvalidOrganization, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Theory]
        [MemberData(nameof(LetterNumber.InvalidModel), MemberType = typeof(LetterNumber))]
        public async Task MediateInFlow_GenerateInvalidLetterNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var mediatorException = (MediatorException)ex;
                var resultMessage = await RequestManager.GetThirdPartyResultMessages(AccountInquiryConsts.Ahkam, ((int)AhkamRscodeType.InvalidLetterNumber).ToString());
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);
                Assert.Equal((int)AhkamRscodeType.InvalidLetterNumber, ((MediatorException)ex).RsCode);
            }
        }
        [Theory]
        [MemberData(nameof(PersonType.InvalidModel), MemberType = typeof(PersonType))]
        public async Task MediateInFlow_GenerateInvalidPersonType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var mediatorException = (MediatorException)ex;
                var resultMessage = await RequestManager.GetThirdPartyResultMessages(AccountInquiryConsts.Ahkam, ((int)AhkamRscodeType.InvalidPersonType).ToString());
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);
                Assert.Equal((int)AhkamRscodeType.InvalidPersonType, ((MediatorException)ex).RsCode);
            }
        }
        [Theory]
        [MemberData(nameof(IsReal.InvalidModel), MemberType = typeof(IsReal))]
        public async Task MediateInFlow_GenerateInvalidIsReal_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var mediatorException = (MediatorException)ex;
                var resultMessage = await RequestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidRequestType);
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);
                Assert.Equal((int)AhkamRscodeType.UnknownError, ((MediatorException)ex).RsCode);
            }
        }
        [Theory]
        [MemberData(nameof(AccountNumber.InvalidModel), MemberType = typeof(AccountNumber))]
        public async Task MediateInFlow_GenerateInvalidAccountNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var mediatorException = (MediatorException)ex;
                var resultMessage = await RequestManager.GetThirdPartyResultMessages(AccountInquiryConsts.Ahkam, ((int)AhkamRscodeType.TheShebaNumberIsInvalid).ToString());
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);
                Assert.Equal((int)AhkamRscodeType.TheShebaNumberIsInvalid, ((MediatorException)ex).RsCode);
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateNullEdghamBankCodes_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.ApiOptions.Remove(AccountInquiryConsts.EdghamBankCodes);
                DispatcherMessage.ApiOptions[AccountInquiryConsts.BankId] = "05";
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var mediatorException = (MediatorException)ex;
                var resultMessage = await RequestManager.GetThirdPartyResultMessages(AccountInquiryConsts.Ahkam, ((int)AhkamRscodeType.TheAccountDoesNotExist).ToString());
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);
                Assert.Equal((int)AhkamRscodeType.TheAccountDoesNotExist, ((MediatorException)ex).RsCode);
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputReq = inputTest.RequestBody.JsonDeserialize<InputRequestModel>();
            var expectedValue = InternalInputRequest.Create(inputReq);

            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(expectedValue.PersonType, DispatcherMessage.GetExtraValue<string>($"{AccountInquiryConsts.PersonType}"));
            Assert.Equal($"{AccountInquiryConsts.IR}{expectedValue.AccountNumber}", DispatcherMessage.GetExtraValue<string>($"{AccountInquiryConsts.DepositNumberOrIBAN}"));
            Assert.Equal(AccountInquiryConsts.JsonContentType, DispatcherMessage.ContentType);
        }

        private void SetConfiguration()
        {
            DispatcherMessage.StaticValues.Add(AccountInquiryConsts.AhkamOrganizations, "1,2,3");
            DispatcherMessage.ApiOptions.Add(AccountInquiryConsts.EdghamBankCodes, "KOWSAR");
            DispatcherMessage.ApiOptions.Add(AccountInquiryConsts.BankId, "057");
        }
    }
}
