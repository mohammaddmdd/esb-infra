using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Edgham.ReceiveInstallmentByGrantDepositNumber
{
    public class FlowTest : MediatorInitializer<Mediator.CoreIntg.ReceiveInstallmentByGrantDepositNumber.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""amount"":""1000"",""transactionId"":""569823""}"},
            new object[] {@"{""fileNumber"":""1-102-10019-2"",""transactionId"":""C3109-E4e79dcf87dde4804b37575041d3e1c36-2546""}"},
            new object[] {@"{""fileNumber"":""1-102-10019-2"",""amount"":""1000""}"},
        };
        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_WithInvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithIncorrectInput_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Type"":""Test"",""fileNumber"":""1-102-10019-2"",""amount"":""1000"",""transactionId"":""C3109-E4e79dcf87dde4804b37575041d3e1c36-2546""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithInValidFileNumber_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""fileNumber"":""1-102-10019-1111"",""amount"":""1000"",""UID"":""C5163-Ecdbd4c8d8185442f8201b5be2ec093a1-20210527104816514-3487""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<list>
                                                    <com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                                                      <installmentVOs/>
                                                      <rsCode>LO_517</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>شماره پرونده وارد شده صحيح نمي باشد</errorMessage>
                                                      <responseTimeMillis>27392</responseTimeMillis>
                                                      <requestDateTime>1400/02/07-12:53.40.416</requestDateTime>
                                                      <responseDateTime>1400/02/07-12:54.07.808</responseDateTime>
                                                    </com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                                                  </list>
                                                  ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""fileNumber"":""1-102-10019-2"",""amount"":""1000"",""UID"":""C5163-Ecdbd4c8d8185442f8201b5be2ec093a1-20210527104816514-3487""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.IsSuccessStatusCode = true;
            DispatcherMessage.EndPointResponse = @"<list>
                                                  <com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                                                    <installmentVOs/>
                                                    <rsCode>LO_01</rsCode>
                                                    <transactionCode>0.0.0.0:8080$1866_1619512087105_admin_10.20.11.112_100</transactionCode>
                                                    <otherValues/>
                                                    <errorMessage></errorMessage>
                                                    <responseTimeMillis>14882</responseTimeMillis>
                                                    <requestDateTime>1400/02/07-12:57.57.137</requestDateTime>
                                                    <responseDateTime>1400/02/07-12:58.12.019</responseDateTime>
                                                  </com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                                                </list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
