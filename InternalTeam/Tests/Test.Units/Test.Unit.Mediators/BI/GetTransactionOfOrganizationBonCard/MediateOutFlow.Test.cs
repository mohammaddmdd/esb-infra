
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Bi.GetTransactionOfOrganizationBonCard.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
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
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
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

            
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var expectedReportList = inputTest.RequestBody.JsonDeserialize<ResponseModelTest>().Report;
            var actualResultList = actual.GetJsonPropValue("ResultData").JsonDeserialize<ResultDataModelTest>().Result;
            for (int i = 0; i < expectedReportList.Count(); i++)
            {
                Assert.Equal(expectedReportList[i].CardNumber, actualResultList[i].CardNumber);
                Assert.Equal(expectedReportList[i].TransactionTypeCode, actualResultList[i].TransactionTypeCode);
                Assert.Equal(expectedReportList[i].Amount, actualResultList[i].Amount);
                Assert.Equal(expectedReportList[i].BankName, actualResultList[i].BankName);
                Assert.Equal(expectedReportList[i].TerminalId, actualResultList[i].TerminalId);
                Assert.Equal(expectedReportList[i].TransactionSequenceCounter, actualResultList[i].TransactionSequenceCounter);
                Assert.Equal(expectedReportList[i].ResultCode, actualResultList[i].ResultCode);
                Assert.Equal(expectedReportList[i].SecondCardNumber, actualResultList[i].SecondCardNumber);
                Assert.Equal(expectedReportList[i].CardAccountInfo, actualResultList[i].CardAccountInfo);
                Assert.Equal(expectedReportList[i].NetworkReferenceId, actualResultList[i].NetworkReferenceId);
                Assert.Equal(CommonHelper.AddSlashToDateString(CommonHelper.GetShamsiDateString(DateTime.Parse(expectedReportList[i].TransactionDateTime))), actualResultList[i].TransactionDateTime.Substring(0,10));
              
            }
        }

    }
}