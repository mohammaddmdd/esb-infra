using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Models;
using Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Shared;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Core.CreateToGrantLoan.Mediator>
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
            {
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(Consts.ContentTypeJson, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var searchLoanFileVO = expected.Element("com.fanap.business.loan.valueobjects.SearchLoanFileVO");
            var number = searchLoanFileVO.Element("number").Value;
            var title = searchLoanFileVO.Element("title").Value;
            var installmentCount = searchLoanFileVO.Element("installmentCount").Value;
            var debtAmount = searchLoanFileVO.Element("debtAmount").Value;
            var currencyName = searchLoanFileVO.Element("currencyName").Value;
            var currencySwiftCode = searchLoanFileVO.Element("currencySwiftCode").Value;
            var fileState = searchLoanFileVO.Element("fileState").Value;
            var fileStatus = searchLoanFileVO.Element("fileStatus").Value;
            var remainingMainAmount = searchLoanFileVO.Element("remainingMainAmount").Value;
            var customerNumber = searchLoanFileVO.Element("customerNumber").Value;
            var customerName = searchLoanFileVO.Element("customerName").Value;

            var actualResultData = actual.GetJsonPropValue("ResultData").JsonDeserialize<ResultDataModelTest>();

            Assert.Equal(number, actualResultData.Number);
            Assert.Equal(title, actualResultData.Title);
            Assert.Equal(installmentCount, actualResultData.InstallmentCount);
            Assert.Equal(debtAmount, actualResultData.DebtAmount);
            Assert.Equal(currencyName, actualResultData.CurrencyName);
            Assert.Equal(currencySwiftCode, actualResultData.CurrencySwiftCode);
            Assert.Equal(fileState, actualResultData.FileState);
            Assert.Equal(fileStatus, actualResultData.FileStatus);
            Assert.Equal(remainingMainAmount, actualResultData.RemainingMainAmount);
            Assert.Equal(customerNumber, actualResultData.CustomerNumber);
            Assert.Equal(customerName, actualResultData.CustomerName);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
            {
                requestBody = inputTest.RequestBody;
            }
            else
            {
                requestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(Consts.ContentTypeJson, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}