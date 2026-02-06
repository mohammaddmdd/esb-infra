//using System;
//using System.Collections.Generic;
//using System.Text;
//using UnitTest.Infrastructure;
//using System.Threading.Tasks;
//using Xunit;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using ServiceBus.ApiGateway.Core.Business.Helper;
//using ServiceBus.ApiGateway.Core.Business.Mediator;


//namespace MediatorTests.Public.Cms.Payment
//{
//    public class FlowTest : MediatorInitializer<global::Mediator.Cms.Payment.Mediator>
//    {

//        public static Dictionary<string, object> ValidData => GetValidData();

//        [Fact]
//        public async Task Mediator_Succeess()
//        {
//            DispatcherMessage.BodyBytes = ValidData.ToJson().ConvertToBytes();
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.cardaccount.CardAccountDetailInfoResponseVO>
//                                                      <rsCode>RequestIsDone</rsCode>
//                                                      <inputData>General</inputData>
//                                                      <message>عملیات درخواستی قبلا انجام شده است</message>
//                                                      <coreRSCode></coreRSCode>
//                                                    </com.fanap.ccms.valueobjects.service.response.cardaccount.CardAccountDetailInfoResponseVO>";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :2119", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//        [Theory]
//        [InlineData("CardPAN")]
//        [InlineData("CardPAN", "InValidNumber")]
//        [InlineData("Amount")]
//        [InlineData("DepositNumber")]
//        [InlineData("RefNumber")]
//        [InlineData("RefNumber", "InValidNumber")]
//        public async Task Mediator_EssentialParam_1038(string ParamName, object InvalidValue = null)
//        {
//            var request = ValidData;
//            if (InvalidValue == null)
//                request.Remove(ParamName);
//            else
//                request[ParamName] = InvalidValue;


//            DispatcherMessage.BodyBytes = request.ToJson().ConvertToBytes();

//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            });
//        }

//        private static Dictionary<string, object> GetValidData()
//        {
//            var result = new Dictionary<string, object>()
//            {
//                  { "CardPAN","5022296600000910"},
//                  { "Amount",10},
//                  { "DepositNumber","1.20.10055.1"},
//                  { "RefNumber","9887656756"}
//            };

//            return result;

//        }

//    }
//}
