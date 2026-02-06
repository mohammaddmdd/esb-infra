using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Safteh.SettlementRequest.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Safteh.SettlementRequest.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_GenerateInValidModel_ThrowException()
        {
            try
            {
                DispatcherMessage.EndPointResponse = RandomGenerator.StringMaker.Get();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponseWithValue>();
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Fact]
        public async Task MediateInFlow_GenerateEmptyResponse_ThrowException()
        {
            try
            {
                DispatcherMessage.EndPointResponse = string.Empty;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponseWithValue>();
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Fact]
        public async Task MediateInFlow_GenerateNullResponse_ThrowException()
        {
            try
            {
                DispatcherMessage.EndPointResponse = null;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponseWithValue>();
                Assert.Equal(RsCodeResource.InvalidServerResponse.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_ESsbSuccessResult()
        {
            var successTest = BaseResponseModelBuilder.SuccessTestModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = successTest.ToJson();

            DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expected = ResultTest.Create(successMessage, successTest);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }
        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {
            var unsuccessTest = BaseResponseModelBuilder.UnsuccessTestModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = unsuccessTest.ToJson();
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var errorMessage = await RequestManager.GetThirdPartyResultMessages("Simata", unsuccessTest.ResCode.ToString());
            var expected = ResultTest.Create(errorMessage, unsuccessTest);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }
        [Fact]
        public async Task MediateOutFlow_UnsuccessResponseWithDiffRsCode_UnsuccessResult()
        {
            var unsuccessTest = BaseResponseModelBuilder.UnsuccessUnknownCodeTestModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = unsuccessTest.ToJson();
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(4129, actual.RsCode);
        }
    }
}
