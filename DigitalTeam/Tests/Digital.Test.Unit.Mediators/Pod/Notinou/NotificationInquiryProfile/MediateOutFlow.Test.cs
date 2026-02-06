using FluentAssertions;
using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.ResultModelBuilder;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Mediator>
    {
        #region Fields

        private readonly ResultDataModelBuilder _resultDataModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {
            _resultDataModelBuilder = new ResultDataModelBuilder();
        }

        #endregion

        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["NotificationInquiryProfileDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.RecordNotFoundGeneral), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.EndpointServiceDown), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_EndpointServiceDown(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = ResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccessful(ResponseModelBuilder.ValidModel);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullContentModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullContentResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            
            Assert.Equal(RsCodeResource.RecordNotFoundGeneral.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulNullResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
        
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }
    }
}
