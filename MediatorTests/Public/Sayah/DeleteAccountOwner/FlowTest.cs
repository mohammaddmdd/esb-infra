using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayah.DeleteAccountOwner
{
    public class FlowTest : MediatorInitializer<Mediator.Sayah.DeleteAccountOwner.Mediator>
    {
        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": ""2001099700411454"",
                                                                    ""AccountOwnerType"": ""1"",
                                                                    ""NationalId"": ""0073663255"",
                                                                    ""LegalId"": ""1"",
                                                                    ""DeleteDate"": ""13991120""
                                                                }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body> 
                            <DeleteAccountOwnerResponse xmlns=""http://tempuri.org/"">  
                                <DeleteAccountOwnerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                    <a:Errors/>        
                                    <a:HasError>false</a:HasError>             
                                    <a:ReturnValue>true</a:ReturnValue>                  
                                </DeleteAccountOwnerResult>                  
                            </DeleteAccountOwnerResponse>                  
                        </s:Body>
                        </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_FollowCodeEmpty_1038()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": """",
                                                                    ""AccountOwnerType"": ""1"",
                                                                    ""NationalId"": ""0073663255"",
                                                                    ""LegalId"": ""1"",
                                                                    ""DeleteDate"": ""13991120""
                                                                }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_BankCodeEmpty_1038()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": """",
                                                                    ""FollowCode"": ""2001099700411454"",
                                                                    ""AccountOwnerType"": ""1"",
                                                                    ""NationalId"": """",
                                                                    ""LegalId"": ""1"",
                                                                    ""DeleteDate"": ""13991120""
                                                                }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_DeleteDateIsInvalid_1038()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": ""2001099700411454"",
                                                                    ""AccountOwnerType"": ""1"",
                                                                    ""NationalId"": ""0073663255"",
                                                                    ""LegalId"": ""1"",
                                                                    ""DeleteDate"": ""139911200""
                                                                }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_CustomerNotFound()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": ""20010997004114540"",
                                                                    ""AccountOwnerType"": ""1"",
                                                                    ""NationalId"": ""0073663255"",
                                                                    ""LegalId"": ""1"",
                                                                    ""DeleteDate"": ""13991120""
                                                                }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                            <DeleteAccountOwnerResponse xmlns=""http://tempuri.org/"">
                                                                <DeleteAccountOwnerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                    <a:Errors>
                                                                        <a:Error>
                                                                            <a:ErrorCd>103</a:ErrorCd>
                                                                            <a:ErrorDsc>مشتری یافت نشد</a:ErrorDsc>
                                                                        </a:Error>
                                                                    </a:Errors>
                                                                    <a:HasError>true</a:HasError>
                                                                    <a:ReturnValue>false</a:ReturnValue>
                                                                </DeleteAccountOwnerResult>
                                                            </DeleteAccountOwnerResponse>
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
                                                                    ""FollowCode"": ""20010997004114545"",
                                                                    ""AccountOwnerType"": ""1"",
                                                                    ""NationalId"": ""0073663255"",
                                                                    ""LegalId"": ""1"",
                                                                    ""DeleteDate"": ""13991120""
                                                                }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                            <DeleteAccountOwnerResponse xmlns=""http://tempuri.org/"">
                                                                <DeleteAccountOwnerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                    <a:Errors>
                                                                        <a:Error>
                                                                            <a:ErrorCd>102</a:ErrorCd>
                                                                            <a:ErrorDsc>کد بانک مربوط به شما نمی باشد</a:ErrorDsc>
                                                                        </a:Error>
                                                                    </a:Errors>
                                                                    <a:HasError>true</a:HasError>
                                                                    <a:ReturnValue>false</a:ReturnValue>
                                                                </DeleteAccountOwnerResult>
                                                            </DeleteAccountOwnerResponse>
                                                        </s:Body>
                                                    </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidAccountOwnerType()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""BankCode"": ""57"",
                                                                    ""FollowCode"": ""2001099700411454"",
                                                                    ""AccountOwnerType"": ""1"",
                                                                    ""NationalId"": ""0073663255"",
                                                                    ""LegalId"": ""1"",
                                                                    ""DeleteDate"": ""13991120""
                                                                }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                        <s:Body>
                                                            <DeleteAccountOwnerResponse xmlns=""http://tempuri.org/"">
                                                                <DeleteAccountOwnerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                    <a:Errors>
                                                                        <a:Error>
                                                                            <a:ErrorCd>11</a:ErrorCd>
                                                                            <a:ErrorDsc>accountOwnerType</a:ErrorDsc>
                                                                        </a:Error>
                                                                    </a:Errors>
                                                                    <a:HasError>true</a:HasError>
                                                                    <a:ReturnValue>false</a:ReturnValue>
                                                                </DeleteAccountOwnerResult>
                                                            </DeleteAccountOwnerResponse>
                                                        </s:Body>
                                                    </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
