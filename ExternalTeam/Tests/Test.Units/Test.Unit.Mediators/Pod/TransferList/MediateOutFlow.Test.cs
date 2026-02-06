using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.TransferList.Builders.ResponseModelBuilders;
using Mediator.Ex.Pod.TransferList.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Pod.TransferList
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Pod.TransferList.Mediator>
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

        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.TransferTransaction);
        }



        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_TimeOut_TimeOutResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = null;
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.RequestTimeout;
            DispatcherMessage.SetExtraValue("HasRetry", true);
            DispatcherMessage.SetExtraValue("RetryCount", 0);
            
            DispatcherMessage.ApiOptions.Add("AddTransactionOnDb", "false");
            DispatcherMessage.StaticValues.Add("RetryCount", "0");
            

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
           


            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            List<int> statusCodes = new List<int>();
            statusCodes.Add(804);
            Assert.False(actual.IsSuccess);
            Assert.Contains(actual.RsCode, statusCodes);
            
        }

    }
}
