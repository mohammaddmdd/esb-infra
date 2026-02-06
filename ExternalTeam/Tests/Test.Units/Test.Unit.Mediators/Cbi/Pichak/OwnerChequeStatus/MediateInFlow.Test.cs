using Xunit;
using System;
using System.Text;
using System.Linq;
using Newtonsoft.Json;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Pichak.OwnerChequeStatus.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus.Builders.OutputModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Pichak.OwnerChequeStatus.Mediator>
    {
        #region PrivateFields

        private readonly RequestHeaderBuilder _requestHeaderBuilder;
        private readonly OutputDataModelBuilder _outputDataModelBuilder;
        #endregion       

        #region Constructor

        public MediateInFlowTest()
        {
            _requestHeaderBuilder = new RequestHeaderBuilder();
            _outputDataModelBuilder = new OutputDataModelBuilder();
        }

        #endregion            

        [Theory]
        [MemberData(nameof(SayadIdBuilder.InvalidModel), MemberType = typeof(SayadIdBuilder))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest)
        {
            try
            {
                _requestHeaderBuilder.BuildPichakHeaders(DispatcherMessage);
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(IdCodeBuilder.InvalidModel), MemberType = typeof(IdCodeBuilder))]
        public async Task MediateInFlow_GenerateInvalidIdCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                _requestHeaderBuilder.BuildPichakHeaders(DispatcherMessage);
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(IdTypeBuilder.InvalidModel), MemberType = typeof(IdTypeBuilder))]
        public async Task MediateInFlow_GenerateInvalidIdType_ThrowsException(InputTest inputTest)
        {
            try
            {
                _requestHeaderBuilder.BuildPichakHeaders(DispatcherMessage);
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Successful(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions["PichakBatchBouncedMaxCustomerCount"] = SystemSettings.RequestManagerOptions.MediatorOptions["PichakBatchBouncedMaxCustomerCount"];
            _requestHeaderBuilder.BuildPichakHeaders(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", RandomGenerator.StringMaker.Get(10));
            DispatcherMessage.ApiOptions["PichakUserName"] = SystemSettings.RequestManagerOptions.MediatorOptions["PichakUserName"];
            DispatcherMessage.ApiOptions["PichakPassword"] = SystemSettings.RequestManagerOptions.MediatorOptions["PichakPassword"];
            DispatcherMessage.ApiOptions["PichakCertificate"] = SystemSettings.RequestManagerOptions.MediatorOptions["PichakCertificate"];

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();

            var expectedRequestData = _outputDataModelBuilder.CreateSuccessful(BaseRequestModelBuilder.ValidModel);

            actual.Should().BeEquivalentTo(expectedRequestData);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("callerTerminalName"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("callerBranchCode"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("callerBranchUserName"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("customerAuthStatus"));
        }
    }
}
