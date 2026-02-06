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
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Safteh.EndorsementFinalize.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.EndorsementFinalize.Mediator>
    {
        public MediateInFlowTest()
        {
            GenerateApiOptions();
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
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("clientInfo"));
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
