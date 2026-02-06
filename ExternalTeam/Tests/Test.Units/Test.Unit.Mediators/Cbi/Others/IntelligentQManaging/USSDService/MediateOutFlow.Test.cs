using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService.Builders.ResultModels;
using Test.Unit.Shared.Models;
using Xunit;
using Mediator.Ex.IntelligentQManaging.USSDService.Models;
using FluentAssertions;

namespace Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.IntelligentQManaging.USSDService.Mediator>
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
        public async Task MediateOutFlow_ValidSuccessResponse_SuccessResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;
            
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccess(BaseResponseModelBuilder.ValidModel);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);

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
            var expected = BaseResponseModelBuilder.FailedModel.Error;
            actual.Message.Should().BeEquivalentTo(expected);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}
