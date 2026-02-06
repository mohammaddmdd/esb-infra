using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.MergedSepahGetLoanInstallments.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.ModernBanking.MergedSepahGetLoanInstallments.Shared;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.MergedSepahGetLoanInstallments
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.ModernBanking.MergedSepahGetLoanInstallments.Mediator>
    {
        private readonly ResponseModelBuilderFailed _responseModelBuilderFailed;
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;

        public MediateOutFlowTest()
        {
            _responseModelBuilderFailed = new ResponseModelBuilderFailed();
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;
            var testResponse = @"";
            if (string.IsNullOrEmpty(testResponse))
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            }
            else
            {
                DispatcherMessage.EndPointResponse = testResponse;
            }

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            var expected = inputTest.RequestBody.ToJobject();
            Assert.Equal(expected.GetJsonPropValue("bankExclusiveStatusCode"), actual.GetJsonPropValue("ResultData.BankExclusiveStatusCode"));
            Assert.Equal(expected.GetJsonPropValue("bankExclusiveStatusName"), actual.GetJsonPropValue("ResultData.BankExclusiveStatusName"));
            Assert.Equal(expected.GetJsonPropValue("transactionDate"), actual.GetJsonPropValue("ResultData.TransactionDate"));
            Assert.Equal(expected.GetJsonPropValue("results[0].dueDate"), actual.GetJsonPropValue("ResultData.Result[0].DueDate"));
            Assert.Equal(expected.GetJsonPropValue("results[0].installmentAmount"), actual.GetJsonPropValue("ResultData.Result[0].InstallmentAmount"));
            Assert.Equal(expected.GetJsonPropValue("results[0].installmentRatioFromOrigin"), actual.GetJsonPropValue("ResultData.Result[0].InstallmentRatioFromOrigin"));
            Assert.Equal(expected.GetJsonPropValue("results[0].installmentRatioFromCommission"), actual.GetJsonPropValue("ResultData.Result[0].InstallmentRatioFromCommission"));
            Assert.Equal(expected.GetJsonPropValue("results[0].delay"), actual.GetJsonPropValue("ResultData.Result[0].Delay"));
            Assert.Equal(expected.GetJsonPropValue("results[0].paidAmount"), actual.GetJsonPropValue("ResultData.Result[0].PaidAmount"));
            Assert.Equal(expected.GetJsonPropValue("results[0].paymentDate"), actual.GetJsonPropValue("ResultData.Result[0].PaymentDate"));
        }

        [Fact]
        public async Task MediateOutFlow_InvalidData_RsCode0()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowInvalidData;
            var testResponse = @"";
            if (string.IsNullOrEmpty(testResponse))
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            }
            else
            {
                DispatcherMessage.EndPointResponse = testResponse;
            }

            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }

        [Fact]
        public async Task MediateOutFlow_InvalidToken_RsCode1865()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowInvalidToken;
            var testResponse = @"";
            if (string.IsNullOrEmpty(testResponse))
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            }
            else
            {
                DispatcherMessage.EndPointResponse = testResponse;
            }

            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }

        [Fact]
        public async Task MediateOutFlow_RecordNotFound_RsCode1122()
        {
            var inputTest = _responseModelBuilderFailed.OutFlowRecordNotFound;
            var testResponse = @"";
            if (string.IsNullOrEmpty(testResponse))
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            }
            else
            {
                DispatcherMessage.EndPointResponse = testResponse;
            }

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
        }
    }
}
