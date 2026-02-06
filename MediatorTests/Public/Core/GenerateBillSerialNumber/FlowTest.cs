using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GenerateBillSerialNumber
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.GenerateBillSerialNumber.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""DepositNumber"":"""",""Amount"":""1960746000"",""key"":""شناسه قبض"",""Value"":""100302908300119""}" },
            new object[] { @"{""DepositNumber"":""1.208.165120.1"",""Amount"":"""",""key"":""شناسه قبض"",""Value"":""100302908300119""}" },
            new object[] { @"{""DepositNumber"":""1.208.165120.1"",""Amount"":""1960746000"",""key"":"""",""Value"":""100302908300119""}" },
            new object[] { @"{""DepositNumber"":""1.208.165120.1"",""Amount"":""1960746000"",""key"":""شناسه قبض"",""Value"":""""}" },
            new object[] { @"{""DepositNumber"":""1.208.165120.1"",""Amount"":""1960746000"",""key"":""شناسه قبض"",""Value"":""Test""}" },
          
        };
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumber"":""1.208.165120.1"",""Amount"":""1960746000"",""key"":""شناسه قبض"",""Value"":""100302908300119""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.BillSerialNumberVO>
                                                      <serialNumber>12081651201//27</serialNumber>
                                                      <rsCode>DE_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>4461</responseTimeMillis>
                                                      <requestDateTime>1400/05/05-13:49.08.616</requestDateTime>
                                                      <responseDateTime>1400/05/05-13:49.13.077</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.BillSerialNumberVO>";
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
        public async Task Mediator_WithInValidData_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""DepositNumber"":""1.208.165120.1"",""Amount"":""1960746000"",""key"":""شناسه قبض"",""Value"":""100302908300119""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                    <rsCode>EXCEPTION</rsCode>
                                                    <transactionCode>-1</transactionCode>
                                                    <otherValues/>
                                                    <errorMessage>Could not use default value for primitive: [name = depositNumber, Type = String, reqParam = depositNumber] {valueRequired = true} in {sequence = generate-bill-serialNumber, event = starter, page = start}</errorMessage>
                                                    <responseTimeMillis>12604</responseTimeMillis>
                                                    <requestDateTime>1400/05/05-13:50.54.743</requestDateTime>
                                                    <responseDateTime>1400/05/05-13:51.07.347</responseDateTime>
                                                  </com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
