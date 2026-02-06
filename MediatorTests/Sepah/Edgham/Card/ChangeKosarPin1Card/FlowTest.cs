using Xunit;
using System.Text;
using Newtonsoft.Json;
using SharedLibrary_Temp;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Sepah.Edgham.Card.ChangeKosarPin1Card
{
    public class FlowTest : MediatorInitializer<Mediator.Edgham.ChangeKosarPin1Card.Mediator>
    {
        [Theory]
        [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InvalidData_ThrowException(string cardNumber, string oldPin, string newPin,
            string transactionId)
        {
            var inputRequestModel = new
            { CardNumber = cardNumber, NewPin = newPin, OldPin = oldPin, TransactionId = transactionId }.ToJson();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequestModel);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Theory]
        [MemberData(nameof(DataGenerator.ValidInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_ValidData_SuccessKosarPin1(string cardNumber, string oldPin, string newPin,
            string transactionId)
        {
            var inputRequestModel = new
            {
                CardNumber = cardNumber,
                NewPin = newPin,
                OldPin = oldPin,
                TransactionId = transactionId
            }.ToJson();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequestModel);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = new
            {
                rsCode = 0,
                message = "تغییر رمز با موفقیت انجام شد"
            }.ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Theory]
        [MemberData(nameof(DataGenerator.InvalidInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InValidData_FailedKosarPin1(string cardNumber, string oldPin, string newPin,
            string transactionId)
        {
            var inputRequestModel = new
            {
                CardNumber = cardNumber,
                NewPin = newPin,
                OldPin = oldPin,
                TransactionId = transactionId
            }.ToJson();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequestModel);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = new
            {
                rsCode = -1,
                message = "خطا در رمزگشایی oldPin"
            }.ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
           // Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}