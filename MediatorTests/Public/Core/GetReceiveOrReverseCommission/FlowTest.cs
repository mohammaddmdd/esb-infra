using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetReceiveOrReverseCommission
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetReceiveOrReverseCommission.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""TransactionId"":"""",""BranchCode"":"""",""IsoCode"":"""", ""DocumentComment"":"""",""DocumentitemType"":"""",""DocumentitemValue"":"""", ""CommissionCode"":"""",""Item"":[""""],""ReceiveOrReverse"":""""}"},
            new object[] { @"{""TransactionId"":"""",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""Item"":[""""],""ReceiveOrReverse"":""receive""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":"""",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""Item"":[""""],""ReceiveOrReverse"":""receive""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":"""", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""Item"":[""""],""ReceiveOrReverse"":""receive""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":"""", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""Item"":[""""],""ReceiveOrReverse"":""receive""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":"""",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""Item"":[""""],""ReceiveOrReverse"":""receive""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":"""", ""CommissionCode"":""142"",""Item"":[""""],""ReceiveOrReverse"":""receive""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":"""",""Item"":[""""],""ReceiveOrReverse"":""receive""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""ReceiveOrReverse"":""""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""a"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""ReceiveOrReverse"":""receive""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""ReceiveOrReverse"":""a""}"},
            new object[] { @"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""Item"":[{""Param"":""a"",""Name"":""""}],""ReceiveOrReverse"":""receive""}"},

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
        public async Task Mediator_WhenIsoCodeIsWrong_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""a"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""Item"":[{""Param"":""a"",""Name"":""1""}],""ReceiveOrReverse"":""receive""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.gl.valueobjects.ReceiveCommissionServiceVO>
  <rsCode>AC_128</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>کد ایزو نا معتبر است.</errorMessage>
  <responseTimeMillis>37455</responseTimeMillis>
  <requestDateTime>1400/04/29-12:58.42.183</requestDateTime>
  <responseDateTime>1400/04/29-12:59.19.638</responseDateTime>
</com.fanap.business.gl.valueobjects.ReceiveCommissionServiceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("کد ایزو نا معتبر است", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenCommissionCodeIsWrong_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""1"",""Item"":[{""Param"":""a"",""Name"":""1""}],""ReceiveOrReverse"":""receive""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.gl.valueobjects.ReceiveCommissionServiceVO>
  <rsCode>AC_130</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>مبلغ محاسبه شده جهت دریافت کارمزد برابر صفر است و نیازی به دریافت کارمزد نیست.</errorMessage>
  <responseTimeMillis>3853</responseTimeMillis>
  <requestDateTime>1400/04/29-13:02.02.237</requestDateTime>
  <responseDateTime>1400/04/29-13:02.06.090</responseDateTime>
</com.fanap.business.gl.valueobjects.ReceiveCommissionServiceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("مبلغ محاسبه شده جهت دریافت کارمزد برابر صفر است و نیازی به دریافت کارمزد نیست", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WhenBranchCodeIsWrong_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""aa"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""Item"":[{""Param"":""a"",""Name"":""1""}],""ReceiveOrReverse"":""receive""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.gl.valueobjects.ReceiveCommissionServiceVO>
  <rsCode>AC_106</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>کد شعبه وارد شده معتبر نمیباشد</errorMessage>
  <responseTimeMillis>3214</responseTimeMillis>
  <requestDateTime>1400/04/29-13:07.33.737</requestDateTime>
  <responseDateTime>1400/04/29-13:07.36.951</responseDateTime>
</com.fanap.business.gl.valueobjects.ReceiveCommissionServiceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("کد شعبه وارد شده معتبر نمیباشد", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E4c271dabade04b7490f54f3ace9ab7b2-2763"",""BranchCode"":""1"",""IsoCode"":""364"", ""DocumentComment"":""شرح بند سند"", ""DocumentitemType"":""BOX"",""DocumentitemValue"":""1"", ""CommissionCode"":""142"",""Item"":[{""Param"":""a"",""Name"":""1""}],""ReceiveOrReverse"":""receive""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.gl.valueobjects.ReceiveCommissionServiceVO>
  <documentNumber>1-1400-1-IRR-2508557</documentNumber>
  <rsCode>AC_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3447</responseTimeMillis>
  <requestDateTime>1400/04/21-16:23.56.673</requestDateTime>
  <responseDateTime>1400/04/21-16:24.00.120</responseDateTime>
</com.fanap.business.gl.valueobjects.ReceiveCommissionServiceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
