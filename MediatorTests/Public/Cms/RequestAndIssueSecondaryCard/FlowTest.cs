using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.RequestAndIssueSecondaryCard
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.RequestAndIssueSecondaryCard.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
        }

        [Fact]
        public async Task Mediator_valiData_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                        ""CardNumber"":""5022291200003125"", 
                            ""RequestCause"":""2"",
                            ""DepositNumber"":""1.9898.13542.25"",
                            ""FileDesc"":""test"",
                            ""PayType"":""WithdrawalDeposit"",
                            ""ApplyFeeDiscount"":""true"",
                            ""AppliedFeeAmount"":11,
                            ""DiscountDesc"":""213"",
                            ""DiscountCause"":""Colleague"",
                            ""AdditionalField"":""qwert"",
                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",}");
            DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.EmbossFileResponseVO>
                                  <rsCode>Success</rsCode>
                                  <message>عمليات با موفقيت انجام شد</message>
                                  <inputData>General</inputData>
                                  <coreRSCode></coreRSCode>
                                  <PAN__PART1>5022</PAN__PART1>
                                  <PAN__PART2>2912</PAN__PART2>
                                  <PAN__PART3>0000</PAN__PART3>
                                  <PAN__PART4>3166</PAN__PART4>
                                  <CVV2>3a0e4caac240b609fd5d55a9dbe018aa6d468de6b51609ac3a8fa4e48022aab326a0e4df4e0a2ca6f22c088b237c825454248174867e95b766a4d5c954c6e47f2ed7362a11017b81519feb62b3ed98ffb0dcc7570cda80746f7205712160c30621ecb1e88e4fe41f0e6ecdbcd3700cea7f43b84d384474a5c259bd4d67fb9547</CVV2>
                                  <track1>1bc86ae50fee75e36ac5e6b5ed16b59c3c6c39e9f670c4b350bbd523b081e3eeeb27fdde228e8dace15254a0eb6fd5027bbb7165a52e13dd9e4d89ecbcfc7322f95ba8e3dacde92a8cce742683601383edb0a98229837f45f1d07cf794d14f0b3c1d8e3f575d8ac87609e404cd55d0814b8c9f953dbab335bade63e4f45a58d3</track1>
                                  <track2>5d96596f2ebd9637d27691449e9073c367a4ca80c06b0af38b839b103463e0a4e3b2a2f5176fe3edd5c55358fac2f381490af8c4250a9b0ada9c3f52ce93e6a256c6b89cbd471f2e8c4816be93fbf4a894f705a79fc006301fb6f629f047f8a30983083bd8ef780af5f9d0ce0a46d85ae5e17851fd27c04a427c86d5fa6ddcb7</track2>
                                  <track3>2a39fa3e528862c734fdfe42c09125ad6fc6d5b81a2ee3f501d01d8b1072bbbc82cba2c1ede5dee0df96980de1e169b46f128e1d629d526c77caabcaa5864c53db12a809fbc6dfe63ded1071a7356fe9fe8d4ce6172a8a898312b0fa39728ae8e9a514a5c937f14a539da3f90fed25bd383fe710db9516948087b6f8e65859fd</track3>
                                  <issueDate>1399/06/22</issueDate>
                                  <expireDate>00/06</expireDate>
                                  <branchCode>995</branchCode>
                                  <branchName>کارت</branchName>
                                  <track1AdditionalField></track1AdditionalField>
                                  <track3AdditionalField></track3AdditionalField>
                                  <PAN>5022291200003166</PAN>
                                  <CRN>1</CRN>
                                  <CRMNO>qwert</CRMNO>
                                  <cifNO>13542</cifNO>
                                  <englishName> </englishName>
                                  <persianName>حميده اردستاني</persianName>
                                  <nationalId>62447254</nationalId>
                                  <address></address>
                                  <cardGroupName>گروه کارت نقدي فريبا</cardGroupName>
                                  <docNumbers>
                                    <string>0.0.0.0:8080$333_1599917447672_99990002_Internet Banking_995</string>
                                  </docNumbers>
                                </com.fanap.cms.service.valueobjects.EmbossFileResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvaliData_InvalidCardStatus()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                        ""CardNumber"":""5022291200003125"", 
                            ""RequestCause"":""1"",
                            ""DepositNumber"":""1.9898.13542.25"",
                            ""FileDesc"":""test"",
                            ""PayType"":""WithdrawalDeposit"",
                            ""ApplyFeeDiscount"":""true"",
                            ""AppliedFeeAmount"":11,
                            ""DiscountDesc"":""213"",
                            ""DiscountCause"":""Colleague"",
                            ""AdditionalField"":""qwert"",
                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",}");
            DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.EmbossFileResponseVO>
                                                      <rsCode>InvalidInputData</rsCode>
                                                      <message>وضعيت کارت معتبر نمي باشد</message>
                                                      <inputData>CardState</inputData>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.EmbossFileResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task Mediator_InvaliData_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                        ""CardNumber"":""5022291200003125"", 
                            ""RequestCause"":""1"",
                            ""DepositNumber"":""1.9898.13542.25"",
                            ""FileDesc"":""test"",
                            ""PayType"":""WithdrawalDeposit"",
                            ""ApplyFeeDiscount"":""true"",
                            ""AppliedFeeAmount"":11,
                            ""DiscountDesc"":""213"",
                            ""DiscountCause"":""Colleague"",
                            ""AdditionalField"":""qwert"",
                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",}");
            DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO1>
                                                      <rsCode>EXCEPTION</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>NumberFormatException while trying to cast sd to Long for customerNumber</errorMessage>
                                                      <responseTimeMillis>8658</responseTimeMillis>
                                                      <requestDateTime>1399/06/23-15:23.38.339</requestDateTime>
                                                      <responseDateTime>1399/06/23-15:23.46.997</responseDateTime>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO1>";


            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        //[Fact]
        //public async Task Mediator_invalidTransactionId_Unsuccess()
        //{
        //    DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
        //                 ""CardNumber"":""5022291200003125"", 
        //                    ""RequestCause"":""CardSteal"",
        //                    ""DepositNumber"":""1.9898.13542.25"",
        //                    ""FileDesc"":""test"",
        //                    ""PayType"":""WithdrawalDeposit"",
        //                    ""ApplyFeeDiscount"":""true"",
        //                    ""AppliedFeeAmount"":11,
        //                    ""DiscountDesc"":""213"",
        //                    ""DiscountCause"":""Colleague"",
        //                    ""AdditionalField"":""qwert"",
        //                    ""TransactionId"":""C5000-E745de5282e164df59b9b4989bd244ea0-2554"",}");
        //    DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();

        //    await Assert.ThrowsAsync<MediatorException>(async () =>
        //    {
        //        await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

        //    });

        //}

        [Fact]
        public async Task Mediator_InvalidRequestData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                        ""CardNumber"":"""", 
                            ""RequestCause"":""1"",
                            ""DepositNumber"":""1.9898.13542.25"",
                            ""FileDesc"":""test"",
                            ""PayType"":""WithdrawalDeposit"",
                            ""ApplyFeeDiscount"":""true"",
                            ""AppliedFeeAmount"":11,
                            ""DiscountDesc"":""213"",
                            ""DiscountCause"":""Colleague"",
                            ""AdditionalField"":""qwert"",
                            ""TransactionId"":""C5000-E745de5282e164df59b9b4989bd244ea0-2554"",}");
            DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }

        [Fact]
        public async Task Mediator_HasNoAccess_UnSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                        ""CardNumber"":""5022291200003125"", 
                            ""RequestCause"":""2"",
                            ""DepositNumber"":""1.9898.13542.25"",
                            ""FileDesc"":""test"",
                            ""PayType"":""WithdrawalDeposit"",
                            ""ApplyFeeDiscount"":""true"",
                            ""AppliedFeeAmount"":11,
                            ""DiscountDesc"":""213"",
                            ""DiscountCause"":""Colleague"",
                            ""AdditionalField"":""qwert"",
                            ""TransactionId"":""C5163-E745de5282e164df59b9b4989bd244ea0-2554"",}");
            DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                          <rsCode>SecurityException</rsCode>
                                          <message>اين کاربر مجوز استفاده از اين سرويس را ندارد</message>
                                          <inputData>General</inputData>
                                          <coreRSCode></coreRSCode>
                                        </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("اين کاربر مجوز استفاده", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
