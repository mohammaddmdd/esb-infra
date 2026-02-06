using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Newtonsoft.Json;
using Test.Unit.Shared.Helpers;
using System.Linq;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.ResponseModelBuilder;
using Mediator.Post.GetAddessByPostCodeVer02.Models;

namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Post.GetAddessByPostCodeVer02.Mediator>
    {
        public MediateOutFlow()
        {
            DispatcherMessage.ApiOptions.Add("Ex-GetAddessByPostCodeVer02-RedisExpireTime", RandomGenerator.DoubleMaker.Get().ToString());
        }

        [Fact]
        public async Task MediateOutFlow_PostSuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.SuccessResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var successMessage = await RequestManager.GetResultMessageByRsCode(1);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var expected = ResultTest.Set(successMessage, BaseResponseModelBuilder.SuccessResponse.Data).ToJson().ToJobject();

            Assert.Equal(expected.GetJsonPropValue("RsCode"), actual.GetJsonPropValue("RsCode"));
            Assert.Equal(expected.GetJsonPropValue("IsSuccess"), actual.GetJsonPropValue("IsSuccess"));
            Assert.Equal(expected.GetJsonPropValue("Message"), actual.GetJsonPropValue("Message"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].ClientRowID"), actual.GetJsonPropValue("ResultData[0].ClientRowID"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Postcode"), actual.GetJsonPropValue("ResultData[0].Postcode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Succ"), actual.GetJsonPropValue("ResultData[0].Succ"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Errors"), actual.GetJsonPropValue("ResultData[0].Errors"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.TraceID"), actual.GetJsonPropValue("ResultData[0].Result.TraceID"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.ErrorCode"), actual.GetJsonPropValue("ResultData[0].Result.ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Province"), actual.GetJsonPropValue("ResultData[0].Result.Province"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.TownShip"), actual.GetJsonPropValue("ResultData[0].Result.TownShip"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Zone"), actual.GetJsonPropValue("ResultData[0].Result.Zone"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Village"), actual.GetJsonPropValue("ResultData[0].Result.Village"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.LocalityType"), actual.GetJsonPropValue("ResultData[0].Result.LocalityType"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.LocalityName"), actual.GetJsonPropValue("ResultData[0].Result.LocalityName"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.LocalityCode"), actual.GetJsonPropValue("ResultData[0].Result.LocalityCode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.SubLocality"), actual.GetJsonPropValue("ResultData[0].Result.SubLocality"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Street"), actual.GetJsonPropValue("ResultData[0].Result.Street"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Street2"), actual.GetJsonPropValue("ResultData[0].Result.Street2"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.HouseNumber"), actual.GetJsonPropValue("ResultData[0].Result.HouseNumber"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Floor"), actual.GetJsonPropValue("ResultData[0].Result.Floor"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.SideFloor"), actual.GetJsonPropValue("ResultData[0].Result.SideFloor"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Description"), actual.GetJsonPropValue("ResultData[0].Result.Description"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.PostCode"), actual.GetJsonPropValue("ResultData[0].Result.PostCode"));
        }

        [Fact]
        public async Task MediateOutFlow_PostFailedResponseModel_UnsuccessResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.FailedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var failedMessage = await RequestManager.GetThirdPartyResultMessages("Post", BaseResponseModelBuilder.FailedResponse.ResCode.ToString());
            failedMessage.FaMessage = BaseResponseModelBuilder.FailedResponse.ResMsg;
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var expected = ResultTest.Set(failedMessage, BaseResponseModelBuilder.FailedResponse.Data).ToJson().ToJobject();

            Assert.Equal(expected.GetJsonPropValue("RsCode"), actual.GetJsonPropValue("RsCode"));
            Assert.Equal(expected.GetJsonPropValue("IsSuccess"), actual.GetJsonPropValue("IsSuccess"));
            Assert.Equal(expected.GetJsonPropValue("Message"), actual.GetJsonPropValue("Message"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].ClientRowID"), actual.GetJsonPropValue("ResultData[0].ClientRowID"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Postcode"), actual.GetJsonPropValue("ResultData[0].Postcode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Succ"), actual.GetJsonPropValue("ResultData[0].Succ"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result"), actual.GetJsonPropValue("ResultData[0].Result"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Errors[0].ErrorCode"), actual.GetJsonPropValue("ResultData[0].Errors[0].ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Errors[0].ErrorMessage"), actual.GetJsonPropValue("ResultData[0].Errors[0].ErrorMessage"));
        }

        [Fact]
        public async Task MediateOutFlow_PostTwoSuccessOneFailedResponseModel_UnsuccessResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.TwoSuccessOneFailedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var successMessage = await RequestManager.GetResultMessageByRsCode(1);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var expected = ResultTest.Set(successMessage, BaseResponseModelBuilder.TwoSuccessOneFailedResponse.Data).ToJson().ToJobject();

            Assert.Equal(expected.GetJsonPropValue("RsCode"), actual.GetJsonPropValue("RsCode"));
            Assert.Equal(expected.GetJsonPropValue("IsSuccess"), actual.GetJsonPropValue("IsSuccess"));
            Assert.Equal(expected.GetJsonPropValue("Message"), actual.GetJsonPropValue("Message"));

            for (int i = 0; i < 2; i++)
            {
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].ClientRowID"), actual.GetJsonPropValue($"ResultData[{i}].ClientRowID"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Postcode"), actual.GetJsonPropValue($"ResultData[{i}].Postcode"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Succ"), actual.GetJsonPropValue($"ResultData[{i}].Succ"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Errors"), actual.GetJsonPropValue($"ResultData[{i}].Errors"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.TraceID"), actual.GetJsonPropValue($"ResultData[{i}].Result.TraceID"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.ErrorCode"), actual.GetJsonPropValue($"ResultData[{i}].Result.ErrorCode"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Province"), actual.GetJsonPropValue($"ResultData[{i}].Result.Province"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.TownShip"), actual.GetJsonPropValue($"ResultData[{i}].Result.TownShip"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Zone"), actual.GetJsonPropValue($"ResultData[{i}].Result.Zone"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Village"), actual.GetJsonPropValue($"ResultData[{i}].Result.Village"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.LocalityType"), actual.GetJsonPropValue($"ResultData[{i}].Result.LocalityType"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.LocalityName"), actual.GetJsonPropValue($"ResultData[{i}].Result.LocalityName"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.LocalityCode"), actual.GetJsonPropValue($"ResultData[{i}].Result.LocalityCode"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.SubLocality"), actual.GetJsonPropValue($"ResultData[{i}].Result.SubLocality"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Street"), actual.GetJsonPropValue($"ResultData[{i}].Result.Street"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Street2"), actual.GetJsonPropValue($"ResultData[{i}].Result.Street2"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.HouseNumber"), actual.GetJsonPropValue($"ResultData[{i}].Result.HouseNumber"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Floor"), actual.GetJsonPropValue($"ResultData[{i}].Result.Floor"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.SideFloor"), actual.GetJsonPropValue($"ResultData[{i}].Result.SideFloor"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Description"), actual.GetJsonPropValue($"ResultData[{i}].Result.Description"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.PostCode"), actual.GetJsonPropValue($"ResultData[{i}].Result.PostCode"));
            }

            Assert.Equal(expected.GetJsonPropValue("ResultData[2].ClientRowID"), actual.GetJsonPropValue("ResultData[2].ClientRowID"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[2].Postcode"), actual.GetJsonPropValue("ResultData[2].Postcode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[2].Succ"), actual.GetJsonPropValue("ResultData[2].Succ"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[2].Result"), actual.GetJsonPropValue("ResultData[2].Result"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[2].Errors[0].ErrorCode"), actual.GetJsonPropValue("ResultData[2].Errors[0].ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[2].Errors[0].ErrorMessage"), actual.GetJsonPropValue("ResultData[2].Errors[0].ErrorMessage"));
        }

        [Fact]
        public async Task MediateOutFlow_PostTwoSuccessResponseModel_UnsuccessResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.TwoSuccessResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var successMessage = await RequestManager.GetResultMessageByRsCode(1);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var expected = ResultTest.Set(successMessage, BaseResponseModelBuilder.TwoSuccessResponse.Data).ToJson().ToJobject();

            Assert.Equal(expected.GetJsonPropValue("RsCode"), actual.GetJsonPropValue("RsCode"));
            Assert.Equal(expected.GetJsonPropValue("IsSuccess"), actual.GetJsonPropValue("IsSuccess"));
            Assert.Equal(expected.GetJsonPropValue("Message"), actual.GetJsonPropValue("Message"));

            for (int i = 0; i < 2; i++)
            {
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].ClientRowID"), actual.GetJsonPropValue($"ResultData[{i}].ClientRowID"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Postcode"), actual.GetJsonPropValue($"ResultData[{i}].Postcode"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Succ"), actual.GetJsonPropValue($"ResultData[{i}].Succ"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Errors"), actual.GetJsonPropValue($"ResultData[{i}].Errors"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.TraceID"), actual.GetJsonPropValue($"ResultData[{i}].Result.TraceID"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.ErrorCode"), actual.GetJsonPropValue($"ResultData[{i}].Result.ErrorCode"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Province"), actual.GetJsonPropValue($"ResultData[{i}].Result.Province"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.TownShip"), actual.GetJsonPropValue($"ResultData[{i}].Result.TownShip"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Zone"), actual.GetJsonPropValue($"ResultData[{i}].Result.Zone"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Village"), actual.GetJsonPropValue($"ResultData[{i}].Result.Village"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.LocalityType"), actual.GetJsonPropValue($"ResultData[{i}].Result.LocalityType"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.LocalityName"), actual.GetJsonPropValue($"ResultData[{i}].Result.LocalityName"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.LocalityCode"), actual.GetJsonPropValue($"ResultData[{i}].Result.LocalityCode"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.SubLocality"), actual.GetJsonPropValue($"ResultData[{i}].Result.SubLocality"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Street"), actual.GetJsonPropValue($"ResultData[{i}].Result.Street"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Street2"), actual.GetJsonPropValue($"ResultData[{i}].Result.Street2"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.HouseNumber"), actual.GetJsonPropValue($"ResultData[{i}].Result.HouseNumber"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Floor"), actual.GetJsonPropValue($"ResultData[{i}].Result.Floor"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.SideFloor"), actual.GetJsonPropValue($"ResultData[{i}].Result.SideFloor"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.Description"), actual.GetJsonPropValue($"ResultData[{i}].Result.Description"));
                Assert.Equal(expected.GetJsonPropValue($"ResultData[{i}].Result.PostCode"), actual.GetJsonPropValue($"ResultData[{i}].Result.PostCode"));
            }
        }

        [Fact]
        public async Task MediateOutFlow_PostOneSuccessOneFailedResponseModel_UnsuccessResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.OneSuccessOneFailedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var successMessage = await RequestManager.GetResultMessageByRsCode(1);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var expected = ResultTest.Set(successMessage, BaseResponseModelBuilder.OneSuccessOneFailedResponse.Data).ToJson().ToJobject();

            Assert.Equal(expected.GetJsonPropValue("RsCode"), actual.GetJsonPropValue("RsCode"));
            Assert.Equal(expected.GetJsonPropValue("IsSuccess"), actual.GetJsonPropValue("IsSuccess"));
            Assert.Equal(expected.GetJsonPropValue("Message"), actual.GetJsonPropValue("Message"));

            Assert.Equal(expected.GetJsonPropValue("ResultData[0].ClientRowID"), actual.GetJsonPropValue("ResultData[0].ClientRowID"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Postcode"), actual.GetJsonPropValue("ResultData[0].Postcode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Succ"), actual.GetJsonPropValue("ResultData[0].Succ"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Errors"), actual.GetJsonPropValue("ResultData[0].Errors"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.TraceID"), actual.GetJsonPropValue("ResultData[0].Result.TraceID"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.ErrorCode"), actual.GetJsonPropValue("ResultData[0].Result.ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Province"), actual.GetJsonPropValue("ResultData[0].Result.Province"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.TownShip"), actual.GetJsonPropValue("ResultData[0].Result.TownShip"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Zone"), actual.GetJsonPropValue("ResultData[0].Result.Zone"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Village"), actual.GetJsonPropValue("ResultData[0].Result.Village"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.LocalityType"), actual.GetJsonPropValue("ResultData[0].Result.LocalityType"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.LocalityName"), actual.GetJsonPropValue("ResultData[0].Result.LocalityName"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.LocalityCode"), actual.GetJsonPropValue("ResultData[0].Result.LocalityCode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.SubLocality"), actual.GetJsonPropValue("ResultData[0].Result.SubLocality"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Street"), actual.GetJsonPropValue("ResultData[0].Result.Street"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Street2"), actual.GetJsonPropValue("ResultData[0].Result.Street2"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.HouseNumber"), actual.GetJsonPropValue("ResultData[0].Result.HouseNumber"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Floor"), actual.GetJsonPropValue("ResultData[0].Result.Floor"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.SideFloor"), actual.GetJsonPropValue("ResultData[0].Result.SideFloor"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.Description"), actual.GetJsonPropValue("ResultData[0].Result.Description"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[0].Result.PostCode"), actual.GetJsonPropValue("ResultData[0].Result.PostCode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[1].ClientRowID"), actual.GetJsonPropValue("ResultData[1].ClientRowID"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[1].Postcode"), actual.GetJsonPropValue("ResultData[1].Postcode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[1].Succ"), actual.GetJsonPropValue("ResultData[1].Succ"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[1].Result"), actual.GetJsonPropValue("ResultData[1].Result"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[1].Errors[0].ErrorCode"), actual.GetJsonPropValue("ResultData[1].Errors[0].ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ResultData[1].Errors[0].ErrorMessage"), actual.GetJsonPropValue("ResultData[1].Errors[0].ErrorMessage"));
        }
    }
}
