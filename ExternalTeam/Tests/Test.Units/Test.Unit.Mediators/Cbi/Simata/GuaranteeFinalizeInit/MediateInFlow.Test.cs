using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Safteh.GuaranteeFinalize.Init.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeInit.Models;
using Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeInit.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeInit.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeInit
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.GuaranteeFinalize.Init.Mediator>
    {
        public MediateInFlowTest()
        {
            GenerateStaticValues();
        }

        #region INVALID INPUTS

        [Theory]
        [MemberData(nameof(RequestIdInput.InvalidModels), MemberType = typeof(RequestIdInput))]
        public async Task MediateInFlow_GenerateInvalidRequestIdInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(SignedPdfInput.InvalidModels), MemberType = typeof(SignedPdfInput))]
        public async Task MediateInFlow_GenerateInvalidSignedPdfInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientInfoInput.InvalidModels), MemberType = typeof(ClientInfoInput))]
        public async Task MediateInFlow_GenerateInvalidClientInfoInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        #endregion

        #region VALID INPUTS

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(DataToBeDisplayedInput.ValidModels), MemberType = typeof(DataToBeDisplayedInput))]
        public async Task MediateInFlow_GenerateValidDataToBeDisplayed_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);
        

        #endregion

        #region PRIVATE METHODS

        private void GenerateStaticValues()
        {
            DispatcherMessage.StaticValues.Add("Ex-SsoBankSign-DisplayData", RandomGenerator.StringMaker.Get());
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

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);

            var actualInput = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            if (string.IsNullOrWhiteSpace(actualInput.DataToBeDisplayed) && DispatcherMessage.StaticValues.TryGetValue("Ex-SsoBankSign-DisplayData", out var ssoDisplayData))
                actualInput.DataToBeDisplayed = ssoDisplayData;

            var actualOutputRequest = DispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.EX.SSO.BANKSIGN").JsonDeserialize<OutputRequest>();
            var expectedOutputRequest = OutputRequestTest.Set(actualInput);
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);
            Assert.Empty(compareResult);
        }

        #endregion
    }
}
