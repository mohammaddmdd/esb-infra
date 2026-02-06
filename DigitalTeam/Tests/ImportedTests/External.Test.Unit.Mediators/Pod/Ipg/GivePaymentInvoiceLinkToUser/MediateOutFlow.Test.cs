using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Models;
using Test.Unit.Mediators.Pod.Ipg.GivePaymentInvoiceLinkToUser.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Generators;
using FluentAssertions;
using Test.Unit.Mediators.Pod.Ipg.GivePaymentInvoiceLinkToUser.Builders.ResultModelBuilders;

namespace Test.Unit.Mediators.Pod.Ipg.GivePaymentInvoiceLinkToUser
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Mediator>
    {

        private readonly ResultModelBuilder _resultModelBuilder;
        public MediateOutFlow()
        {
            _resultModelBuilder = new ResultModelBuilder();
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.StaticValues["DuplicateCodes"] = $"{RandomGenerator.IntegerMaker.Get(0, 10).ToString()},{RandomGenerator.IntegerMaker.Get(10, 20).ToString()}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetExtraVlues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult_WithInputString()
        {
            var strResponse = @"";
            var createdReponse = BaseResponseModelBuilder.ValidSuccessModel;
            if (string.IsNullOrEmpty(strResponse))
            {
                DispatcherMessage.EndPointResponse = createdReponse.ToJson();
            }
            else
                DispatcherMessage.EndPointResponse = strResponse;
            SetExtraVlues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccessfulResult(createdReponse);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }
        private void SetExtraVlues()
        {
            DispatcherMessage.StaticValues["DuplicateCodes"] = $"{RandomGenerator.IntegerMaker.Get(0, 10).ToString()},{RandomGenerator.IntegerMaker.Get(10, 20).ToString()}";
        }
    }
}
