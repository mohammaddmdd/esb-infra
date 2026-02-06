using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;

namespace MediatorTests.Public.Pichak.IssuerInquiryCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.IssuerInquiryCheque.Mediator>
    {

        public Mediator.Pichak.IssuerInquiryCheque.Start.Mediator Starter =>
          (Mediator.Pichak.IssuerInquiryCheque.Start.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.IssuerInquiryCheque.Start.Mediator));
        public Mediator.Core.SearchRealCustomerByNationalCode.Mediator Mediator1 =>
         (Mediator.Core.SearchRealCustomerByNationalCode.Mediator)Activator.CreateInstance(typeof(Mediator.Core.SearchRealCustomerByNationalCode.Mediator));


        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""BankCode"":"""",""SayadId"":""8987990000010740"",,""NationalId"":""10861665755""}"},
            new object[] {@"{""BankCode"":""1"",""SayadId"":"""",,""NationalId"":""10861665755""}"},
            new object[] {@"{""BankCode"":""1"",""SayadId"":""8987990000010740"",,""NationalId"":""""}"},
            new object[] {@"{""BankCode"":""1"",""SayadId"":""8987990000010740"",,""NationalId"":""08153ss64903""}"},

        };
        [Fact]
        public async Task Mediator_InCorrectNationalId_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""sayadId"":""8987990000010740"",""BankCode"":""1"",""NationalId"":""10861665755""}");
            await Starter.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO><rsCode>CU_98</rsCode><transactionCode>-1</transactionCode><otherValues/><errorMessage>کد ملی مشتری نا معتبر است کد ملی مشتری نا معتبر است</errorMessage><responseTimeMillis>29873</responseTimeMillis><requestDateTime>1400/02/02-11:21.55.539</requestDateTime></com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";
            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Starter.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
    }
}
