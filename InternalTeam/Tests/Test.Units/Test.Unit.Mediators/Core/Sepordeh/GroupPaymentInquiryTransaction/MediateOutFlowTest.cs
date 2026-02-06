using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiryTransaction.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiryTransaction.Models;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiryTransaction
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.GroupPaymentInquiryTransaction.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.ValidData), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ValidData_Success(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var expected = inputTest.RequestBody.JsonDeserialize<List<ResultDataModelTest>>();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected[0].DateTime, actual.GetJsonPropValue("ResultData.DateTime"));
            Assert.Equal(expected[0].CustomerNumber, actual.GetJsonPropValue("ResultData.CustomerNumber"));
            Assert.Equal(expected[0].State, actual.GetJsonPropValue("ResultData.State"));
            Assert.Equal(expected[0].Description, actual.GetJsonPropValue("ResultData.Description"));
            Assert.Equal(expected[0].LineCount, actual.GetJsonPropValue("ResultData.LineCount"));
            Assert.Equal(expected[0].TotalAmount, actual.GetJsonPropValue("ResultData.TotalAmount"));
            Assert.Equal(expected[0].TotalCommissionACHAmount, actual.GetJsonPropValue("ResultData.TotalCommissionACHAmount"));
            Assert.Equal(expected[0].TotalCommissionSatnaAmount, actual.GetJsonPropValue("ResultData.TotalCommissionSatnaAmount"));
            Assert.Equal(expected[0].IsValidChecksum, actual.GetJsonPropValue("ResultData.IsValidChecksum"));
            Assert.Equal(expected[0].SourceDeposit, actual.GetJsonPropValue("ResultData.SourceDeposit"));
            Assert.Equal(expected[0].RefundDeposit, actual.GetJsonPropValue("ResultData.RefundDeposit"));
            Assert.Equal(expected[0].DiscountPercent, actual.GetJsonPropValue("ResultData.DiscountPercent"));
            Assert.Equal(expected[0].SourceDepositCommission, actual.GetJsonPropValue("ResultData.SourceDepositCommission"));
            Assert.Equal(expected[0].Checksum, actual.GetJsonPropValue("ResultData.Checksum"));
            Assert.Equal(expected[0].ErrorFilePath, actual.GetJsonPropValue("ResultData.ErrorFilePath"));
            Assert.Equal(expected[0].TransactionId, actual.GetJsonPropValue("ResultData.TransactionId"));
            Assert.Equal(expected[0].IsSuccess, actual.GetJsonPropValue("ResultData.IsSuccess"));
            Assert.Equal(expected[0].RsCode, actual.GetJsonPropValue("ResultData.RsCode"));
            Assert.Equal(expected[0].Message, actual.GetJsonPropValue("ResultData.Message"));

        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidData), MemberType = typeof(ResponseModelBuilder))]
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
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
