using FluentAssertions;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Builders.ResponseModelBuilders;
using Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Models;
using Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Core.ExtendApprovedLoanFile.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessWrongUsernameOrPasswordModel;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.WrongUsernameOrPassword.ToSafeInt());
            var expected = ResultTest.Create(message);

            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, expected.Message);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = ResponseModelBuilder.SuccessModel;
            else
                DispatcherMessage.EndPointResponse = response;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expected = ResultTest.Create(successMessage);
           
            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expected.Message);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ValidNullObjectResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expected = ResultTest.Create(successMessage);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expected.Message);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullUnSuccsessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ValidNullUnSuccsessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.UnknownError.ToSafeInt());
            var expected = ResultTest.Create(successMessage);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expected.Message);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponseWithOtherValues_SuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.ValidWithOtherValuesModel;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expected = ResultTest.Create(successMessage);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expected.Message);
        }

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = RandomGenerator.StringMaker.GetNumeric(3);
        }
    }
}
