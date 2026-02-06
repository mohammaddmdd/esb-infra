using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Shared;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Models;
using System;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.GetTransactionInformation.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
        }
        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.JsonDeserialize<List<ResultDataTestModel>>();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected[0].TransactionDate.ToString("MM/dd/yyyy HH:mm:ss.fff"), actual.GetJsonPropValue("ResultData.TransactionDate"));
            Assert.Equal(expected[0].TransactionCode, actual.GetJsonPropValue("ResultData.TransactionCode"));
            Assert.Equal(expected[0].TransactionKind.ToSafeString(),Enum.GetName(typeof(TransactionKind), actual.GetJsonPropValue("ResultData.TransactionKind").ToSafeInt()));
            Assert.Equal(expected[0].TransactionStatus.ToSafeString(),Enum.GetName(typeof(TransactionState), actual.GetJsonPropValue("ResultData.TransactionStatus").ToSafeInt()));
            Assert.Equal(expected[0].DocumentNumber, actual.GetJsonPropValue("ResultData.DocumentNumber"));

        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }

         
    }
}
