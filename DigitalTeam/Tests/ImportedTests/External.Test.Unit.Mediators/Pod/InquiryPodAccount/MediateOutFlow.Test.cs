using Mediator.Ex.Pod.InquiryPodAccount.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.InquiryPodAccount.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;
using Mediator.Ex.Pod.InquiryPodAccount.Models.ResultModels;

namespace Test.Unit.Mediators.Pod.InquiryPodAccount
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Pod.InquiryPodAccount.Mediator>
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
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotEmpty(actual.ResultData.Ott);
            
        }


        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotEmpty(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Count);
        }
    }
}
