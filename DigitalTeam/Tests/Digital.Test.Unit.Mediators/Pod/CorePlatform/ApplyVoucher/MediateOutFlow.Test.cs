using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.ApplyVoucher.Models;
using Digital.Test.Unit.Mediators.Pod.Ipg.ApplyVoucher.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Shared.Generators;
using FluentAssertions;
using Digital.Test.Unit.Mediators.Pod.Ipg.ApplyVoucher.Builders.ResultModelBuilders;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.ApplyVoucher
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.ApplyVoucher.Mediator>
    {
        private readonly ResponseModelBuilder _responseModelBuilder;

        private readonly ResultDataModelBuilder _resultDataModelBuilder;

        public MediateOutFlow()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _resultDataModelBuilder = new ResultDataModelBuilder();
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();
            DispatcherMessage.StaticValues["DuplicateCodes"] = $"{RandomGenerator.IntegerMaker.Get(0, 10).ToString()},{RandomGenerator.IntegerMaker.Get(10, 20).ToString()}";
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotEmpty(actual.ResultData.Ott);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult()
        {
            var strResponse = @"";
            var createdResponse = _responseModelBuilder.ValidModel;
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = createdResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            DispatcherMessage.StaticValues["DuplicateCodes"] = $"{RandomGenerator.IntegerMaker.Get(0, 10).ToString()},{RandomGenerator.IntegerMaker.Get(10, 20).ToString()}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            var expectedResultData = _resultDataModelBuilder.CreateSuccess(createdResponse, Logger);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Invoice);
            Assert.NotNull(actual.ResultData.ReferenceNumber);
        }
    }
}
