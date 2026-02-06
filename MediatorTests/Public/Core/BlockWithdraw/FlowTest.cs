using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.BlockWithdraw
{
    public class FlowTest : MediatorInitializer<Mediator.BlockWithdraw.Mediator>
    {
        [Fact]
        public async Task Mediator_WithValidInputs_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
  'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '1399/12/17',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '11',
    'Date': '1399/12/17',
    'Deadline': '1399/12/30',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>blockOrUnBlockLetterId</string>
      <string>18852332086</string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>14781</responseTimeMillis>
  <requestDateTime>1399/11/16-10:50.25.131</requestDateTime>
  <responseDateTime>1399/11/16-10:50.39.912</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithOutOfRangeInputs_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
  'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '1399/11/02',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '11',
    'Date': '1399/11/02',
    'Deadline': '1399/12/30',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DE_47</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>تاریخ دریافت نامه باید با تاریخ جاری یکی باشد</errorMessage>
  <responseTimeMillis>2308</responseTimeMillis>
  <requestDateTime>1399/12/17-11:06.25.795</requestDateTime>
  <responseDateTime>1399/12/17-11:06.28.103</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>
";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithDepositNumberIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
  'DepositNumber': '',
    'ReceiptDate': '1399/12/17',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '11',
    'Date': '1399/12/17',
    'Deadline': '1399/12/30',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithReceiptDateIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '11',
    'Date': '1399/12/17',
    'Deadline': '1399/12/30',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithTitleIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '1399/12/17',
    'Title': '',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '11',
    'Date': '1399/12/17',
    'Deadline': '1399/12/30',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithContextIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
  'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '1399/12/17',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': '',
    'Number': '11',
    'Date': '1399/12/17',
    'Deadline': '1399/12/30',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithNumberIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
  'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '1399/12/17',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '',
    'Date': '1399/12/17',
    'Deadline': '1399/12/30',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithDateIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
  'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '1399/12/17',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '11',
    'Date': '',
    'Deadline': '1399/12/30',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithCauseCodeIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
  'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '1399/12/17',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '11',
    'Date': '1399/12/17',
    'Deadline': '1399/12/30',
    'CauseCode': '',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithDeadlineIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
  'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '1399/12/17',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '11',
    'Date': '1399/12/17',
    'Deadline': '',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': 'IRR'
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithSwiftCodeIsNullOrEmpty_throwsException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
  'DepositNumber': '1.120.10000002.1',
    'ReceiptDate': '1399/12/17',
    'Title': 'تست عنوان مسدودی واریز',
    'Context': 'انسداد واریز سپرده علی احمدی',
    'Number': '11',
    'Date': '1399/12/17',
    'Deadline': '1399/12/30',
    'CauseCode': 'otherBlockCause',
    'BlockOrUnblockPassword': '',
    'ContextImage': '',
    'SwiftCode': ''
    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

    }
}
