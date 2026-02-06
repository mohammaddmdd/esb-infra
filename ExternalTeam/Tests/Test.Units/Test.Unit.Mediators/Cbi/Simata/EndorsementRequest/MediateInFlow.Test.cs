using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Safteh.EndorsementRequest.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementRequest
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.EndorsementRequest.Mediator>
    {
        public MediateInFlowTest()
        {
            GenerateApiOptions();
        }

        #region INVALID INPUTS
       
        [Theory]
        [MemberData(nameof(IssuerNNInput.InvalidTheories), MemberType = typeof(IssuerNNInput))]
        public async Task MediateInFlow_GenerateInvalidIssuerNNInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);
        
        [Theory]
        [MemberData(nameof(IssuerCellphoneInput.InvalidTheories), MemberType = typeof(IssuerCellphoneInput))]
        public async Task MediateInFlow_GenerateInvalidIssuerCellphoneInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(IssuerAccountNumberInput.InvalidTheories), MemberType = typeof(IssuerAccountNumberInput))]
        public async Task MediateInFlow_GenerateInvalidIssuerAccountNumberInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(IssuerAddressInput.InvalidTheories), MemberType = typeof(IssuerAddressInput))]
        public async Task MediateInFlow_GenerateInvalidIssuerAddressInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(RecipientTypeInput.InvalidTheories), MemberType = typeof(RecipientTypeInput))]
        public async Task MediateInFlow_GenerateInvalidRecipientTypeInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(RecipientNNInput.InvalidTheories), MemberType = typeof(RecipientNNInput))]
        public async Task MediateInFlow_GenerateInvalidRecipientNNInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(RecipientCellphoneInput.InvalidTheories), MemberType = typeof(RecipientCellphoneInput))]
        public async Task MediateInFlow_GenerateInvalidRecipientCellphoneInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(RecipientFullNameInput.InvalidTheories), MemberType = typeof(RecipientFullNameInput))]
        public async Task MediateInFlow_GenerateInvalidRecipientFullNameInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(RecipientAddressInput.InvalidTheories), MemberType = typeof(RecipientAddressInput))]
        public async Task MediateInFlow_GenerateInvalidRecipientAddressInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(PromissoryIdInput.InvalidTheories), MemberType = typeof(PromissoryIdInput))]
        public async Task MediateInFlow_GenerateInvalidPromissoryIdInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientInfoInput.InvalidTheories), MemberType = typeof(ClientInfoInput))]
        public async Task MediateInFlow_GenerateInvalidClientInfoInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        #endregion

        #region VALID INPUTS

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(IssuerSanaCodeInput.ValidTheories), MemberType = typeof(IssuerSanaCodeInput))]
        public async Task MediateInFlow_GenerateValidModelIssuerSanaCode_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(RecipientSanaCodeInput.ValidTheories), MemberType = typeof(RecipientSanaCodeInput))]
        public async Task MediateInFlow_GenerateValidModelRecipientSanaCodeInput_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(DescriptionInput.ValidTheories), MemberType = typeof(DescriptionInput))]
        public async Task MediateInFlow_GenerateValidModelDescriptionInput_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);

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
            var expectedOutputRequest = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);
            Assert.Empty(compareResult);
        }

        #endregion
    }
}
