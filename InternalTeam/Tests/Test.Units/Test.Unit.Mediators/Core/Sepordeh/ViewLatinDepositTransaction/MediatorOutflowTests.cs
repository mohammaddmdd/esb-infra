using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.ViewLatinDepositTransaction.Builder.ResponseModelBuilder;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.ViewLatinDepositTransaction
{
    public class MediatorOutflowTests : MediatorInitializer<Mediator.In.Core.ViewLatinDepositTransaction.Mediator>
    {
        private readonly ResponseModelBuilder _responseModelBuilder;
        public MediatorOutflowTests()
        {
            _responseModelBuilder = new ResponseModelBuilder();
        }
        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilder.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var expected = inputTest.RequestBody.LoadXml();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.Element("bankName").Value, actual.GetJsonPropValue("ResultData.BankName"));
            Assert.Equal(expected.Element("reportDate").Value, actual.GetJsonPropValue("ResultData.ReportDate"));
            Assert.Equal(expected.Element("currencyName").Value, actual.GetJsonPropValue("ResultData.CurrencyName"));
            Assert.Equal(expected.Element("reportTime").Value, actual.GetJsonPropValue("ResultData.ReportTime"));
            Assert.Equal(expected.Element("branchCode").Value, actual.GetJsonPropValue("ResultData.BranchCode"));
            Assert.Equal(expected.Element("reportTitle").Value, actual.GetJsonPropValue("ResultData.ReportTitle"));
            Assert.Equal(expected.Element("fromDate").Value, actual.GetJsonPropValue("ResultData.FromDate"));
            Assert.Equal(expected.Element("toDate").Value, actual.GetJsonPropValue("ResultData.ToDate"));
            Assert.Equal(expected.Element("customerName").Value, actual.GetJsonPropValue("ResultData.CustomerName"));
            Assert.Equal(expected.Element("depositStatus").Value, actual.GetJsonPropValue("ResultData.DepositStatus"));
            Assert.Equal(expected.Element("periodInitAmount").Value, actual.GetJsonPropValue("ResultData.PeriodInitAmount"));
            Assert.Equal(expected.Element("periodEndAmount").Value, actual.GetJsonPropValue("ResultData.PeriodEndAmount"));
            Assert.Equal(expected.Element("periodAvgAmount").Value, actual.GetJsonPropValue("ResultData.PeriodAvgAmount"));
            Assert.Equal(expected.Element("blockAmount").Value, actual.GetJsonPropValue("ResultData.BlockAmount"));
            Assert.Equal(expected.Element("sumCreditor").Value, actual.GetJsonPropValue("ResultData.SumCreditor"));
            Assert.Equal(expected.Element("sumDebtor").Value, actual.GetJsonPropValue("ResultData.SumDebtor"));
            Assert.Equal(expected.Element("teller").Value, actual.GetJsonPropValue("ResultData.Teller"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("debtorAmount"), actual.GetJsonPropValue("ResultData.Result[0].DebtorAmount"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("transactionAmount"), actual.GetJsonPropValue("ResultData.Result[0].TransactionAmount"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("balance"), actual.GetJsonPropValue("ResultData.Result[0].Balance"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("branchCode"), actual.GetJsonPropValue("ResultData.Result[0].BranchCode"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("chequeNumbers"), actual.GetJsonPropValue("ResultData.Result[0].ChequeNumbers"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("date"), actual.GetJsonPropValue("ResultData.Result[0].Date"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("description"), actual.GetJsonPropValue("ResultData.Result[0].Description"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("time"), actual.GetJsonPropValue("ResultData.Result[0].Time"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("transferMoneyBillNumber"), actual.GetJsonPropValue("ResultData.Result[0].TransferMoneyBillNumber"));
            Assert.Equal(expected.Elements("logs").ToList().FirstOrDefault().GetXmlPropValue("voucherNumber"), actual.GetJsonPropValue("ResultData.Result[0].VoucherNumber"));
        }
        [Fact]
        public async Task MediateOutFlow_InvalidData_Failed()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.OutFlowFailedData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilder.OutFlowFailedData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var expected = inputTest.RequestBody.LoadXml();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.Element("errorMessage").Value, actual.GetJsonPropValue("Message"));
        }
    }
}
