
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using Mediator.IPG.ThidPartyPayment.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace MediatorTests.Public.Ipg.ThirdpartyPayment
{
    public class FlowTest : MediatorInitializer<global::Mediator.IPG.ThidPartyPayment.Mediator>
    {
        public static IEnumerable<object[]> ValidData => new RequestModelBuilder().GetValidInputs();
        public static IEnumerable<object[]> InvalidData => new RequestModelBuilder().GetInvalidInputs();
        public static IEnumerable<object[]> ValidDataForMobileAndTelephonTerminals => new RequestModelBuilder().GetValidInputsForMobileAndTelephone();

        [Theory]
        [MemberData(nameof(ValidData))]
        public async Task With_Valid_Inputs_And_SuccessResponse_From_Ipg_Result_Should_Be_SuccessFull(InputRequest model)
        {
            SetBodyBytesWith(model);
            SetEndPointModel(DispatcherMessage);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            SetSuccessEndPointResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(ValidData))]
        public async Task With_Valid_Inputs_And_Unsuccess_Response_From_Ipg_Result_Should_Be_SuccessFull(InputRequest model)
        {
            SetBodyBytesWith(model);
            SetEndPointModel(DispatcherMessage);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            SetUnsuccessEndPointResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.DoesNotContain("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(ValidDataForMobileAndTelephonTerminals))]
        public async Task If_TerminalType_Is_Mobile_Or_USSD_Or_Telephone_Some_Inputes_Can_Be_Null(InputRequest model)
        {
            SetBodyBytesWith(model);
            SetEndPointModel(DispatcherMessage);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            SetSuccessEndPointResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(InvalidData))]
        public async Task With_Invalid_Inputs_Result_Should_Be_UnsuccessFull(InputRequest model)
        {
            SetBodyBytesWith(model);
            SetEndPointModel(DispatcherMessage);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        #region Helper private methods


        private void SetEndPointModel(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointModel = new EndPointModel
            {
                EndPointUri = "test"
            };
        }
        private void SetBodyBytesWith(InputRequest model)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
	                                ""MerchantCode"":""{model.MerchantCode}"",
	                                ""TerminalCode"":""{model.TerminalCode}"",
	                                ""CardNumber"":""{model.CardNumber}"",
	                                ""Pin2"":""{model.Pin2}"",
	                                ""Cvv2"":""{model.Cvv2}"",
	                                ""ExpireMonth"":{model.ExpireMonth},
	                                ""ExpireYear"":{model.ExpireYear},
                                    ""Amount"" : ""{model.Amount}"",
                                    ""Company"" : ""{model.Company}"",
                                    ""Email"" : ""{model.Email}"",
                                    ""ClientIP"" : ""{model.ClientIP}"",
                                    ""Terminal"" : ""{model.Terminal}"",
                                    ""TransactionId"" : ""{model.TransactionId}"",
                                    ""TransactionDate"" : ""{model.TransactionDate}"",
                                    ""AppName"" : ""{model.AppName}"",
	                                ""CardHolderMobileNo"":""{model.CardHolderMobileNo}""}}");
        }

        private void SetSuccessEndPointResponse()
        {
            DispatcherMessage.EndPointResponse =
                @"<ActionResult xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns=""http://gateway.fanap.co.ir/"">
                      <IsSuccess>true</IsSuccess>
                      <ResultData xsi:type=""xsd:string"">کهریزک</ResultData>
                      <Message>عملیات با موفقیت انجام شد#The operation finished successfuly.</Message>
                      <SeqNumber></SeqNumber>
                      <RefrenceNumber>1213822</RefrenceNumber>
                      <TransDate>2020/10/12 16:01:57</TransDate>
                      <Result>Success</Result>
                    </ActionResult>";
        }

        private void SetUnsuccessEndPointResponse()
        {
            DispatcherMessage.EndPointResponse =
                //@"<ActionResult xmlns:xsd= ""http://www.w3.org/2001/XMLSchema "" xmlns:xsi= ""http://www.w3.org/2001/XMLSchema-instance "" xmlns= ""http://gateway.fanap.co.ir/ "">
                //      <IsSuccess>false</IsSuccess>
                //      <Message>متاسفانه، اطلاعات ارسال شده نامعتبر است</Message>
                //      <SeqNumber>0</SeqNumber>
                //      <RefrenceNumber>0</RefrenceNumber>
                //      <Result>Unknown</Result>
                //    </ActionResult>";
                @"<ActionResult xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns=""http://gateway.fanap.co.ir/"">
<IsSuccess>false</IsSuccess>
 
<Message>Unfortunately,sent data is not
valid.</Message>
<SeqNumber>0</SeqNumber>
<RefrenceNumber>0</RefrenceNumber>
<Result>Unknown</Result>
</ActionResult>";
        }

        #endregion
    }
}
