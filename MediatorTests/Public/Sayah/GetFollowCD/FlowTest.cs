using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayah.GetFollowCD
{
    public class FlowTest : MediatorInitializer<Mediator.Sayah.GetFollowCD.Mediator>
    {
        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        ""Customer"": {
                                        ""CustomerType"":""1"",
                                        ""NationalCd"":""0073553255"",
                                        ""LegalId"":""0"",
                                        ""ShahabCd"":""1000000073553250"",
                                        ""Sex"":""1"",
                                        ""SpecialCases"":""1""
                                       },
                        ""Account"": {
    	                                ""BankCode"":""57"",
    	                                ""AccountType"":""02""
                                     }
                                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                               <GetFollowCDResponse xmlns=""http://tempuri.org/"">
                                                                   <GetFollowCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                        <a:Errors/>
                                                                        <a:HasError>false</a:HasError>
                                                                        <a:ReturnValue>2001099200411448</a:ReturnValue>                  
                                                                    </GetFollowCDResult>
                                                               </GetFollowCDResponse>                  
                                                        </s:Body>
                                                    </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_CustomerTypeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        ""Customer"": {
                                        ""CustomerType"":"""",
                                        ""NationalCd"":""0073553255"",
                                        ""LegalId"":""0"",
                                        ""ShahabCd"":""1000000073553250"",
                                        ""Sex"":""1"",
                                        ""SpecialCases"":""1""
                                       },
                        ""Account"": {
    	                                ""BankCode"":""57"",
    	                                ""AccountType"":""02""
                                     }
                                        }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_NationalCdEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        ""Customer"": {
                                        ""CustomerType"":""1"",
                                        ""NationalCd"":"""",
                                        ""LegalId"":""0"",
                                        ""ShahabCd"":""1000000073553250"",
                                        ""Sex"":""1"",
                                        ""SpecialCases"":""1""
                                       },
                        ""Account"": {
    	                                ""BankCode"":""57"",
    	                                ""AccountType"":""02""
                                     }
                                        }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_NationalCodeIsInvalid_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        ""Customer"": {
                                        ""CustomerType"":""1"",
                                        ""NationalCd"":""00735532550"",
                                        ""LegalId"":""0"",
                                        ""ShahabCd"":""1000000073553250"",
                                        ""Sex"":""1"",
                                        ""SpecialCases"":""1""
                                       },
                        ""Account"": {
    	                                ""BankCode"":""57"",
    	                                ""AccountType"":""02""
                                     }
                                        }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_BankCodeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        ""Customer"": {
                                        ""CustomerType"":""1"",
                                        ""NationalCd"":""0073553255"",
                                        ""LegalId"":""0"",
                                        ""ShahabCd"":""1000000073553250"",
                                        ""Sex"":""1"",
                                        ""SpecialCases"":""1""
                                       },
                        ""Account"": {
    	                                ""BankCode"":"""",
    	                                ""AccountType"":""02""
                                     }
                                        }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_InvalidCustomerType()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        ""Customer"": {
                                        ""CustomerType"":""10"",
                                        ""NationalCd"":""0073553255"",
                                        ""LegalId"":""0"",
                                        ""ShahabCd"":""1000000073553250"",
                                        ""Sex"":""1"",
                                        ""SpecialCases"":""1""
                                       },
                        ""Account"": {
    	                                ""BankCode"":""57"",
    	                                ""AccountType"":""02""
                                     }
                                        }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                            <GetFollowCDResponse xmlns=""http://tempuri.org/"">
                                                                <GetFollowCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                    <a:Errors>
                                                                        <a:Error>
                                                                            <a:ErrorCd>11</a:ErrorCd>
                                                                            <a:ErrorDsc>CustomerType</a:ErrorDsc>
                                                                        </a:Error>
                                                                    </a:Errors>
                                                                    <a:HasError>true</a:HasError>
                                                                    <a:ReturnValue i:nil=""true""/>
                                                                </GetFollowCDResult>
                                                            </GetFollowCDResponse>
                                                        </s:Body>
                                                   </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidSexAndSpecialCases()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        ""Customer"": {
                                        ""CustomerType"":""1"",
                                        ""NationalCd"":""0073553255"",
                                        ""LegalId"":""0"",
                                        ""ShahabCd"":""1000000073553250"",
                                        ""Sex"":""10"",
                                        ""SpecialCases"":""10""
                                       },
                        ""Account"": {
    	                                ""BankCode"":""57"",
    	                                ""AccountType"":""02""
                                     }
                                        }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                            <GetFollowCDResponse xmlns =""http://tempuri.org/"">
                                                                <GetFollowCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                    <a:Errors>
                                                                        <a:Error>
                                                                            <a:ErrorCd>11</a:ErrorCd>
                                                                            <a:ErrorDsc>Sex</a:ErrorDsc>
                                                                        </a:Error>
                                                                        <a:Error>
                                                                            <a:ErrorCd>11</a:ErrorCd>
                                                                            <a:ErrorDsc>SpecialCases</a:ErrorDsc>
                                                                        </a:Error>
                                                                    </a:Errors>
                                                                    <a:HasError>true</a:HasError>
                                                                    <a:ReturnValue i:nil=""true""/>
                                                                </GetFollowCDResult>
                                                            </GetFollowCDResponse>
                                                        </s:Body>
                                                    </s:Envelope>
            ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidBankCode()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        ""Customer"": {
                                        ""CustomerType"":""1"",
                                        ""NationalCd"":""0073553255"",
                                        ""LegalId"":""0"",
                                        ""ShahabCd"":""1000000073553250"",
                                        ""Sex"":""1"",
                                        ""SpecialCases"":""1""
                                       },
                        ""Account"": {
    	                                ""BankCode"":""570"",
    	                                ""AccountType"":""02""
                                     }
                                        }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                            <GetFollowCDResponse xmlns=""http://tempuri.org/"">
                                                                <GetFollowCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                    <a:Errors>
                                                                        <a:Error>
                                                                            <a:ErrorCd>102</a:ErrorCd>
                                                                            <a:ErrorDsc>کد بانک مربوط به شما نمی باشد</a:ErrorDsc>
                                                                        </a:Error>
                                                                    </a:Errors>
                                                                    <a:HasError>true</a:HasError>
                                                                    <a:ReturnValue i:nil=""true""/>
                                                                </GetFollowCDResult>
                                                            </GetFollowCDResponse>
                                                        </s:Body>
                                                    </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
