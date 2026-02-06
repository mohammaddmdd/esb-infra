using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequest.Builders.ResponseModelBuilder;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Newtonsoft.Json;
using Mediator.Ex.Safteh.DeleteRequest.Models;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequest.Builders.ResultModels;
using FluentAssertions;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequest
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Safteh.DeleteRequest.Mediator>
    {
        #region PrivateFields         
        private readonly ResultDataModelBuilder _resultDataModelBuilder;
        #endregion

        #region Constructors
        public MediateOutFlowTest()
        {
            _resultDataModelBuilder = new ResultDataModelBuilder();
        }
        #endregion

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccesResponse_SuccessResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
            var expectedResult = _resultDataModelBuilder.CreateSuccess(BaseResponseModelBuilder.ValidModel);
            actual.Should().BeEquivalentTo(expectedResult);

            Assert.True(actual.IsSuccess);
            Assert.Contains(actual.RsCode,inputTest.RsCode);            
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringSuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidStringSuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnSuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponse_NullResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
        
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.StringUnSuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidStringResponse_NullResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}
