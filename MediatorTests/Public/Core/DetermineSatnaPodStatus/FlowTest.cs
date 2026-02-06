using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
namespace MediatorTests.Public.Core.DetermineSatnaPodStatus
{
    public class FlowTest : MediatorInitializer<Mediator.In.Core.DetermineSatnaPodStatus.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""TransactionId"":"""",""DepositNumber"":""1.10.10010.11"",""FromDate"":""1399/02/29"", ""ToDate"":""1399/02/31"",""FromTime"":""12:00:00"",""ToTime"":""15:00:00""}"},
            new object[] { @"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":"""",""FromDate"":""1399/02/29"", ""ToDate"":""1399/02/31"",""FromTime"":""12:00:00"",""ToTime"":""15:00:00""}"},
            new object[] { @"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":""1.10.10010.11"",""FromDate"":"""", ""ToDate"":""1399/02/31"",""FromTime"":""12:00:00"",""ToTime"":""15:00:00""}"},
            new object[] { @"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":""1.10.10010.11"",""FromDate"":""1399/02/29"", ""ToDate"":"""",""FromTime"":""12:00:00"",""ToTime"":""15:00:00""}"},
            new object[] { @"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":""1.10.10010.11"",""FromDate"":""1399/02/29"", ""ToDate"":""1399/02/31"",""FromTime"":"""",""ToTime"":""15:00:00""}"},
            new object[] { @"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":""1.10.10010.11"",""FromDate"":""1399/02/29"", ""ToDate"":""1399/02/31"",""FromTime"":""12:00:00"",""ToTime"":""""}"},
            new object[] { @"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":""1.10.10010.11"",""FromDate"":""1399/02/29"", ""ToDate"":""1399/02/20"",""FromTime"":""12:00:00"",""ToTime"":""15:00:00""}"},
            new object[] { @"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":""1.10.10010.11"",""FromDate"":""1401/02/29"", ""ToDate"":""1399/02/31"",""FromTime"":""12:00:00"",""ToTime"":""15:00:00""}"},
            new object[] { @"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":""1.10.10010.11"",""FromDate"":""1399/02/29"", ""ToDate"":""1401/02/31"",""FromTime"":""12:00:00"",""ToTime"":""""}"},
                 };
        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_WithEmptyData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_WithInvalidDepositNumber_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":""1"",""FromDate"":""1399/02/29"", ""ToDate"":""1399/02/31"",""FromTime"":""12:00:00"",""ToTime"":""15:00:00""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.satna.valueobjects.SatnaPodResultVO>
                                                      <rsCode>DE_06</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>سپرده ای با شماره ی1.10.2010.6وجود ندارد.</errorMessage>
                                                      <responseTimeMillis>3307</responseTimeMillis>
                                                      <requestDateTime>1400/05/09-13:06.04.879</requestDateTime>
                                                      <responseDateTime>1400/05/09-13:06.08.186</responseDateTime>
                                                    </com.fanap.business.satna.valueobjects.SatnaPodResultVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E26869c6d7ad8470b8ba9065ab08ca18c-20210802153637806-3460"",""DepositNumber"":""1.10.10010.11"",""FromDate"":""1399/02/29"", ""ToDate"":""1399/02/31"",""FromTime"":""12:00:00"",""ToTime"":""15:00:00""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.satna.valueobjects.SatnaPodResultVO>
                                                      <transactionNumber></transactionNumber>
                                                      <totalCost>0</totalCost>
                                                      <rsCode>SATNA_01</rsCode>
                                                      <transactionCode>0.0.0.0:8080$3530_1627721085763_admin_255.255.255.255_1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>3260</responseTimeMillis>
                                                      <requestDateTime>1400/05/09-13:14.42.596</requestDateTime>
                                                      <responseDateTime>1400/05/09-13:14.45.856</responseDateTime>
                                                    </com.fanap.business.satna.valueobjects.SatnaPodResultVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
