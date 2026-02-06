using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.MatchingNationalCodeAndMobileNumber
{
    public class FlowTest : MediatorInitializer<Mediator.Core.MatchingNationalCodeAndMobileNumber.Start.Mediator>
    {
        public Mediator.Core.GetCustomerNumberByNationalId.Mediator Mediator1 => 
            (Mediator.Core.GetCustomerNumberByNationalId.Mediator)Activator.CreateInstance(typeof(Mediator.Core.GetCustomerNumberByNationalId.Mediator));

        public Mediator.Core.GetMobileNumByCustomerNum.Mediator Mediator2 =>
           (Mediator.Core.GetMobileNumByCustomerNum.Mediator)Activator.CreateInstance(typeof(Mediator.Core.GetMobileNumByCustomerNum.Mediator));

        public Mediator.Core.MatchingNationalCodeAndMobileNumber.Mediator Mediator3 =>
           (Mediator.Core.MatchingNationalCodeAndMobileNumber.Mediator)Activator.CreateInstance(typeof(Mediator.Core.MatchingNationalCodeAndMobileNumber.Mediator));


        [Fact]
        public async Task MatchingNationalCodeAndMobileNumber_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'NationalId':'0068505426',
                'MobileNumber':'09123068277',
                }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>CU_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues>
                                                        <entry>
                                                          <string>customerNumber</string>
                                                          <string>10071</string>
                                                        </entry>
                                                      </otherValues>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>18236</responseTimeMillis>
                                                      <requestDateTime>1399/04/26-11:26.18.053</requestDateTime>
                                                      <responseDateTime>1399/04/26-11:26.36.289</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = $@"<com.fanap.business.customer.valueobjects.SearchCustomerCellPhoneVO>
                                                      <cellPhoneNumber>09123068277</cellPhoneNumber>
                                                      <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
                                                      <rsCode>CU_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>22090</responseTimeMillis>
                                                      <requestDateTime>1399/04/26-11:45.00.083</requestDateTime>
                                                      <responseDateTime>1399/04/26-11:45.22.173</responseDateTime>
                                                    </com.fanap.business.customer.valueobjects.SearchCustomerCellPhoneVO>";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator3.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task MatchingNationalCodeAndMobileNumber_InvalidMobileNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'NationalId':'0068505426',
                'MobileNumber':'09123068277',
                }");

            DispatcherMessage.SetExtraValue("EnteredMobileNumber", "09122222222");
            await Mediator3.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task MatchingNationalCodeAndMobileNumber_InvalidNationalId()
        {
            //In Develop with multiple mediator
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'NationalId':'00',
                'MobileNumber':'09123068277',
                }");

            var mediator0 = new Mediator.Core.MatchingNationalCodeAndMobileNumber.Start.Mediator();
            await mediator0.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>CU_98</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>Ú©Ø¯ Ù…Ù„ÛŒ Ù…Ø´ØªØ±ÛŒ Ù†Ø§ Ù…Ø¹ØªØ¨Ø± Ø§Ø³Øª</errorMessage>
                                                      <responseTimeMillis>22573</responseTimeMillis>
                                                      <requestDateTime>1399/04/26-10:22.03.215</requestDateTime>
                                                      <responseDateTime>1399/04/26-10:22.25.788</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator1.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                        ""RsCode"": 1676,
                                                        ""Message"": ""کد ملی صحیح نمی باشد"",
                                                        ""IsSuccess"": false
                                                    }";


            Assert.Contains("RsCode : 1676", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task MatchingNationalCodeAndMobileNumber_ValidInput()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'NationalId':'0068505426',
                'MobileNumber':'09123068277',
                }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var nationalId = DispatcherMessage.GetExtraValue<string>("NationalId");
            var mobileNumber = DispatcherMessage.GetExtraValue<string>("EnteredMobileNumber");

            Assert.True(nationalId == "0068505426" && mobileNumber == "09123068277");
        }

        [Fact]
        public async Task MatchingNationalCodeAndMobileNumber_EmptyMobileNumber_RSCode1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'NationalId':'0068505426',
                'MobileNumber':'',
                }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

            DispatcherMessage.EndPointResponse = @"{
                                                        ""RsCode"": 1038,
                                                        ""Message"": ""اطلاعات ورودي اشتباه مي باشد."",
                                                        ""IsSuccess"": false
                                                    }";

            Assert.Contains("1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task MatchingNationalCodeAndMobileNumber_EmptyNationalId_RSCode1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'NationalId':'',
                'MobileNumber':'09123068278',
                }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

            DispatcherMessage.EndPointResponse = @"{
                                                        ""RsCode"": 1038,
                                                        ""Message"": ""اطلاعات ورودي اشتباه مي باشد."",
                                                        ""IsSuccess"": false
                                                    }";

            Assert.Contains("1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }


    }
}

