using System;
using System.Collections.Generic;
using System.Text;
using UnitTest.Infrastructure;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace MediatorTests.Public.Core.ReceiveInstallmentPod
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.ReceiveInstallmentPod.Mediator>
    {

        public static Dictionary<string, object> ValidData => GetValidData();

        [Fact]
        public async Task Mediator_Succeess()
        {
            DispatcherMessage.BodyBytes = ValidData.ToJson().ConvertToBytes();
            DispatcherMessage.Client.Id = 3109;
            DispatcherMessage.Client.OrganizationCodes[0] = "1001";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<list>
                                      <com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                                        <number>1-1212-10045-16</number>
                                        <title>عبدالله نوراحمد-جعاله(تست ماشين حساب)(لطفا اصلاح نشود)nj</title>
                                        <installmentCount>1</installmentCount>
                                        <debtAmount>7583</debtAmount>
                                        <currencyName>ريال</currencyName>
                                        <currencySwiftCode>IRR</currencySwiftCode>
                                        <fileState>پرداخت تسهيلات</fileState>
                                        <fileStatus>GIVE_LOAN</fileStatus>
                                        <remainingMainAmount>7449</remainingMainAmount>
                                        <customerNumber>10045</customerNumber>
                                        <customerName>عبدالله نوراحمد</customerName>
                                        <installmentVOs>
                                          <com.fanap.business.loan.valueobjects.InstallmentVO>
                                            <isAfterDelivery>false</isAfterDelivery>
                                            <isOverUsance>false</isOverUsance>
                                            <isDoubtful>false</isDoubtful>
                                            <isPostPoned>false</isPostPoned>
                                            <amount>10521</amount>
                                            <interest>170</interest>
                                            <penalty>1822</penalty>
                                            <isPayed>false</isPayed>
                                            <paymentStatus>1</paymentStatus>
                                            <deliveryDate>1398/10/27</deliveryDate>
                                            <installmentPenalty>2484</installmentPenalty>
                                            <installmentNumber>1</installmentNumber>
                                            <lifeInsurance>0</lifeInsurance>
                                            <installmentPaymentVOs>
                                              <com.fanap.business.loan.valueobjects.InstallmentPaymentVO>
                                                <amount>81</amount>
                                                <interest>1</interest>
                                                <penalty>19</penalty>
                                                <date>1399/09/26</date>
                                                <paymentForType>دريافت قسط</paymentForType>
                                                <transactionCode>0.0.0.0:8080$451_1608128289131_admin_10.20.11.112_1</transactionCode>
                                              </com.fanap.business.loan.valueobjects.InstallmentPaymentVO>
                                              <com.fanap.business.loan.valueobjects.InstallmentPaymentVO>
                                                <amount>81</amount>
                                                <interest>1</interest>
                                                <penalty>19</penalty>
                                                <date>1399/09/27</date>
                                                <paymentForType>دريافت قسط</paymentForType>
                                                <transactionCode>0.0.0.0:8080$665_1608189647438_admin_10.20.11.112_1</transactionCode>
                                              </com.fanap.business.loan.valueobjects.InstallmentPaymentVO>
                                            </installmentPaymentVOs>
                                          </com.fanap.business.loan.valueobjects.InstallmentVO>
                                        </installmentVOs>
                                        <rsCode>LO_01</rsCode>
                                        <transactionCode>0.0.0.0:8080$665_1608189647438_admin_10.20.11.112_1</transactionCode>
                                        <otherValues/>
                                        <errorMessage></errorMessage>
                                        <responseTimeMillis>51806</responseTimeMillis>
                                        <requestDateTime>1399/09/27-10:50.05.772</requestDateTime>
                                        <responseDateTime>1399/09/27-10:50.57.578</responseDateTime>
                                      </com.fanap.business.loan.valueobjects.SearchLoanFileVO>
                                    </list>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Theory]
        [InlineData("FileNumber")]
        [InlineData("FileNumber","")]
        [InlineData("GlEntity")]
        [InlineData("GlEntity", "")]
        [InlineData("Type")]
        [InlineData("Type", "")]
        [InlineData("Amount")]
        [InlineData("TransactionId")]
        [InlineData("TransactionId", "InValid")]
        public async Task Mediator_EssentialParam_1038(string ParamName, object InvalidValue = null)
        {
            var request = ValidData;
            if (InvalidValue == null)
                request.Remove(ParamName);
            else
                request[ParamName] = InvalidValue;


            DispatcherMessage.BodyBytes = request.ToJson().ConvertToBytes();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        private static Dictionary<string, object> GetValidData()
        {
            var result = new Dictionary<string, object>()
            {
                {"FileNumber", "1-1212-10045-16"},
                {"GlEntity", "1.10.6364.1"},
                {"Type", "DEPOSIT"},
                {"Amount", 100},
                {"EffectiveDate", "1399/10/01"},
                {"Location", "CARD_LOAN_CREATE_LOCATION"},
                {"AssuranceSerial", new string[]{"29351"}},
                {"DeltaUsedCost", new int[] {500} },
                {"TransactionId", "C3109-Eca490c2850fe46b8b0c5d65624aead38-20201089999999999-3545"}
            };

            return result;

        }

    }
}
