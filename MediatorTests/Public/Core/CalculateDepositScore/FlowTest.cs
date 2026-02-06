using FluentAssertions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CalculateDepositScore
{
    public class FlowTest : MediatorInitializer<Mediator.Core.CalculateDepositScore.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            var InstallmentAmount = Faker.RandomNumber.Next(0, 1000000000);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""Rate"":""0.2"",
	                                ""PreferRate"":""0"",
	                                ""Currency"":""IRR"",
	                                ""LoanTypeCode"":""9949"",
	                                ""EsCode"":""5"",
	                                ""LoanDuration"":""365"",
	                                ""PaymentType"":""INSTALLMENT"",
	                                ""DepositNumber"":""1.10.1357.2"",
                                    ""InstallmentAmount"":" + InstallmentAmount + "}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.TotalDepositScoreVO>
                                  <totalScore>872</totalScore>
                                  <rsCode>LO_01</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage></errorMessage>
                                  <responseTimeMillis>8735</responseTimeMillis>
                                  <requestDateTime>1399/05/20-09:43.19.028</requestDateTime>
                                  <responseDateTime>1399/05/20-09:43.27.763</responseDateTime>
                                </com.fanap.business.loan.valueobjects.TotalDepositScoreVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task IfPaymentTypeIsNotInstallment_AndInstallmentAmountIsEmpty_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""Rate"":""0.2"",
	                                ""PreferRate"":""0"",
	                                ""Currency"":""IRR"",
	                                ""LoanTypeCode"":""9949"",
	                                ""EsCode"":""5"",
	                                ""LoanDuration"":""365"",
	                                ""PaymentType"":""ALLINONESTEP"",
	                                ""DepositNumber"":""1.10.1357.2"",
                                    ""InstallmentAmount"":""""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.TotalDepositScoreVO>
                                  <totalScore>872</totalScore>
                                  <rsCode>LO_01</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage></errorMessage>
                                  <responseTimeMillis>8735</responseTimeMillis>
                                  <requestDateTime>1399/05/20-09:43.19.028</requestDateTime>
                                  <responseDateTime>1399/05/20-09:43.27.763</responseDateTime>
                                </com.fanap.business.loan.valueobjects.TotalDepositScoreVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task IfPaymentTypeIsNotInstallment_AndInstallmentAmountIsNonDecimal_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""Rate"":""0.2"",
	                                ""PreferRate"":""-1"",
	                                ""Currency"":""IRR"",
	                                ""LoanTypeCode"":""9950"",
	                                ""EsCode"":""5"",
	                                ""LoanDuration"":""365"",
	                                ""PaymentType"":""ALLINONESTEP"",
	                                ""DepositNumber"":""1.10.1357.2"",
                                    ""InstallmentAmount"":""Wrong Data""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task IfPaymentTypeIsInstallment_AndInstallmentAmountIsNonDecimal_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""Rate"":""0.2"",
	                                ""PreferRate"":""-1"",
	                                ""Currency"":""IRR"",
	                                ""LoanTypeCode"":""9950"",
	                                ""EsCode"":""5"",
	                                ""LoanDuration"":""365"",
	                                ""PaymentType"":""INSTALLMENT"",
	                                ""DepositNumber"":""1.10.1357.2"",
                                    ""InstallmentAmount"":""Wrong Data""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task IfPaymentTypeIsInstallment_InstallmentAmount_MustBeFilled()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""Rate"":""0.2"",
	                                ""PreferRate"":""-1"",
	                                ""Currency"":""IRR"",
	                                ""LoanTypeCode"":""9950"",
	                                ""EsCode"":""5"",
	                                ""LoanDuration"":""365"",
	                                ""PaymentType"":""INSTALLMENT"",
	                                ""DepositNumber"":""1.10.1357.2"",
                                    ""InstallmentAmount"":null}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                ""Rate"":""0.2"",
	                                ""PreferRate"":""-1"",
	                                ""Currency"":""IRR"",
	                                ""LoanTypeCode"":""9950"",
	                                ""EsCode"":""5"",
	                                ""LoanDuration"":""365"",
	                                ""PaymentType"":""INSTALLMENT"",
	                                ""DepositNumber"":""1.10.1357.2"",
                                    ""InstallmentAmount"": """"}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                              <rsCode>SERVICE_EXCEPTION</rsCode>
                              <transactionCode>-1</transactionCode>
                              <otherValues/>
                              <errorMessage>نوع تسهیلاتی با کد داده شده در سیستم موجود نمی باشد.</errorMessage>
                              <responseTimeMillis>124</responseTimeMillis>
                              <requestDateTime>1399/05/20-12:36.12.665</requestDateTime>
                              <responseDateTime>1399/05/20-12:36.12.789</responseDateTime>
                            </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
    }
}
