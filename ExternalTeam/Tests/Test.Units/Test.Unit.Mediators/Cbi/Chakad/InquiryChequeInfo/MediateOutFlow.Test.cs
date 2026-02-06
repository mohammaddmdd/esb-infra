using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Builders.ResponseModelBuilder;
using Xunit;
using Mediator.Ex.Chakad.InquiryChequeInfo.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models;
using Test.Unit.Shared.Helpers;
using Mediator.Ex.Chakad.InquiryChequeInfo.Models.SubModels;
using Test.Unit.Shared.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Net;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Chakad.InquiryChequeInfo.Mediator>

    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;        

        public MediateOutFlow()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();            
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidListData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidListData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            var traceId = RandomGenerator.StringMaker.Get();
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { "requestTraceId", new[] { traceId } } };

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultSuccess>();


            var expectedMessage = await RequestManager.GetResultMessageByRsCode(inputTest.RsCode.Single());
            var expected = ResultSuccessTest.Create(expectedMessage, inputTest.RequestBody.JsonDeserialize<ResponseTest>(), traceId);

            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.FailedModel), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_UnsuccessResponse_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";            

            if (!string.IsNullOrEmpty(strResponse))               
                inputTest.RequestBody = strResponse;

            var traceId = RandomGenerator.StringMaker.Get();
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { "requestTraceId", new[] { traceId } } };
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);           

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultFailed>();
            var expectedMessage = await RequestManager.GetResultMessageByRsCode(inputTest.RsCode.Single());
            var expected = ResultFailedTest.Create(expectedMessage, traceId, null);

            var result = ObjectComparer.Compare(actual, expected);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Empty(result);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.FailedValidationModel), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_FailedValidationResponse_UnSuccess(InputTest inputTest)
        {            
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = strResponse; ;

            var traceId = RandomGenerator.StringMaker.Get();
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { "requestTraceId", new[] { traceId } } };
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultFailed>();
            var expectedMessage = await RequestManager.GetResultMessageByRsCode(inputTest.RsCode.Single());
            var innerExpectedMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.WrongInputParameters.ToSafeInt());
            var expected = ResultFailedTest.Create(expectedMessage, traceId, GenerateError(inputTest.RequestBody.JsonDeserialize<ChakadFailedValidationResponseTest>(), innerExpectedMessage));

            var result = ObjectComparer.Compare(actual, expected);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Empty(result);
        }       

        #region privateMethods

        private List<ErrorItem> GenerateError(ChakadFailedValidationResponseTest unsuccessResponse, Message errorMessage)
        {
            if (unsuccessResponse == null || !unsuccessResponse.ErrorMessage.Any())
                return null;
            var errorList = unsuccessResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
                .Select(e =>
                new ErrorItem
                {
                    Desc = errorMessage.FaMessage,
                    Code = errorMessage.RsCode,
                    ParamName = e.Key.Split('.').LastOrDefault(),
                    ParamPath = e.Key
                })?.ToList();
            return errorList;
        }

        #endregion
    }
}
