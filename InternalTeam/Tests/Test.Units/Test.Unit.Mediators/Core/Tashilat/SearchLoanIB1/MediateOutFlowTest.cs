using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Models;
using Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Shared;
namespace Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.SearchLoanIB1.Mediator>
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

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var expectedPayaList = expected.Elements("com.fanap.business.ach.valueobjects.SearchLoanFileVO").ToList();
            var actualPayaList = actual.GetJsonPropValue("ResultData")?.GetJsonStrPropValue("Result")?.JsonDeserialize<List<Result>>();
            for (int i = 0; i < expectedPayaList.Count(); i++)
            {
                Assert.Equal(expectedPayaList[i].Element("approvedAmount").Value, actualPayaList[i].ApprovedAmount);
                Assert.Equal(expectedPayaList[i].Element("currencyName").Value, actualPayaList[i].CurrencyName);
                Assert.Equal(expectedPayaList[i].Element("currencySwiftCode").Value, actualPayaList[i].CurrencySwiftCode);
                Assert.Equal(expectedPayaList[i].Element("customerName").Value, actualPayaList[i].CustomerName);
                Assert.Equal(expectedPayaList[i].Element("debtAmount").Value, actualPayaList[i].DebtAmount);
                Assert.Equal(expectedPayaList[i].Element("discountAmount").Value, actualPayaList[i].DiscountAmount);
                Assert.Equal(expectedPayaList[i].Element("endDate").Value, actualPayaList[i].EndDate);
                Assert.Equal(expectedPayaList[i].Element("fileState").Value, actualPayaList[i].FileState);
                Assert.Equal(expectedPayaList[i].Element("fileStatus").Value, actualPayaList[i].FileStatus);
                Assert.Equal(expectedPayaList[i].Element("installmentCount").Value, actualPayaList[i].InstallmentCount);
                Assert.Equal(expectedPayaList[i].Element("grantDate").Value, actualPayaList[i].GrantDate);
                Assert.Equal(expectedPayaList[i].Element("isPayed").Value, actualPayaList[i].IsPayed);
                Assert.Equal(expectedPayaList[i].Element("lifeInsuranceDiscountAmount").Value, actualPayaList[i].LifeInsuranceDiscountAmount);
                Assert.Equal(expectedPayaList[i].Element("loanTypeCode").Value, actualPayaList[i].LoanTypeCode);
                Assert.Equal(expectedPayaList[i].Element("loanTypeName").Value, actualPayaList[i].LoanTypeName);
                Assert.Equal(expectedPayaList[i].Element("manualId").Value, actualPayaList[i].ManualId);
                Assert.Equal(expectedPayaList[i].Element("number").Value, actualPayaList[i].Number);
                Assert.Equal(expectedPayaList[i].Element("remainingMainAmount").Value, actualPayaList[i].RemainingMainAmount);
                Assert.Equal(expectedPayaList[i].Element("totalDebtAmount").Value, actualPayaList[i].TotalDebtAmount);
                Assert.Equal(expectedPayaList[i].Element("transactionCode").Value, actualPayaList[i].TransactionCode);
            }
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
            Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
