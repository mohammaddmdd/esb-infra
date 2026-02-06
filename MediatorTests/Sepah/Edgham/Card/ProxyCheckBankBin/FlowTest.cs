using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Edgham.Card.ProxyCheckBankBin
{
    public class FlowTest : MediatorInitializer<Mediator.Edgham.ProxyCheckBankBin.Mediator>
    {
        [Theory]
        [InlineData(0, "5892101231493244")]
        [InlineData(3, "5058011231493244")]
        [InlineData(0, "")]
        [InlineData(0, "589210123149324")]
        [InlineData(0, "5893101231493244")]
        public async Task Mediator_InvalidData_ThrowException(int type, string cardNumber)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                        ""ChangePasswordType"": {type},
                                                                        ""CardNumber"": ""{cardNumber}"",
                                                                    }}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_ChangeKosarPin1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""ChangePasswordType"": 0,
                                                                        ""CardNumber"": ""5058011230178862"",                                                                       
                                                                    }");
            DispatcherMessage.MediatorNamespaces = new List<string>
            {
                "Mediator.Edgham.ChangeKosarPin1Card",
                "Mediator.Edgham.ChangeKosarPin2Card"
            };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(0, DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task Mediator_ValidData_ChangeKosarPin2()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""ChangePasswordType"": 1,
                                                                        ""CardNumber"": ""5058011230178862"",                                                                      
                                                                    }");
            DispatcherMessage.MediatorNamespaces = new List<string>
            {
                "Mediator.Edgham.ChangeKosarPin1Card",
                "Mediator.Edgham.ChangeKosarPin2Card"
            };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(1, DispatcherMessage.MediatorIndex);
        }
    }
}
