using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Pod.Notinou.NotificationUpdateProfile.Builders.ResponseModelBuilder;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Newtonsoft.Json;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.Notinou.NotificationUpdateProfile
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.StaticValues["KeyPodNotinouDuplicateCodes"] = $"{RandomGenerator.StringMaker.GetNumeric(2)},{RandomGenerator.StringMaker.GetNumeric(2)}";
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
            DispatcherMessage.StaticValues["KeyPodNotinouDuplicateCodes"] = $"{RandomGenerator.StringMaker.GetNumeric(3)},{RandomGenerator.StringMaker.GetNumeric(3)}";
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.True(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Null(actual.ErrorList);
            Assert.Null(actual.ResultData);
        }
    }
}
