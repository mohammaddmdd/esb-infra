using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetCardInformation
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.GetCardInformation.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }

        [Fact]
        public async Task Mediator_ValidRequestByExteraValue()
        {
            var mobile = "09127235099";
            var tid = "1234567897899";

            DispatcherMessage.SetExtraValue("CardHolderAuthReq", @"{
                                                                        ""TransactionId"":""" + tid + @""",
	                                                                    ""MobileNumber"":""" + mobile + @""",
	                                                                    ""CardNumber"":""5022291000000081""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardInfoVO>
                                                      <rsCode>Success</rsCode>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <inputData>General</inputData>
                                                      <coreRSCode></coreRSCode>
                                                      <customerFullName>علي عليزاده (سحر)</customerFullName>
                                                      <cardState>2</cardState>
                                                      <mainAccountNumber>1.100.10002.1</mainAccountNumber>
                                                      <accountType>0</accountType>
                                                      <nin>120637947</nin>
                                                      <address>محل کار - آذربايجان شرقي - بابل - ميرداماد - گلبرگ5 -   پلاک 6</address>
                                                      <mobile>09125467894</mobile>
                                                      <cardType>1</cardType>
                                                      <subsidiaryAccountNumbers/>
                                                      <cardOwnerCustomerNumber>10002</cardOwnerCustomerNumber>
                                                      <cardHolderCustomerNumber>10002</cardHolderCustomerNumber>
                                                      <issueDate>1397/09/19</issueDate>
                                                      <expireDate>1403/09/19</expireDate>
                                                      <isSupplementary>false</isSupplementary>
                                                      <branchName>آفريقا</branchName>
                                                      <branchCode>201</branchCode>
                                                      <pin2State>1</pin2State>
                                                      <pin2ValidationType>1</pin2ValidationType>
                                                      <cardGroupName>کارتهاي نقدي</cardGroupName>
                                                      <cardServiceProfileDesc>بدون محدوديت</cardServiceProfileDesc>
                                                      <passwordRetriedCount>0</passwordRetriedCount>
                                                      <changeStateCauseDesc>صدور کارت المثني</changeStateCauseDesc>
                                                      <feeProfileName>پروفايل کارمزد-سوده</feeProfileName>
                                                      <physicalCardState>8</physicalCardState>
                                                      <cardOwnerFullName>علي عليزاده</cardOwnerFullName>
                                                    </com.fanap.cms.service.valueobjects.CardInfoVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MainAccountNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("NationalCode")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MobileNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CardInformation")));
            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);

        }

        [Fact]
        public async Task Mediator_ValidRequestByBodyByteCardNumber()
        {
            var cardNumber = "5022291000000081";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""CardNumber"":""" + cardNumber + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardInfoVO>
                                                      <rsCode>Success</rsCode>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <inputData>General</inputData>
                                                      <coreRSCode></coreRSCode>
                                                      <customerFullName>علي عليزاده (سحر)</customerFullName>
                                                      <cardState>2</cardState>
                                                      <mainAccountNumber>1.100.10002.1</mainAccountNumber>
                                                      <accountType>0</accountType>
                                                      <nin>120637947</nin>
                                                      <address>محل کار - آذربايجان شرقي - بابل - ميرداماد - گلبرگ5 -   پلاک 6</address>
                                                      <mobile>09125467894</mobile>
                                                      <cardType>1</cardType>
                                                      <subsidiaryAccountNumbers/>
                                                      <cardOwnerCustomerNumber>10002</cardOwnerCustomerNumber>
                                                      <cardHolderCustomerNumber>10002</cardHolderCustomerNumber>
                                                      <issueDate>1397/09/19</issueDate>
                                                      <expireDate>1403/09/19</expireDate>
                                                      <isSupplementary>false</isSupplementary>
                                                      <branchName>آفريقا</branchName>
                                                      <branchCode>201</branchCode>
                                                      <pin2State>1</pin2State>
                                                      <pin2ValidationType>1</pin2ValidationType>
                                                      <cardGroupName>کارتهاي نقدي</cardGroupName>
                                                      <cardServiceProfileDesc>بدون محدوديت</cardServiceProfileDesc>
                                                      <passwordRetriedCount>0</passwordRetriedCount>
                                                      <changeStateCauseDesc>صدور کارت المثني</changeStateCauseDesc>
                                                      <feeProfileName>پروفايل کارمزد-سوده</feeProfileName>
                                                      <physicalCardState>8</physicalCardState>
                                                      <cardOwnerFullName>علي عليزاده</cardOwnerFullName>
                                                    </com.fanap.cms.service.valueobjects.CardInfoVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MainAccountNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("NationalCode")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MobileNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CardInformation")));
            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);

        }

        [Fact]
        public async Task Mediator_ValidRequestByBodyByteSourceCardNumber()
        {
            var sourceCardNumber = "5022291000000081";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""SourceCardNumber"":""" + sourceCardNumber + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardInfoVO>
                                                      <rsCode>Success</rsCode>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <inputData>General</inputData>
                                                      <coreRSCode></coreRSCode>
                                                      <customerFullName>علي عليزاده (سحر)</customerFullName>
                                                      <cardState>2</cardState>
                                                      <mainAccountNumber>1.100.10002.1</mainAccountNumber>
                                                      <accountType>0</accountType>
                                                      <nin>120637947</nin>
                                                      <address>محل کار - آذربايجان شرقي - بابل - ميرداماد - گلبرگ5 -   پلاک 6</address>
                                                      <mobile>09125467894</mobile>
                                                      <cardType>1</cardType>
                                                      <subsidiaryAccountNumbers/>
                                                      <cardOwnerCustomerNumber>10002</cardOwnerCustomerNumber>
                                                      <cardHolderCustomerNumber>10002</cardHolderCustomerNumber>
                                                      <issueDate>1397/09/19</issueDate>
                                                      <expireDate>1403/09/19</expireDate>
                                                      <isSupplementary>false</isSupplementary>
                                                      <branchName>آفريقا</branchName>
                                                      <branchCode>201</branchCode>
                                                      <pin2State>1</pin2State>
                                                      <pin2ValidationType>1</pin2ValidationType>
                                                      <cardGroupName>کارتهاي نقدي</cardGroupName>
                                                      <cardServiceProfileDesc>بدون محدوديت</cardServiceProfileDesc>
                                                      <passwordRetriedCount>0</passwordRetriedCount>
                                                      <changeStateCauseDesc>صدور کارت المثني</changeStateCauseDesc>
                                                      <feeProfileName>پروفايل کارمزد-سوده</feeProfileName>
                                                      <physicalCardState>8</physicalCardState>
                                                      <cardOwnerFullName>علي عليزاده</cardOwnerFullName>
                                                    </com.fanap.cms.service.valueobjects.CardInfoVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MainAccountNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("NationalCode")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MobileNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CardInformation")));
            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);

        }

        [Fact]
        public async Task Mediator_InValidCardNumber()
        {
            var sourceCardNumber = "6273531040160216";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""SourceCardNumber"":""" + sourceCardNumber + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardInfoVO>
                                                      <rsCode>InvalidInputData</rsCode>
                                                      <message>اطلاعات ورودي صحيح نیست</message>
                                                      <inputData>CardPAN</inputData>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.CardInfoVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MainAccountNumber")));
            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("NationalCode")));
            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MobileNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CardInformation")));
            Assert.Contains("RsCode:1675", response);
            Assert.Contains("IsSuccess:false", response);
        }

        [Fact]
        public async Task Mediator_InValidFormatCardNumber()
        {
            var sourceCardNumber = "5022291000000000";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""SourceCardNumber"":""" + sourceCardNumber + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardInfoVO>
                                                      <rsCode>BusinessException</rsCode>
                                                      <message>اطلاعات ورودي صحيح نیست</message>
                                                      <inputData>CardPAN</inputData>
                                                      <coreRSCode></coreRSCode>
                                                   </com.fanap.cms.service.valueobjects.CardInfoVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MainAccountNumber")));
            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("NationalCode")));
            Assert.True(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("MobileNumber")));
            Assert.False(string.IsNullOrEmpty(DispatcherMessage.GetExtraValue<string>("CardInformation")));
            Assert.Contains("RsCode:0", response);
            Assert.Contains("IsSuccess:false", response);
        }

        [Fact]
        public async Task Mediator_BadRequestInflow()
        {
            var sourceCardNumber = "";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""SourceCardNumber"":""" + sourceCardNumber + @"""	                                                                  
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_BadRequestOutflow()
        {
            var sourceCardNumber = "6104337847588405";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""CardNumber"":""" + sourceCardNumber + @"""	                                                                  
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO1>
                                                      <rsCode>EXCEPTION</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>NumberFormatException while trying to cast sd to Long for customerNumber</errorMessage>
                                                      <responseTimeMillis>8658</responseTimeMillis>
                                                      <requestDateTime>1399/05/08-15:23.38.339</requestDateTime>
                                                      <responseDateTime>1399/05/08-15:23.46.997</responseDateTime>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO1>";

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_IsSuccessForCashCard()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber': '5022291200000626'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardInfoVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <customerFullName>مسي مهورنششاهندس </customerFullName>
  <cardState>1</cardState>
  <mainAccountNumber>1.10.10019.5</mainAccountNumber>
  <accountType>0</accountType>
  <nin>10103679754</nin>
  <address>محل کارخانه - زنجان - زنجان - اينجا - اونجا -   پلاک 123</address>
  <mobile>09128695120</mobile>
  <cardType>1</cardType>
  <subsidiaryAccountNumbers/>
  <cardOwnerCustomerNumber>10019</cardOwnerCustomerNumber>
  <cardHolderCustomerNumber>10019</cardHolderCustomerNumber>
  <issueDate>1398/12/04</issueDate>
  <expireDate>2d7b60cb87fec48b61067dc54ec04c721bccaf9d6dba16e5baa90d3376b04fece8f5825e3e014bc15b1d32659466ebb4a4c0c3b784b1c9baee55d01a682359e9b9f91304aa3a9c9d7dad2caf032bafc050fefd8ef6eea0a2a4247ef2642d0415f233751a9c92f6153229740eb1645c76429dfc583984a285f6</expireDate>
  <isSupplementary>false</isSupplementary>
  <branchName>ستاد</branchName>
  <branchCode>1</branchCode>
  <pin2State>1</pin2State>
  <pin2ValidationType>3</pin2ValidationType>
  <cardGroupName>گروه کارت نقدي فريبا</cardGroupName>
  <cardServiceProfileDesc></cardServiceProfileDesc>
  <passwordRetriedCount>0</passwordRetriedCount>
  <changeStateCauseDesc>مطابق روالهاي عادي سيستم</changeStateCauseDesc>
  <feeProfileName></feeProfileName>
  <physicalCardState>3</physicalCardState>
  <cardOwnerFullName>مسي مهورنششاهندس </cardOwnerFullName>
  <CVV2>261a101a973d38e1cf865bae3d94018b22e8b04a90f1155f49c3e3a6e15765b8abee6936adfe26320ff1917aaf4afe5d3e34092a0d0e44f110f9973d3b8d542cb72455032a0713136b16af8ccce383fe6a42811d0abf43ad801260cbc89e8fb208f811e5992d60b0457081aea848bacbb4700352a8858ac4f7</CVV2>
</com.fanap.cms.service.valueobjects.CardInfoVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
        }


        [Fact]
        public async Task Mediator_IsSuccessForGiftCard()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber': '5022293100000029'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardInfoVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <customerFullName>علي لعيزلده</customerFullName>
  <cardState>2</cardState>
  <accountType>2</accountType>
  <nin>120637947</nin>
  <address>محل کار - آذربايجان شرقي - بابل - ميرداماد - گلبرگ5 -   پلاک 6</address>
  <mobile>09125467894</mobile>
  <cardType>3</cardType>
  <cardOwnerCustomerNumber></cardOwnerCustomerNumber>
  <cardHolderCustomerNumber>10002</cardHolderCustomerNumber>
  <issueDate>1397/09/19</issueDate>
  <expireDate>62e19a29f435e1fef9f95bc27169ca17011545763e3a94141f83e317eef7c89bd02bf10d9446a9aa70b77fc46a0409ea0f58b925fcc3d4bb70695faaf6c6e9d12b53f5cb7a1ac6ff6575e4b4eb5d97f0bcaaa18059886e73985ad34ae506f58731d63da374b89e927a9a820b42155523eab0faadf841a33ad7</expireDate>
  <creditLimit>300000.0</creditLimit>
  <openToBuy>300000.0</openToBuy>
  <isSupplementary>false</isSupplementary>
  <branchName>آفريقا</branchName>
  <branchCode>201</branchCode>
  <pin2State>1</pin2State>
  <pin2ValidationType>1</pin2ValidationType>
  <cardGroupName>کارتهاي هديه مبلغ دار</cardGroupName>
  <cardServiceProfileDesc></cardServiceProfileDesc>
  <passwordRetriedCount>0</passwordRetriedCount>
  <changeStateCauseDesc>ابطال مشتری</changeStateCauseDesc>
  <feeProfileName></feeProfileName>
  <physicalCardState>8</physicalCardState>
  <cardOwnerFullName></cardOwnerFullName>
  <CVV2>29f4a9a128bd4457c3dd4fbdfc7bf282e3098411bf1ef788e5c2800b69e4fc3acc850e5cd7bdd68f776a634009ae4cfe1628862ff63e7037980cc77bab6695bbb57eb2af22aa68a35fccbb46aa96783ef3b38e7e4f0e18395725fdf45e337a157903a34da33fa8d3a380645bf4b0a686156e9e307543805eb6</CVV2>
</com.fanap.cms.service.valueobjects.CardInfoVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
        }
    }
}
