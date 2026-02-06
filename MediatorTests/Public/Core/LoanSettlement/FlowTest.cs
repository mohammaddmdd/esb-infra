using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.LoanSettlement
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.LoanSettlement.Mediator>
    {
        //[Fact]
        //public async Task Mediator_LoanSettlement_succeess()
        //{
        //    var transactionId = await RequestManager.GenerateNewTid(DispatcherMessage.Client);
        //    string test = @"{'TransactionId':'{transactionId}'";
        //    DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@$"{""ClientId"": ""{transactionId}"", ""ClientSecret"":""100"",""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");


        //    DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
        //        @"{ 
        //                'FileNumber':'1-1-10018-1',
        //                'GlEntity':'1.10.2305.1',
        //                'Type': 'DEPOSIT',
        //                'Amount': '6999598',
        //                'EffectiveDate': '',
        //                'TransactionId':'{transactionId}'
        //          }");

        //    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        //    DispatcherMessage.EndPointResponse = @"";
        //    await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        //    Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        //}

        [Fact]
        public async Task Mediator_FileNumberIsEmpty_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{ 
                        'FileNumber':'',
                        'GlEntity':'1.10.2305.1',
                        'Type': 'DEPOSIT',
                        'Amount': '6999598',
                        'EffectiveDate': '',
                        'TransactionId':'C3109-E421a137321304790a125c094a49d9801-2226'
                  }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_GlEntityIsEmpty_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{ 
                        'FileNumber':'1-1-10018-1',
                        'GlEntity':'',
                        'Type': 'DEPOSIT',
                        'Amount': '6999598',
                        'EffectiveDate': '',
                        'TransactionId':'C3109-E421a137321304790a125c094a49d9801-2226'
                  }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_TypeIsInvalid_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{ 
                        'FileNumber':'1-1-10018-1',
                        'GlEntity':'1.10.2305.1',
                        'Type': 'DEP',
                        'Amount': '6999598',
                        'EffectiveDate': '',
                        'TransactionId':'C3109-E421a137321304790a125c094a49d9801-2226'
                  }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
