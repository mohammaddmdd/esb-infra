using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.IranianRanking.GetBasicReport.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.IranianRanking.GetBasicReport.Models;
using Test.Unit.Mediators.IranianRanking.GetBasicReport.Builders.ResponseModelBuilder;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.IranianRanking.GetBasicReport
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.IranianRanking.GetBasicReport.Mediator>
    {
        public MediateOutFlowTest()
        {
            DispatcherMessage.ApiOptions.Add("Ex-IranianRanking-SuccessStatusResponse", "102,200,201,202");
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModelRealPerson), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponseModelRealPerson_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            var response = inputResponse.JsonDeserialize<ResponseTest>();
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultRealPerson>();
            var message = await RequestManager.GetResultMessageByRsCode(1);
            var expected = ResultRealPersonTest.Create(message, response);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModelLegalPerson), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponseModelLegalPerson_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            var response = inputResponse.JsonDeserialize<ResponseTest>();
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultLegalPerson>();
            var message = await RequestManager.GetResultMessageByRsCode(1);
            var expected = ResultLegalPersonTest.Create(message, response);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessResponse_Unsuccess(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var message = await RequestManager.GetResultMessageByRsCode(4258);
            message.FaMessage = response.MessageList[0];

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = ResultTest.Create(message);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessListModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessListResponse_Unsuccess(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var message = await RequestManager.GetResultMessageByRsCode(4258);
            List<ErrorItem> errors = new List<ErrorItem>();
            foreach (var errorMessage in response.MessageList)
            {
                errors.Add(new ErrorItem() { Code = 1066, Desc = errorMessage });
            }

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = ResultTest.Create(message, errors: errors);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessEmptyErrorModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessUnsuccessEmptyErrorResponse_Unsuccess(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var message = await RequestManager.GetResultMessageByRsCode(4258);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = ResultTest.Create(message);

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
