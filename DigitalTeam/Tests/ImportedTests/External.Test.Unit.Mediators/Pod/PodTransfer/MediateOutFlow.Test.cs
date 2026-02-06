using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.PodTransfer.Builders.ResponseModelBuilder;
using Mediator.Ex.Pod.PodTransfer.Models.ResultModels;

namespace Test.Unit.Mediators.Pod.PodTransfer
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Pod.PodTransfer.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions["AddTransactionOnDb"] = "false";
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);

        }

        
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions.Add("AddTransactionOnDb", "false");
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            
            Assert.True(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.TransferTransaction);
        }





    }
}
