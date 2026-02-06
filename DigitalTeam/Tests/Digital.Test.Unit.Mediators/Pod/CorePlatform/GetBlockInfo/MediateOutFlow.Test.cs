using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.GetBlockInfo.Shared;
using Digital.Test.Unit.Mediators.PodDgt.Siagh.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Xunit;
using ResultData = Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResultModels.ResultData;

namespace Digital.Test.Unit.Mediators.PodDgt.Siagh
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Dgt.PodDgt.GetBlockInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_Successful(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticAndApiValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Result);
            Assert.Equal(actual.ResultData.ReferenceNumber, BaseResponseModelBuilder.ValidModel.ReferenceNumber);
            Assert.Equal(actual.ResultData.Ott, BaseResponseModelBuilder.ValidModel.Ott);
            Assert.Equal(actual.ResultData.Count, BaseResponseModelBuilder.ValidModel.Count);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModelNotFound), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_Successful_NotFound(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticAndApiValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Result);
            Assert.Equal(actual.ResultData.ReferenceNumber, BaseResponseModelBuilder.ValidModelNotFound.ReferenceNumber);
            Assert.Equal(actual.ResultData.Ott, BaseResponseModelBuilder.ValidModelNotFound.Ott);
            Assert.Equal(actual.ResultData.Count, BaseResponseModelBuilder.ValidModelNotFound.Count);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessful(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticAndApiValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Null(actual.ResultData.Result);
            Assert.Equal(actual.ResultData.ReferenceNumber, ResponseModelBuilder.ValidFailedModel.ReferenceNumber);
            Assert.Equal(actual.ResultData.Ott, ResponseModelBuilder.ValidFailedModel.Ott);
            Assert.Equal(actual.ResultData.Count, ResponseModelBuilder.ValidFailedModel.Count);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulNullResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticAndApiValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.Result);
        }

        private void SetStaticAndApiValues()
        {
            DispatcherMessage.StaticValues[ConstVariables.KeyGetBlockInfoDuplicateCodes] = $",";
        }
    }
}
