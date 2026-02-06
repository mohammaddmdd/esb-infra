using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Options;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.CardHolderAuthenticationStart
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.CardHolderAuthenticationStart.Mediator>
    {
       
        [Fact]
        public async Task Mediator_ValidRequest()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""09396899594"",
	                                                                    ""sourcePAN"":"""+ sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("CardHolderAuthReq"));
        }

        [Fact]
        public async Task Mediator_ExteraParams()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""test"":""123"",
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""09396899594"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_DifferentDataTypParams()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{                                                                        
                                                                        ""trackingNumber"":1234567897899,
	                                                                    ""cellphoneNumber"":""09396899594"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        #region TrackingNumberTest

        [Fact]
        public async Task Mediator_BadRequest_EmptyParamTrackingNumber()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":"""",
	                                                                    ""cellphoneNumber"":""09127235099"",
	                                                                   ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:1", response);
            Assert.Contains(@"referenceName:trackingNumber", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_DataOutsideRangeTrackingNumberLowlength()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""123456"",
	                                                                    ""cellphoneNumber"":""09127235099"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:17", response);
            Assert.Contains(@"referenceName:trackingNumber", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_DataOutsideRangeTrackingNumberLonglength()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""012345678901234567890123456789012345678901234567890123456789012345678910123456789012345678910"",
	                                                                    ""cellphoneNumber"":""09127235099"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:17", response);
            Assert.Contains(@"referenceName:trackingNumber", response);
        }


        #endregion

        #region CellphoneNumberTest

        [Fact] 
        public async Task Mediator_BadRequest_EmptyParamCellphoneNumber()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":"""",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:1", response);
            Assert.Contains(@"referenceName:cellphoneNumber", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_DataOutsideRangeCellphoneNumberLowlength()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""09396"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:17", response);
            Assert.Contains(@"referenceName:cellphoneNumber", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_DataOutsideRangeCellphoneNumberLonglength()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""091218750999"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:17", response);
            Assert.Contains(@"referenceName:cellphoneNumber", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_CellphoneNumberStartsWith()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""01127235099"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:2", response);
            Assert.Contains(@"referenceName:cellphoneNumber", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_CellphoneNumberNotNumber()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""ab121875099"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:2", response);
            Assert.Contains(@"referenceName:cellphoneNumber", response);
        }


        #endregion

        #region SourcePANTest

        [Fact]
        public async Task Mediator_BadRequest_EmptyParamSourcePAN()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":"""",
	                                                                    ""cellphoneNumber"":""09396899594"",
	                                                                    ""sourcePAN"":""""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:1", response);
            Assert.Contains(@"referenceName:sourcePAN", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_DataOutsideRangeSourcePANLowlength()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"];
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""09127235099"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:17", response);
            Assert.Contains(@"referenceName:sourcePAN", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_DataOutsideRangeSourcePANLonglength()
        {
            var sourcePAN = SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] + 1000000081000000;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""09396899594"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:17", response);
            Assert.Contains(@"referenceName:sourcePAN", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_SourcePANStartsWith()
        {
            var sourcePAN = "654321" + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""09127235099"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:5", response);
            Assert.Contains(@"referenceName:sourcePAN", response);
        }

        [Fact]
        public async Task Mediator_InValidRequest_SourcePANNotNumber()
        {
            var sourcePAN = "abcdef" + 1000000081;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""trackingNumber"":""1234567897899"",
	                                                                    ""cellphoneNumber"":""09127235099"",
	                                                                    ""sourcePAN"":""" + sourcePAN + @"""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:2", response);
            Assert.Contains(@"errorCode:2", response);
            Assert.Contains(@"referenceName:sourcePAN", response);
        }

        #endregion

    }
}
