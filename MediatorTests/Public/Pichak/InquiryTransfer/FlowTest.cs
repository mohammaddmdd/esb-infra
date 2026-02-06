using Xunit;
using System.Text;
using SharedLibrary_Temp;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using System.Collections.Generic;
using Mediator.Pichak.InquiryTransfer.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace MediatorTests.Public.Pichak.InquiryTransfer
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.InquiryTransfer.Mediator>
    {
        [Theory]
        [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InvalidData_ThrowException(InputRequestModel inputRequest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToSafeJson());
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Theory]
        [MemberData(nameof(DataGenerator.ValidInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_ValidData_SuccessInquiryTransfer(InputRequestModel inputRequest)
        {
            AddHeaders(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToSafeJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var successResponse = GetSuccessResponse();
            DispatcherMessage.EndPointResponse = successResponse.ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(DataGenerator.InvalidInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InValidData_UnSuccessInquiryTransfer(InputRequestModel inputRequest)
        {
            AddHeaders(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToSafeJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{""errorMessage"":{ ""Invalid Input Data"":""National code is not valid""},""errorCode"":""SYS101""}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1992", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        #region private methods


        private void AddHeaders(DispatcherMessage dispatcherMessage)
        {
            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            dispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");
            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { "requestTraceId", new[] { "45154533501169" } } };
            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };

        }
        private SuccessResponseModel GetSuccessResponse()
        {
            var holders = new List<Holder>
            {
                new Holder
                {
                    Name= "ناصر عباسی ",IdCode= "0063090597",IdType= 1,AcceptTransfer= 0,LastActionDate= string.Empty
                },
                new Holder
                {
                    Name= "زمان احمدی ",IdCode= "5399896011",IdType= 1,AcceptTransfer= 0,LastActionDate= string.Empty
                }
            };

            return new SuccessResponseModel
            {
                Amount = 1000000000020,
                BankCode = "57",
                BlockStatus = 0,
                BranchCode = "5702017",
                GiveBack = string.Empty,
                ChequeMedia = 1,
                ChequeStatus = 7,
                ChequeType = 1,
                Currency = 1,
                CurTransferDescription = string.Empty,
                CurTransferReason = string.Empty,
                Description = " توضیحات چک ",
                DueDate = "13980725",
                FromIban = "IR520570020102000142136001",
                GuaranteeStatus = 1,
                Holders = holders,
                Locked = 0,
                Reason = "POSA",
                SayadId = "4652000001060860",
                SerialNo = "0010214",
                SeriesNo = "1500"
            };
        }


        #endregion
    }
}
