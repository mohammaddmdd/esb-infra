using Xunit;
using System.Text;
using SharedLibrary_Temp;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Pichak.IssueCheque.Models;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace MediatorTests.Public.Pichak.IssueCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.IssueCheque.Mediator>

    {

        public FlowTest()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.IssueCheque");
        }


        [Theory]
        [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InvalidData_ESBThrowException(InputRequest inputReq)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Theory]
        [MemberData(nameof(DataGenerator.ValidInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_ValidData_SuccessIssueCheque(InputRequest inputReq)
        {
            AddHeaders(DispatcherMessage);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.IsSuccessStatusCode = true;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(DataGenerator.InvalidInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InValidData_FailedPichak(InputRequest inputReq)
        {
            AddHeaders(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = new
            {
                ErrorCode = "ICH117",
                ErrorMessage = "Reason of issue cheque is required"
            }.ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        #region private methods


        private void AddHeaders(DispatcherMessage dispatcherMessage)
        {
            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { "requestTraceId", new[] { "45154533501169" } } };
            dispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };

        }
        #endregion
    }
}
