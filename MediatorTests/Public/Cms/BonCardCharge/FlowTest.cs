using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.BonCardCharge
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.BonCardCharge.Mediator>
    {
        
        [Theory]
        [InlineData("", "61703847", "59", "[{'5022294700001904','50222912341234'}]", "[{'10','1000'}]", "1.9898.13542.15", 61703845, "1.1051.11760.1", 2, "12234234234")]
        [InlineData("10043", "61703847", "59", "", "[{'10','1000'}]", "1.9898.13542.15", 61703845, "1.1051.11760.1", 2, "12234234234")]
        [InlineData("10043", "61703847", "59", "[{'5022294700001904','50222912341234'}]", "", "1.9898.13542.15", 61703845, "1.1051.11760.1", 2, "12234234234")]
        [InlineData("10043", "61703847", "59", "[{'5022294700001904','50222912341234'}]", "[{'10','1000'}]", "", 61703845, "1.1051.11760.1", 2, "12234234234")]
        [InlineData("10043", "61703847", "59", "[{'5022294700001904','50222912341234'}]", "[{'10','1000'}]", "1.9898.13542.15", 61703845, "1.1051.11760.1", 2, "12234234234")]
        [InlineData("10043", "61703847", "59", "[{'5022294700001904','50222912341234'}]", "[{'10','1000'}]", "1.9898.13542.15", null, "", 2, "12234234234")]
        [InlineData("10043", "", "", "[{'5022294700001904','50222912341234'}]", "[{'10','1000'}]", "1.9898.13542.15", 61703845, "1.1051.11760.1", 2, "12234234234")]
        [InlineData("10043", "61703847", "59", "[{'5022294700001904','50222912341234'}]", "[{'10','1000'}]", "1.9898.13542.15", 61703845, "1.1051.11760.1", 2, "")]

        public async Task BonCardCharge_WhenInputIsInvalid_ReturnUnsuccessResult(string customerNumber, string organizationId, string organizationCode, string cardNumbers, string amounts, string depositNumber, long? routingAccountId, string routingAccountNumber, int? feePayType, string payFeeAccountNumber)
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                ""CustomerNumber"": ""{customerNumber}"",
                                                                ""OrganizationId"": ""{organizationId}"",
                                                                ""OrganizationCode"": ""{organizationCode}"",
                                                                ""CardNumbers"": ""{cardNumbers}"",
                                                                ""Amounts"": {amounts},
                                                                ""DepositNumber"": {depositNumber},
                                                                ""RoutingAccountId"": {routingAccountId},
                                                                ""RoutingAccountNumber"": {routingAccountNumber},
                                                                ""FeePayType"": {feePayType},
                                                                ""PayFeeAccountNumber"": {payFeeAccountNumber},
                                                            }}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task BonCardCharge_WhenInputIsValid_ReturnSuccessResult()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
             ""CustomerNumber"":""10044"",
             ""OrganizationId"":""702387"",
             ""OrganizationCode"":""59"",
             ""CardNumbers"":[""5022294000005811"",""5022294000003600""],
             ""Amounts"":[""10"",""20""], 
             ""DepositNumber"":""1.10.2010.2"",
             ""RoutingAccountId"":702385,
             ""RoutingAccountNumber"":""1.1051.11760.1"",
             ""PayFeeAccountNumber"":""3453453"",
             ""FeePayType"":2,
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                          <rsCode>Success</rsCode>
                          <message>عمليات با موفقيت انجام شد</message>
                          <inputData>General</inputData>
                          <coreRSCode></coreRSCode>
                        </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:true", response);
        }

        [Fact]
        public async Task BonCardCharge_WhenCustomerNumberIsInvalid_ReturnUnsuccessResult()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
             ""CustomerNumber"":""12"",
             ""OrganizationId"":""702387"",
             ""OrganizationCode"":""59"",
             ""CardNumbers"":[""5022294000005811"",""5022294000003600""],
             ""Amounts"":[""10"",""20""], 
             ""DepositNumber"":""1.10.2010.2"",
             ""RoutingAccountId"":702385,
             ""RoutingAccountNumber"":""1.1051.11760.1"",
             ""PayFeeAccountNumber"":""3453453"",
             ""FeePayType"":2,
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                          <rsCode>InvalidInputData</rsCode>
                          <message>اطلاعات ورودي صحيح نیست</message>
                          <inputData>General</inputData>
                          <coreRSCode></coreRSCode>
                        </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:false", response);

        }

        [Fact]
        public async Task BonCardCharge_WhenCardNumberListIsGreaterThanMaximumAllowed_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
             ""CustomerNumber"":""12"",
             ""OrganizationId"":""702387"",
             ""CardNumbers"":[""5022294000005811"",""5022294000003600"","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""","""",""""],
             ""Amounts"":[""10"",""20""], 
             ""DepositNumber"":""1.10.2010.2"",
             ""RoutingAccountId"":702385
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:false", response);
            Assert.Contains("RsCode:15", response);

        }
    }
}
