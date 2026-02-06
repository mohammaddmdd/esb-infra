using Xunit;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            var response = inputResponse.JsonDeserialize<ResponseTest>();
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("TopupEbtekar", "0");
            var expected = ResultTest.Create(message, response);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessChargingNotPossibleModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChargingNotPossibleResponseModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("TopupEbtekar", "1");
            
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = ResultTest.Create(message, response);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessReferenceErrorModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ReferenceErrorResponseModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);


            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("TopupEbtekar", "-1");
            
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = ResultTest.Create(message, response);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessRechargeProfileModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessRechargeProfileResponseModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("TopupEbtekar", "105");
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = ResultTest.Create(message, response);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessUnmappedErrorModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessUnsuccessUnmappedErrorModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            var message = await RequestManager.GetResultMessageByRsCode(4129);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = ResultTest.Create(message, response);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateOutFlow_InvalidResponseModel_InvalidData()
        {
            try
            {
                var inputResponse = $@"{RandomGenerator.StringMaker.Get()}";
                DispatcherMessage.EndPointResponse = inputResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }

        }
        [Fact]
        public async Task MediateOutFlow_InvalidEmptyResponseModel_InvalidData()
        {
            try
            {
                var inputResponse = $@"'{RandomGenerator.StringMaker.Get(4)}':{RandomGenerator.StringMaker.Get(4)}";
                DispatcherMessage.EndPointResponse = inputResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
    }
}
