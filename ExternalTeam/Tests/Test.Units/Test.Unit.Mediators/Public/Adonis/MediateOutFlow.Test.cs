using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Public.Adonis.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using FluentAssertions;

namespace Test.Unit.Mediators.Public.Adonis
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Adonis.InsertUpdateTerminal.Mediator>
    {        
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
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
            
            Assert.True(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnSuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponse_NullResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
            
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}
