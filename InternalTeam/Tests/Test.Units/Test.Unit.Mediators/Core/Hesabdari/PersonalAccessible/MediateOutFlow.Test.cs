using FluentAssertions;
using Mediator.In.Core.PersonalAccessible.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible.Builders.ResultModelBuilder;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Core.PersonalAccessible.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidResponseModel;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expected = ResultDataModelBuilder.CreateSuccessfull(BaseResponseModelBuilder.ValidResponseModel);

            actual.ResultData.Should().BeEquivalentTo(expected.ResultData);
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InValidResponseModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponseInnerResult_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, inputTest.RsCode[0]);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullResponseSuccessResult), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_NullResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode[0], actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullResponseUnSuccessResult), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_NullResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody; 
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode[0], actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["PersonalAccessibleDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }
    }
}
