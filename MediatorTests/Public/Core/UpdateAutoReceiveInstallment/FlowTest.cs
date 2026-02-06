using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.UpdateAutoReceiveInstallment
{
    public class FlowTest : MediatorInitializer<Mediator.Core.UpdateAutoReceiveInstallment.Mediator>
    {
        public static IEnumerable<object[]> InvalidDatas = new List<object[]>
        {
            new object[] {@"{'FileNumber': '', 'DepositNumbers': ['323.10.10013.1', '1.10.2010.52', '1.10.10010.10']}"},
            new object[] {@"{'FileNumber': '1-00100-10074-3', 'DepositNumbers': ['', '1.10.2010.52', '1.10.10010.10']}"},
            new object[] {@"{'FileNumber': '1-00100-10074-3'}"},
            new object[] {@"{'DepositNumbers': ['323.10.10013.1', '1.10.2010.52', '1.10.10010.10']}"},
            new object[] { @"{'FileNumber': '1-00100-10074-3','DepositNumbers': []}" }
        };

        [Fact]
        public async Task Mediator_ValidData_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    'FileNumber': '1-00100-10074-3',
    'DepositNumbers': [
        '323.10.10013.1',
        '1.10.2010.52',
        '1.10.10010.10'
    ]
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2714</responseTimeMillis>
  <requestDateTime>1400/01/07-09:44.30.463</requestDateTime>
  <responseDateTime>1400/01/07-09:44.33.177</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(InvalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
