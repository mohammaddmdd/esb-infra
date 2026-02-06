using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Shared;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions
{
    public class MediateInFlow : MediatorInitializer<Mediator.Shaparak.Hub.ValidatePaymentConditions.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.ApiOptions.Add(ConstTest.UsernameConfig, "test");
            DispatcherMessage.ApiOptions.Add(ConstTest.PasswordConfig, "test");
        }

        #region InvalidScenarios

        [Theory]
        [MemberData(nameof(AccessAddressInput.InvalidData), MemberType = typeof(AccessAddressInput))]
        public async Task MediateInFlow_GenerateInvalidAccessAddress_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(ActionTypeInput.InvalidData), MemberType = typeof(ActionTypeInput))]
        public async Task MediateInFlow_GenerateInvalidActionType_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(AgentNationalIdInput.InvalidData), MemberType = typeof(AgentNationalIdInput))]
        public async Task MediateInFlow_GenerateInvalidAgentNationalId_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(AgentPersonTypeInput.InvalidData), MemberType = typeof(AgentPersonTypeInput))]
        public async Task MediateInFlow_GenerateInvalidAgentPersonType_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(AmountInput.InvalidData), MemberType = typeof(AmountInput))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(CellphoneNumberInput.InvalidData), MemberType = typeof(CellphoneNumberInput))]
        public async Task MediateInFlow_GenerateInvalidCellphoneNumber_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(IbanInput.InvalidData), MemberType = typeof(IbanInput))]
        public async Task MediateInFlow_GenerateInvalidIban_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(LocalizationInput.InvalidData), MemberType = typeof(LocalizationInput))]
        public async Task MediateInFlow_GenerateInvalidLocalization_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(MainNationalIdInput.InvalidData), MemberType = typeof(MainNationalIdInput))]
        public async Task MediateInFlow_GenerateInvalidMainNationalId_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(MainPersonTypeInput.InvalidData), MemberType = typeof(MainPersonTypeInput))]
        public async Task MediateInFlow_GenerateInvalidMainPersonType_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(PaymentInstrumentIdInput.InvalidData), MemberType = typeof(PaymentInstrumentIdInput))]
        public async Task MediateInFlow_GenerateInvalidPaymentInstrumentId_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(PaymentInstrumentTypeInput.InvalidData), MemberType = typeof(PaymentInstrumentTypeInput))]
        public async Task MediateInFlow_GenerateInvalidPaymentInstrumentType_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(SignersInput.InvalidData), MemberType = typeof(SignersInput))]
        public async Task MediateInFlow_GenerateInvalidSigners_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(SignerPersonTypeInput.InvalidData), MemberType = typeof(SignerPersonTypeInput))]
        public async Task MediateInFlow_GenerateInvalidSignerPersonType_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(SignerNationalIdInput.InvalidData), MemberType = typeof(SignerNationalIdInput))]
        public async Task MediateInFlow_GenerateInvalidSignerNationalId_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(TrackingNumberInput.InvalidData), MemberType = typeof(TrackingNumberInput))]
        public async Task MediateInFlow_GenerateInvalidTrackingNumber_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        #endregion

        #region ValidScenarios

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await AssertValidRequest(inputTest);
        
        [Theory, MemberData(nameof(AgentNationalIdInput.ValidData), MemberType = typeof(AgentNationalIdInput))]
        public async Task MediateInFlow_SuccessfulValidAgentNationalId_Successfull(InputTest inputTest) => await AssertValidRequest(inputTest);

        [Theory, MemberData(nameof(AgentPersonTypeInput.ValidData), MemberType = typeof(AgentPersonTypeInput))]
        public async Task MediateInFlow_SuccessfulValidAgentPersonType_Successfull(InputTest inputTest) => await AssertValidRequest(inputTest);

        [Theory, MemberData(nameof(PaymentInstrumentIdInput.ValidData), MemberType = typeof(PaymentInstrumentIdInput))]
        public async Task MediateInFlow_SuccessfulValidPaymentInstrumentId_Successfull(InputTest inputTest) => await AssertValidRequest(inputTest);
        
        #endregion

        #region PrivateMethods

        private async Task GenerateException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponseWithValue>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private async Task AssertValidRequest(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var auth = $"{DispatcherMessage.ApiOptions[ConstTest.UsernameConfig]}:{DispatcherMessage.ApiOptions[ConstTest.PasswordConfig]}";
            string expectedAuthBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "Authorization");
            Assert.Equal(expectedAuthBasic, DispatcherMessage.RequestHeaders.GetValueOrDefault("Authorization").First());

            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            var signers = input.Signers.Select(signer => SignerOutputRequestTest.Set(signer)).ToList();

            var expectedOutputRequest = OutputRequestTest.Set(input,signers);
            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);

            Assert.Empty(compareResult);
        }

        #endregion
    }
}
