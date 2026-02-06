using Mediator.Ex.Pod.PodUploadFile.Models;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Tilin.PodUploadFile.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Tilin.PodUploadFile
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Pod.PodUploadFile.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.Reference);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultDataSuccess>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotNull(actual.ResultData.Owner);
            Assert.NotNull(actual.ResultData.Uploader);
            Assert.NotNull(actual.ResultData.Hash);
        }
    }
}
