using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GeneralAddAssurance
{

    public class FlowTest : MediatorInitializer<Mediator.Core.GeneralAddAssurance.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""CustomerNumber"":,""AssuranceTypeCode"":""0123"",""Price"":""1000000"",""MortgageDuration"":""4"",""MortgageStartDate"":""1399/02/12"",""AttCode"":""[""0102""]"",""AttValue"":""[""1""]""}" },
            new object[] { @"{""CustomerNumber"":""33143"",""AssuranceTypeCode"":"""",""Price"":""1000000"",""MortgageDuration"":""4"",""MortgageStartDate"":""1399/02/12"",""AttCode"":""[""0102""]"",""AttValue"":""[""1""]""}" },
            new object[] { @"{""CustomerNumber"":""33143"",""AssuranceTypeCode"":""0123"",""Price"":"""",""MortgageDuration"":""4"",""MortgageStartDate"":"""",""AttCode"":""[""0102""]"",""AttValue"":""[""1""]""}" },
            new object[] { @"{""CustomerNumber"":""33143"",""AssuranceTypeCode"":""0123"",""Price"":"""",""MortgageDuration"":"""",""MortgageStartDate"":"""",""AttCode"":""[""0102""]"",""AttValue"":""[""1""]""}" },
            new object[] { @"{""CustomerNumber"":""33143"",""AssuranceTypeCode"":""0123"",""Price"":""1000000"",""MortgageDuration"":""4"",""MortgageStartDate"":"""",""AttCode"":""[""0102""]"",""AttValue"":""[""1""]""}" },
            new object[] { @"{""CustomerNumber"":""33143"",""AssuranceTypeCode"":""0123"",""Price"":""1000000"",""MortgageDuration"":""4"",""MortgageStartDate"":""1399/0222/12"",""AttCode"":""[""0102""]"",""AttValue"":""[""1""]""}" },

        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""33143"",""AssuranceTypeCode"":""0123"",""Price"":""1000000"",""MortgageDuration"":""4"",""MortgageStartDate"":""1399/02/12""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.SearchAssuranceVO>
  <assuranceSerial>207729</assuranceSerial>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>5943</responseTimeMillis>
  <requestDateTime>1400/01/14-15:13.42.170</requestDateTime>
  <responseDateTime>1400/01/14-15:13.48.113</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchAssuranceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InCorrectData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_InValidData_UnSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"":""33143"",""AssuranceTypeCode"":""1028"",""Price"":""1000000"",""MortgageDuration"":""4"",""MortgageStartDate"":""1399/12/12"",""attCode"":"""",""attValue"":""""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.loan.valueobjects.SearchAssuranceVO>
  <rsCode>LO_1270</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>امکان ثبت وثیقه با این کد نوع وثیقه برای سرویس پاد وجود ندارد.</errorMessage>
  <responseTimeMillis>4618</responseTimeMillis>
  <requestDateTime>1400/01/14-15:27.31.627</requestDateTime>
  <responseDateTime>1400/01/14-15:27.36.245</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchAssuranceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}

