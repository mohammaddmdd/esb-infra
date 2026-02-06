using Mediator.Ex.Chakad.ChequeRevoke.Shared;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Builders.ResponseModels;
using Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Models.ResultModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke
{
    public class MediateOutflowTest : MediatorInitializer<Mediator.Ex.Chakad.ChequeRevoke.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadSuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChequeRevokeConsts.RequestTraceId, new[] { requestTraceId } } };
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(ChequeRevokeConsts.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single().ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal("True", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal(requestTraceId, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.RequestTraceId"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.ValidationFailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadFailedResponseModel_ValidationFailed(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChequeRevokeConsts.RequestTraceId, new[] { requestTraceId } } };
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData"));
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));                        
            Assert.Equal("idType", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[0].ParamName"));
            Assert.Equal("accountOwners[0].idType", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[0].ParamPath"));
            Assert.Equal("shahabId", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[1].ParamName"));            
            Assert.Equal("accountOwners[0].shahabId", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[1].ParamPath"));
            Assert.Equal(((int)RsCodeType.WrongInputParameters).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[1].Code"));
            Assert.Equal(requestTraceId, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.RequestTraceId"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadFailedResponseModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChequeRevokeConsts.RequestTraceId, new[] { requestTraceId } } };
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData"));
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(requestTraceId, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.RequestTraceId"));
        }

        [Fact]
        public async Task MediateOutFlow_FualtData_UnSuccess()
        {
            try
            {
                var response = @"";
                if (string.IsNullOrWhiteSpace(response))
                {
                    response = RandomGenerator.StringMaker.Get();
                }
                DispatcherMessage.EndPointResponse = response;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                Assert.NotEmpty(DispatcherMessage.EndPointResponse);
                Assert.Equal(ChequeRevokeConsts.JsonContentType, DispatcherMessage.ContentType);
                Assert.Equal((int)RsCodeType.UnknownError, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
                Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            }
        }        
    }
}
