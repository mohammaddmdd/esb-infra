using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Chakad.ChallengeCode.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Shared;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Builders.RequestModelBuilder.Properties.Customer;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Builders.RequestModelBuilder.Properties.Organization;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode
{
    public class MediateInFlowTest:MediatorInitializer<Mediator.Ex.Chakad.ChallengeCode.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(TokenTypeInput.InvalidTheories), MemberType = typeof(TokenTypeInput))]
        public async Task MediateInFlow_GenerateInvalidTokenType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(RequestTypeInput.InvalidTheories), MemberType = typeof(RequestTypeInput))]
        public async Task MediateInFlow_GenerateInvalidRequestType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(CustomerInput.InvalidTheories), MemberType = typeof(CustomerInput))]
        public async Task MediateInFlow_GenerateInvalidCustomer_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(OrganizationInput.ValidTheories), MemberType = typeof(OrganizationInput))]
        public async Task MediateInFlow_GenerateValidOrganization_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory]
        [MemberData(nameof(LegalStampInput.InvalidTheories), MemberType = typeof(LegalStampInput))]
        public async Task MediateInFlow_GenerateInvalidLegalStamp_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(BankCodeInput.InvalidTheories), MemberType = typeof(BankCodeInput))]
        public async Task MediateInFlow_GenerateInvalidBankCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(MobileNumberInput.InvalidTheories), MemberType = typeof(MobileNumberInput))]
        public async Task MediateInFlow_GenerateInvalidMobileNumber_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(SimlessIdentifierInput.InvalidTheories), MemberType = typeof(SimlessIdentifierInput))]
        public async Task MediateInFlow_GenerateInvalidSimlessIdentifier_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(SimlessIdentifierInput.ValidTheories), MemberType = typeof(SimlessIdentifierInput))]
        public async Task MediateInFlow_GenerateValidSimlessIdentifier_Sccess(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory]
        [MemberData(nameof(RequestDateTimeInput.InvalidTheories), MemberType = typeof(RequestDateTimeInput))]
        public async Task MediateInFlow_GenerateInvalidRequestDateTime_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(CustomerShahabIdInput.InvalidTheories), MemberType = typeof(CustomerShahabIdInput))]
        public async Task MediateInFlow_GenerateInvalidCustomerShahabIdInput_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(CustomerIdCodeInput.InvalidTheories), MemberType = typeof(CustomerIdCodeInput))]
        public async Task MediateInFlow_GenerateInvalidCustomerIdCodeInput_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(CustomerIdTypeInput.InvalidTheories), MemberType = typeof(CustomerIdTypeInput))]
        public async Task MediateInFlow_GenerateInvalidCustomerIdTypeInput_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(OrganizationShahabIdInput.InvalidTheories), MemberType = typeof(OrganizationShahabIdInput))]
        public async Task MediateInFlow_GenerateInvalidOrganizationShahabIdInput_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(OrganizationIdCodeInput.InvalidTheories), MemberType = typeof(OrganizationIdCodeInput))]
        public async Task MediateInFlow_GenerateInvalidOrganizationIdCodeInput_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(OrganizationIdTypeInput.InvalidTheories), MemberType = typeof(OrganizationIdTypeInput))]
        public async Task MediateInFlow_GenerateInvalidOrganizationIdTypeInput_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.RequestHeaders.Add("requestTraceId", new string[] { RandomGenerator.StringMaker.Get() });
            DispatcherMessage.SetExtraValue(ChallengeCodeConst.Payload, "HeaderCalculatorResult");
            DispatcherMessage.ApiOptions.Add(ChallengeCodeConst.ChakadCertificate, SystemSettings.RequestManagerOptions.MediatorOptions[ChallengeCodeConst.ChakadCertificate]);
            DispatcherMessage.ApiOptions.Add(ChallengeCodeConst.ChakadUserName, SystemSettings.RequestManagerOptions.MediatorOptions[ChallengeCodeConst.ChakadUserName]);
            DispatcherMessage.ApiOptions.Add(ChallengeCodeConst.ChakadPassword, SystemSettings.RequestManagerOptions.MediatorOptions[ChallengeCodeConst.ChakadPassword]);
        }

        private string GenerateAuth()
        {
            var auth = $"{DispatcherMessage.ApiOptions[ChallengeCodeConst.ChakadUserName]}:{DispatcherMessage.ApiOptions[ChallengeCodeConst.ChakadPassword]}";
            var authorization = $"{ChallengeCodeConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            return authorization;
        }

        private async Task GenerateValidTest(InputTest inputTest)
        {
            var inputRequest = $"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal(ChallengeCodeConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Contains(ChallengeCodeConst.Authorization, DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal(GenerateAuth(), DispatcherMessage.RequestHeaders.FirstOrDefault(a => a.Key == ChallengeCodeConst.Authorization).Value[0]);
            Assert.True(DispatcherMessage.IsSuccessStatusCode);
            Assert.Contains("requestTraceId", DispatcherMessage.RequestHeaders.Keys);            

            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expectedOutputRequest = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);
            Assert.Empty(compareResult);            
        }

        private async Task GenerateInvalidTest(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }

        #endregion
    }
}
