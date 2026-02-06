using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetCardAccountDetailInfoV2
{
   public class FlowTest: MediatorInitializer<Mediator.Cms.GetCardAccountDetailInfoV2.Mediator>
    {
        [Fact]
        public async Task Mediator_validData_Success()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022296000005543"", 
	""ViewDetailType"":2}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.cardaccount.CardAccountDetailInfoResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <creditLimit>2.0E7</creditLimit>
  <openToBuy>1.999E7</openToBuy>
  <mainDebitAmt>0.0</mainDebitAmt>
  <feeDebitAmt>0.0</feeDebitAmt>
  <interestDebitAmt>600.0</interestDebitAmt>
  <suspendDebitAmt>0.0</suspendDebitAmt>
  <totalDebitAmt>600.0</totalDebitAmt>
  <expireDate>1400/10/30</expireDate>
  <usedAmount>10000.0</usedAmount>
  <cardState>1</cardState>
  <cardStateCaption>فعال</cardStateCaption>
  <cardAccountState>9</cardAccountState>
  <cardAccountStateCaption>بسته</cardAccountStateCaption>
  <mainFacilityAmt>10000.0</mainFacilityAmt>
  <interestFacilityAmt>464.0</interestFacilityAmt>
  <surchargeFacilityAmt>0.0</surchargeFacilityAmt>
  <totalFacilityAmt>10464.0</totalFacilityAmt>
  <discountAmount>0.0</discountAmount>
  <totalPayableAmount>11064.0</totalPayableAmount>
  <totalPayableAmountWithoutDiscount>11064.0</totalPayableAmountWithoutDiscount>
  <lastStatementTotalDebitAndTotalInstallmentAmt>600.0</lastStatementTotalDebitAndTotalInstallmentAmt>
  <nextStatementTotalDebitAndTotalInstallmentAmt>2600.0</nextStatementTotalDebitAndTotalInstallmentAmt>
  <facilityAccountDetailList>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityAccountServiceVO>
      <accountNumber>1-5300-10074-94</accountNumber>
      <installmentDetailList>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>917.0</mainDebitAmount>
          <interestAmount>83.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1000.0</totalAmount>
          <remainedMainDebitAmount>917.0</remainedMainDebitAmount>
          <remainedInterestAmount>83.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1000.0</remainedTotalAmount>
          <dueDate>1400/01/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>925.0</mainDebitAmount>
          <interestAmount>75.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1000.0</totalAmount>
          <remainedMainDebitAmount>925.0</remainedMainDebitAmount>
          <remainedInterestAmount>75.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1000.0</remainedTotalAmount>
          <dueDate>1400/02/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>933.0</mainDebitAmount>
          <interestAmount>67.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1000.0</totalAmount>
          <remainedMainDebitAmount>933.0</remainedMainDebitAmount>
          <remainedInterestAmount>67.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1000.0</remainedTotalAmount>
          <dueDate>1400/03/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>941.0</mainDebitAmount>
          <interestAmount>59.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1000.0</totalAmount>
          <remainedMainDebitAmount>941.0</remainedMainDebitAmount>
          <remainedInterestAmount>59.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1000.0</remainedTotalAmount>
          <dueDate>1400/04/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>950.0</mainDebitAmount>
          <interestAmount>50.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1000.0</totalAmount>
          <remainedMainDebitAmount>950.0</remainedMainDebitAmount>
          <remainedInterestAmount>50.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1000.0</remainedTotalAmount>
          <dueDate>1400/05/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>958.0</mainDebitAmount>
          <interestAmount>42.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1000.0</totalAmount>
          <remainedMainDebitAmount>958.0</remainedMainDebitAmount>
          <remainedInterestAmount>42.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1000.0</remainedTotalAmount>
          <dueDate>1400/06/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>966.0</mainDebitAmount>
          <interestAmount>34.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1000.0</totalAmount>
          <remainedMainDebitAmount>966.0</remainedMainDebitAmount>
          <remainedInterestAmount>34.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1000.0</remainedTotalAmount>
          <dueDate>1400/07/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>975.0</mainDebitAmount>
          <interestAmount>25.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1000.0</totalAmount>
          <remainedMainDebitAmount>975.0</remainedMainDebitAmount>
          <remainedInterestAmount>25.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1000.0</remainedTotalAmount>
          <dueDate>1400/08/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>983.0</mainDebitAmount>
          <interestAmount>17.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1000.0</totalAmount>
          <remainedMainDebitAmount>983.0</remainedMainDebitAmount>
          <remainedInterestAmount>17.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1000.0</remainedTotalAmount>
          <dueDate>1400/09/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
        <com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
          <mainDebitAmount>1452.0</mainDebitAmount>
          <interestAmount>12.0</interestAmount>
          <surchargeAmount>0.0</surchargeAmount>
          <totalAmount>1464.0</totalAmount>
          <remainedMainDebitAmount>1452.0</remainedMainDebitAmount>
          <remainedInterestAmount>12.0</remainedInterestAmount>
          <remainedSurchargeAmount>0.0</remainedSurchargeAmount>
          <remainedTotalAmount>1464.0</remainedTotalAmount>
          <dueDate>1400/10/01</dueDate>
          <payState>0</payState>
          <payStateCaption>تسويه نشده</payStateCaption>
        </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityInstallmentServiceVO>
      </installmentDetailList>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.FacilityAccountServiceVO>
  </facilityAccountDetailList>
</com.fanap.ccms.valueobjects.service.response.cardaccount.CardAccountDetailInfoResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidData_UnSuccess()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022296000006534"", 
	""ViewDetailType"":2}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.cardaccount.CardAccountDetailInfoResponseVO>
  <rsCode>BusinessException</rsCode>
  <inputData>General</inputData>
  <message>صورتحساب صادر نشده است</message>
</com.fanap.ccms.valueobjects.service.response.cardaccount.CardAccountDetailInfoResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1651,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_invalidCardNumber_ThrowException()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ViewDetailType"":}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }); 
        }

        [Fact]
        public async Task Mediator_invalidDetailType_ThrowException()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022296000006534"",""ViewDetailType"":null}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_validData_SuccessWithViewDetailType1()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022296000005543"", 
	""ViewDetailType"":1}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.cardaccount.CardAccountDetailInfoResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <creditLimit>2.0E7</creditLimit>
  <openToBuy>1.999E7</openToBuy>
  <mainDebitAmt>0.0</mainDebitAmt>
  <feeDebitAmt>0.0</feeDebitAmt>
  <interestDebitAmt>600.0</interestDebitAmt>
  <suspendDebitAmt>0.0</suspendDebitAmt>
  <totalDebitAmt>600.0</totalDebitAmt>
  <expireDate>1400/10/30</expireDate>
  <usedAmount>10000.0</usedAmount>
  <cardState>1</cardState>
  <cardStateCaption>فعال</cardStateCaption>
  <cardAccountState>9</cardAccountState>
  <cardAccountStateCaption>بسته</cardAccountStateCaption>
  <mainFacilityAmt>10000.0</mainFacilityAmt>
  <interestFacilityAmt>464.0</interestFacilityAmt>
  <surchargeFacilityAmt>0.0</surchargeFacilityAmt>
  <totalFacilityAmt>10464.0</totalFacilityAmt>
  <discountAmount>0.0</discountAmount>
  <totalPayableAmount>11064.0</totalPayableAmount>
  <totalPayableAmountWithoutDiscount>11064.0</totalPayableAmountWithoutDiscount>
  <lastStatementTotalDebitAndTotalInstallmentAmt>600.0</lastStatementTotalDebitAndTotalInstallmentAmt>
  <nextStatementTotalDebitAndTotalInstallmentAmt>2600.0</nextStatementTotalDebitAndTotalInstallmentAmt>
</com.fanap.ccms.valueobjects.service.response.cardaccount.CardAccountDetailInfoResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


    }
}
