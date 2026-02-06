using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Edgham.Card.ChangeKosarPin2Card
{
    public class FlowTest : MediatorInitializer<Mediator.Edgham.ChangeKosarPin2Card.Mediator>
    {
        [Theory]
        [InlineData("505801123017", "E09B40E03465B23E", "7E47A8480B0590F9", "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520")]
        [InlineData("5058011230178863", "E09B40E03465B23q", "7E47A8480B0590F9", "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520")]
        [InlineData("5058011230178863", "E09B40E03465B23E", "7E47A8480B0590F0", "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520")]
        [InlineData("", "E09B40E03465B23q", "7E47A8480B0590F9", "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520")]
        [InlineData("", "E09B40E03465B23E", "7E47A8480B0590F0", "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520")]
        public async Task Mediator_InvalidData_ThrowException(string cardNumber, string oldPin, string newPin, string transactionId)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                        ""CardNumber"":""{cardNumber}"",
                                                                        ""OldPin"":""{oldPin}"",
                                                                        ""NewPin"":""{newPin}"",
                                                                        ""TransactionId"":""{transactionId}""
                                                                        }}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""CardNumber"": ""5058011230178862"", 
                                                                        ""OldPin"": ""7E47A8480B0590F9"",
                                                                        ""NewPin"": ""E09B40E03465B23E"",
                                                                        ""TransactionId"": ""C5163 - Ec4cd82c101be4349b21ecfb5e7ec1765 - 20210313100043174 - 3520""
                                                                        }");
            DispatcherMessage.EndPointResponse = @"{
                                                      ""Message"": ""تغییر رمز با موفقیت انجام شد"",
                                                      ""RsCode"": 0,
                                                      ""CVV2"": ""435"",
                                                      ""ExpireDate"": ""0404""
                                                      }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithIncorrectInput_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                      ""CardNumber"": ""5058011230178862"", 
                                                                      ""OldPin"": ""7E47A8480B0590F9"",
                                                                      ""NewPin"": ""E09B40E03465B23E"",
                                                                      ""TransactionId"": ""C5163 - Ec4cd82c101be4349b21ecfb5e7ec1765 - 20210313100043174 - 3520""
                                                                      }");
            DispatcherMessage.EndPointResponse = @"{
                                                      ""Message"": ""خطا در رمزگشایی oldPin"", 
                                                      ""RsCode"": -1
                                                      }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :3062", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
