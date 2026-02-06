using System;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Simata.Guarantee.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Cbi.Simata.Guarantee.Builders.RequestModelBuilder;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;
using System.Linq;
using Test.Unit.Mediators.Cbi.Simata.Guarantee.Models;
using Test.Unit.Shared.Helpers;
using Mediator.Ex.Safteh.Guarantee.Models;

namespace Test.Unit.Mediators.Cbi.Simata.Guarantee
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.Guarantee.Mediator>
    {
        public MediateInFlowTest()
        {
            GenerateApiOptions();
        }

        #region INVALID INPUTS

        [Theory]
        [MemberData(nameof(ClientInfoInput.InvalidTheories), MemberType = typeof(ClientInfoInput))]
        public async Task MediateInFlow_GenerateInvalidClientInfoInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(GuaranteeAccountNumberInput.InvalidTheories), MemberType = typeof(GuaranteeAccountNumberInput))]
        public async Task MediateInFlow_GenerateInvalidGuaranteeAccountNumberInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);
        [Theory]
        [MemberData(nameof(GuaranteeAddressInput.InvalidTheories), MemberType = typeof(GuaranteeAddressInput))]
        public async Task MediateInFlow_GenerateInvalidGuaranteeAddressInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(GuaranteeCellphoneInput.InvalidTheories), MemberType = typeof(GuaranteeCellphoneInput))]
        public async Task MediateInFlow_GenerateInvalidGuaranteeCellphoneInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(GuaranteeFullNameInput.InvalidTheories), MemberType = typeof(GuaranteeFullNameInput))]
        public async Task MediateInFlow_GenerateInvalidGuaranteeFullNameInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(GuaranteeNNInput.InvalidTheories), MemberType = typeof(GuaranteeNNInput))]
        public async Task MediateInFlow_GenerateInvalidGuaranteeNNInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(GuaranteeTypeInput.InvalidTheories), MemberType = typeof(GuaranteeTypeInput))]
        public async Task MediateInFlow_GenerateInvalidGuaranteeTypeInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(NationalNumberInput.InvalidTheories), MemberType = typeof(NationalNumberInput))]
        public async Task MediateInFlow_GenerateInvalidNationalNumberInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(PromissoryIdInput.InvalidTheories), MemberType = typeof(PromissoryIdInput))]
        public async Task MediateInFlow_GenerateInvalidPromissoryIdInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        #endregion

        #region VALID INPUTS

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(GuaranteeSanaCodeInput.ValidTheories), MemberType = typeof(GuaranteeSanaCodeInput))]
        public async Task MediateInFlow_GenerateValidModelWithOptionalGuaranteeSana_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(DescriptionInput.ValidTheories), MemberType = typeof(DescriptionInput))]
        public async Task MediateInFlow_GenerateValidModelWithOptionalDescriptionInput_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);

        #endregion

        #region PRIVATE METHODS

        private void GenerateApiOptions()
        {
            DispatcherMessage.ApiOptions.Add("SaftehTerminalId", RandomGenerator.StringMaker.Get());
            DispatcherMessage.SetExtraValue("SaftehToken", RandomGenerator.StringMaker.Get());
        }
        private async Task GenerateUnsuccess(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {

                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponseWithValue>();
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private async Task GenerateSuccess(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.RequestHeaders["terminalId"].FirstOrDefault(), DispatcherMessage.ApiOptions["SaftehTerminalId"]);
            Assert.Equal(DispatcherMessage.RequestHeaders["token"].FirstOrDefault(), DispatcherMessage.GetExtraValue<string>("SaftehToken"));
            Assert.Equal(DispatcherMessage.RequestHeaders["clientInfo"].FirstOrDefault(), inputTest.RequestBody.JsonDeserialize<InputRequestTest>().ClientInfo);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);

            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expectedOutputRequest = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);
            Assert.Empty(compareResult);
        }

        #endregion
    }
}
