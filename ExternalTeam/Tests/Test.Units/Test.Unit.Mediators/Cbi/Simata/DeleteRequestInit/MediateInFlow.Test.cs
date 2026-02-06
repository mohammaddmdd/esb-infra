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
using Mediator.Ex.Safteh.DeleteRequest.Init.Models;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequestInit.Shares;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequestInit.Models;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequestInit.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequestInit.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequestInit
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.DeleteRequest.Init.Mediator>
    {
        [Theory]
        [MemberData(nameof(RequestIdInput.InvalidModel), MemberType = typeof(RequestIdInput))]
        public async Task MediateInFlow_GenerateInvalidRequestId_ThrowException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(SignedPdfInput.InvalidModels), MemberType = typeof(SignedPdfInput))]
        public async Task MediateInFlow_GenerateInvalidSignedPdf_ThrowException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(OperationTypeInput.InvalidModel), MemberType = typeof(OperationTypeInput))]
        public async Task MediateInFlow_GenerateInvalidClientInfo_ThrowException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(DataToBeDisplayedInput.ValidModel), MemberType = typeof(DataToBeDisplayedInput))]
        public async Task MediateInFlow_GenerateValidModelWithDataToBeDisplayedEmpty_CreateTrueData(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;
            var displayData = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues.Add(MediatorConstTest.SsoDisplayData, displayData);
            var outputRequestExpected = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>(), displayData);
            DispatcherMessage.BodyBytes = inputRequest.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            var outputRequestActual = DispatcherMessage.GetExtraValue<string>($"{MediatorConstTest.Request}-{MediatorConstTest.BankSignMediator}")?.JsonDeserialize<OutputRequest>();
            var response = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.True(!response.Any());
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_CreateTrueData(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            var displayData = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues.Add(MediatorConstTest.SsoDisplayData, displayData);
            var outputRequestExpected = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>(), displayData);
            DispatcherMessage.BodyBytes = inputRequest.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            var outputRequestActual = DispatcherMessage.GetExtraValue<string>($"{MediatorConstTest.Request}-{MediatorConstTest.BankSignMediator}")?.JsonDeserialize<OutputRequest>();
            var response = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.True(!response.Any());
        }

        #region PRIVATE METHODS
        private async Task GenerateInvalidTest(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                foreach (var path in inputTest.ExtraData)
                {
                    if (!string.IsNullOrEmpty(path.ToString()))
                        Assert.Contains(path.ToString(), actual.ErrorList.Select(x => x.ParamPath));
                }
            }
        }
        #endregion
    }
}