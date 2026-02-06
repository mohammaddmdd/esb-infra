using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayah.AddAccountOwner
{
    public class FlowTest : MediatorInitializer<Mediator.Sayah.AddAccountOwner.Mediator>
    {
        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": ""2001099200430498"",
                                                                    ""Customer"": {
                                                                                    ""CustomerType"": ""1"",
                                                                                    ""NationalCd"": ""0073553255"",
                                                                                    ""LegalId"": ""0"",
                                                                                    ""ShahabCd"": ""1000000073553250"",
                                                                                    ""Sex"": ""2"",
                                                                                    ""SpecialCases"": ""1""
                                                                                }
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                      <s:Body> 
                                                         <AddAccountOwnerResponse xmlns=""http://tempuri.org/"">  
                                                             <AddAccountOwnerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                                                <a:Errors/>        
                                                                <a:HasError>false</a:HasError>             
                                                                <a:ReturnValue>true</a:ReturnValue>                  
                                                             </AddAccountOwnerResult>                  
                                                         </AddAccountOwnerResponse>                  
                                                      </s:Body>
                                                   </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_CustomerTypeEmpty_1038()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": ""2001099200430498"",
                                                                    ""Customer"": {
                                                                                    ""CustomerType"": """",
                                                                                    ""NationalCd"": ""0073553255"",
                                                                                    ""LegalId"": ""0"",
                                                                                    ""ShahabCd"": ""1000000073553250"",
                                                                                    ""Sex"": ""2"",
                                                                                    ""SpecialCases"": ""1""
                                                                                }
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }


        [Fact]
        public async Task Mediator_BankCodeInvalid_1038()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": """",
                                                                    ""FollowCode"": ""2001099200430498"",
                                                                    ""Customer"": {
                                                                                    ""CustomerType"": ""1"",
                                                                                    ""NationalCd"": ""0073553255"",
                                                                                    ""LegalId"": ""0"",
                                                                                    ""ShahabCd"": ""1000000073553250"",
                                                                                    ""Sex"": ""2"",
                                                                                    ""SpecialCases"": ""1""
                                                                                }
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_ErrorInFollowCode()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": ""20010992004304980"",
                                                                    ""Customer"": {
                                                                                    ""CustomerType"": ""1"",
                                                                                    ""NationalCd"": ""0073553255"",
                                                                                    ""LegalId"": ""0"",
                                                                                    ""ShahabCd"": ""1000000073553250"",
                                                                                    ""Sex"": ""2"",
                                                                                    ""SpecialCases"": ""1""
                                                                                }
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                            <AddAccountOwnerResponse xmlns = ""http://tempuri.org/"">
                                                                <AddAccountOwnerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                    <a:Errors>
                                                                        <a:Error>
                                                                            <a:ErrorCd>105</a:ErrorCd>
                                                                            <a:ErrorDsc>حساب با این شماره پیگیری یافت نشد</a:ErrorDsc>
                                                                        </a:Error>
                                                                    </a:Errors>
                                                                    <a:HasError>true</a:HasError>
                                                                    <a:ReturnValue>false</a:ReturnValue>
                                                                </AddAccountOwnerResult>
                                                            </AddAccountOwnerResponse>
                                                        </s:Body>
                                                   </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidFollowCode()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": ""0"",
                                                                    ""Customer"": {
                                                                                    ""CustomerType"": ""1"",
                                                                                    ""NationalCd"": ""0073553255"",
                                                                                    ""LegalId"": ""0"",
                                                                                    ""ShahabCd"": ""1000000073553250"",
                                                                                    ""Sex"": ""2"",
                                                                                    ""SpecialCases"": ""1""
                                                                                }
                                                                    }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                            <AddAccountOwnerResponse xmlns=""http://tempuri.org/"">
                                                                <AddAccountOwnerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                    <a:Errors>
                                                                        <a:Error>
                                                                            <a:ErrorCd>11</a:ErrorCd>
                                                                            <a:ErrorDsc>FollowCode</a:ErrorDsc>
                                                                        </a:Error>
                                                                    </a:Errors>
                                                                    <a:HasError>true</a:HasError>
                                                                    <a:ReturnValue>false</a:ReturnValue>
                                                                </AddAccountOwnerResult>
                                                            </AddAccountOwnerResponse>
                                                        </s:Body>
                                                   </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidNationalCode()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": ""2001099200430498"",
                                                                    ""Customer"": {
                                                                                    ""CustomerType"": ""1"",
                                                                                    ""NationalCd"": ""00735532550"",
                                                                                    ""LegalId"": ""0"",
                                                                                    ""ShahabCd"": ""1000000073553250"",
                                                                                    ""Sex"": ""2"",
                                                                                    ""SpecialCases"": ""1""
                                                                                }
                                                                    }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                            <AddAccountOwnerResponse xmlns=""http://tempuri.org/"">
                                                                <AddAccountOwnerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                        <a:Errors>
                                                                            <a:Error>
                                                                                <a:ErrorCd>11</a:ErrorCd>
                                                                                <a:ErrorDsc>NationalCd</a:ErrorDsc>
                                                                            </a:Error>
                                                                        </a:Errors>
                                                                    <a:HasError>true</a:HasError>
                                                                    <a:ReturnValue>false</a:ReturnValue>
                                                                </AddAccountOwnerResult>
                                                            </AddAccountOwnerResponse>
                                                        </s:Body>
                                                   </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
