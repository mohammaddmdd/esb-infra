using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Edgham.InstallmentPayment
{
    public class FlowTest : MediatorInitializer<Mediator.In.Edgham.InstallmentPaymentProxy.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }

        public Mediator.Proxy.CallEsb.Mediator CallEsb => (Mediator.Proxy.CallEsb.Mediator)Activator.CreateInstance(typeof(Mediator.Proxy.CallEsb.Mediator));
        public Mediator.In.Edgham.Kowsar.InstallmentPayment.Start.Mediator KowsarInstallmentPaymentStart => (Mediator.In.Edgham.Kowsar.InstallmentPayment.Start.Mediator)Activator.CreateInstance(typeof(Mediator.In.Edgham.Kowsar.InstallmentPayment.Start.Mediator));
        public Mediator.Core.IssueDocument.Mediator IssueDocument => (Mediator.Core.IssueDocument.Mediator)Activator.CreateInstance(typeof(Mediator.Core.IssueDocument.Mediator));
        public Mediator.In.Edgham.Kowsar.InstallmentPayment.Mediator KowsarInstallmentPayment => (Mediator.In.Edgham.Kowsar.InstallmentPayment.Mediator)Activator.CreateInstance(typeof(Mediator.In.Edgham.Kowsar.InstallmentPayment.Mediator));
        public Mediator.Tashilat.GetContractInfoByContractNumber.Mediator GetContractInfoByContractNumber => (Mediator.Tashilat.GetContractInfoByContractNumber.Mediator)Activator.CreateInstance(typeof(Mediator.Tashilat.GetContractInfoByContractNumber.Mediator));
        public Mediator.Tashilat.WithdrawMoneyInstallmentPaymentCard.Mediator WithdrawMoneyInstallmentPaymentCard => (Mediator.Tashilat.WithdrawMoneyInstallmentPaymentCard.Mediator)Activator.CreateInstance(typeof(Mediator.Tashilat.WithdrawMoneyInstallmentPaymentCard.Mediator));

        public static IEnumerable<object[]> invalidData = new List<object[]>()
        {
            new object[] {@"{
    ""TransactionId"": ""C5163-Eb08b883734464d72971fec23016a3261-20210808131542427-3209"",
    ""SourceDepositNumber"": ""10.10010.1"",
    ""ContractNumber"": ""0005998115567"",
    ""Amount"": ""507860"",
    ""InstallmentCount"": ""1"",
    ""DesDepositNumber"": """",
    ""SourceDepositType"": ""DEPOSIT"",
    ""DesDepositType"": """",
    ""BankName"": ""KOWSAR""
}"},
            new object[] {@"{
    ""TransactionId"": ""C5163-Eb08b883734464d72971fec23016a3261-20210808131542427-3209"",
    ""SourceDepositNumber"": ""10.10010.1"",
    ""ContractNumber"": ""0005998115567"",
    ""Amount"": ""507860"",
    ""InstallmentCount"": ""1"",
    ""DesDepositNumber"": ""202.10.1.9"",
    ""SourceDepositType"": """",
    ""DesDepositType"": """",
    ""BankName"": ""KOWSAR""
}"},
            new object[] { @"{
    ""TransactionId"": ""C5163-Eb08b883734464d72971fec23016a3261-20210808131542427-3209"",
    ""SourceDepositNumber"": ""10.10010.1"",
    ""ContractNumber"": ""0005998115567"",
    ""Amount"": ""507860"",
    ""InstallmentCount"": ""1"",
    ""DesDepositNumber"": ""202.10.1.9"",
    ""SourceDepositType"": ""DEPOSIT"",
    ""DesDepositType"": """",
    ""InstallmentCount"": """",
    ""InstallmentNumber"": ""1"",
    ""BranchCode"": ""144"",
    ""BankName"": ""SEPAH""
}" },
            new object[] { @"{
    ""TransactionId"": ""C5163-Eb08b883734464d72971fec23016a3261-20210808131542427-3209"",
    ""SourceDepositNumber"": ""10.10010.1"",
    ""ContractNumber"": ""0005998115567"",
    ""Amount"": ""507860"",
    ""InstallmentCount"": ""1"",
    ""DesDepositNumber"": ""202.10.1.9"",
    ""SourceDepositType"": ""DEPOSIT"",
    ""DesDepositType"": """",
    ""InstallmentCount"": ""1"",
    ""InstallmentNumber"": """",
    ""BranchCode"": ""144"",
    ""BankName"": ""SEPAH""
}" },
            new object[] { @"{
    ""TransactionId"": ""C5163-Eb08b883734464d72971fec23016a3261-20210808131542427-3209"",
    ""SourceDepositNumber"": ""10.10010.1"",
    ""ContractNumber"": ""0005998115567"",
    ""Amount"": ""507860"",
    ""InstallmentCount"": ""1"",
    ""DesDepositNumber"": ""202.10.1.9"",
    ""SourceDepositType"": ""DEPOSIT"",
    ""DesDepositType"": """",
    ""InstallmentCount"": ""1"",
    ""InstallmentNumber"": ""1"",
    ""BranchCode"": """",
    ""BankName"": ""SEPAH""
}" }
        };

        public static IEnumerable<object[]> withdrawMoneyInstallmentPaymentCardEndPointResponses = new List<object[]>()
        {
            new object[] { @"<?xml version='1.0' encoding='UTF-8'?><S:Envelope xmlns:S=""""http://schemas.xmlsoap.org/soap/envelope/""""><S:Header><WorkContext xmlns=""""http://oracle.com/weblogic/soap/workarea/"""">rO0ABXoAAAHZABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDIxLjYyNQAjd2VibG9naWMuYXBwLkNyZWRpdHNIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDQxOS41MTYALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA2MDQuNDA3ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5ODEwMDEuODMAJndlYmxvZ2ljLmFwcC5DcmVkaXRzTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA3MjguMjc4AAA=</WorkContext></S:Header><S:Body><ns0:Fault xmlns:ns1=""""http://www.w3.org/2003/05/soap-envelope"""" xmlns:ns0=""""http://schemas.xmlsoap.org/soap/envelope/""""><faultcode>ns0:Server</faultcode><faultstring>entities.GateException</faultstring><detail><ns0:GateException xmlns:ns0=""""http://ws/""""><description>not found in contract</description><errorCode>13003</errorCode><errorMessage>اطلاعات مورد نظر دارای سابقه نمی باشد</errorMessage><exceptionDate>13990826</exceptionDate><exceptionTime>121614902</exceptionTime><refId/></ns0:GateException></detail></ns0:Fault></S:Body></S:Envelope>" },
            new object[] { @"<?xml version='1.0' encoding='UTF-8'?><S:Envelope xmlns:S=""""http://schemas.xmlsoap.org/soap/envelope/""""><S:Header><WorkContext xmlns=""""http://oracle.com/weblogic/soap/workarea/"""">rO0ABXoAAAHZABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDIxLjYyNQAjd2VibG9naWMuYXBwLkNyZWRpdHNIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDQxOS41MTYALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA2MDQuNDA3ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5ODEwMDEuODMAJndlYmxvZ2ljLmFwcC5DcmVkaXRzTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA3MjguMjc4AAA=</WorkContext></S:Header><S:Body><ns0:withdrawMoneyInstallmentPaymentCardResponse xmlns:ns0=""""http://ws/""""><return><amountOfDeferredInstallments>0</amountOfDeferredInstallments><amountOfProfitDiscounts>0</amountOfProfitDiscounts><balanceDebtOfPenalty>0</balanceDebtOfPenalty><balanceDebtOfPrincipal>0</balanceDebtOfPrincipal><balanceDebtOfProfit>0</balanceDebtOfProfit><branchCodeRecipientInstallment>545</branchCodeRecipientInstallment><contractAccountNumber>545300980305</contractAccountNumber><contractNumber>179823025</contractNumber><contractType>FOROUSH_AGHSATI_MASHIN_ALAAT</contractType><customerName></customerName><delayPenaltyAmount>0</delayPenaltyAmount><ducumentNumber>150150</ducumentNumber><governmentShareProfit>0</governmentShareProfit><installmentNotFullGetTo>0</installmentNotFullGetTo><installmentNumberFrom>15</installmentNumberFrom><installmentNumberTo>15</installmentNumberTo><loanAmount>0</loanAmount><loanType>0</loanType><maturityDateOfFirstUnpaidInstallment>0</maturityDateOfFirstUnpaidInstallment><minimumDelayPenaltyAmount>0</minimumDelayPenaltyAmount><numberOfDeferredInstallments>0</numberOfDeferredInstallments><numberOfPaymentInstallments>0</numberOfPaymentInstallments><numberOfTotalInstallments>0</numberOfTotalInstallments><principalAmount>0</principalAmount><profitAmount>0</profitAmount><totalAmountReceived>0</totalAmountReceived><totalPayments>200000</totalPayments></return></ns0:withdrawMoneyInstallmentPaymentCardResponse></S:Body></S:Envelope>" },
            new object[] { @"<S:Envelope xmlns:S=""""http://schemas.xmlsoap.org/soap/envelope/""""><S:Header><WorkContext xmlns=""""http://oracle.com/weblogic/soap/workarea/"""">rO0ABXoAAALOABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAHHdlYmxvZ2ljLmFwcC5CQ01TQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk2MTAxNi4yMzgAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTgxMDE4LjMwMDAAAA==</WorkContext></S:Header><S:Body><ns0:withdrawMoneyInstallmentPaymentCardResponse xmlns:ns0=""""http://ws/""""><return><errorMessageList><description>کد نوع حساب (null) معتبر نمی باشد</description><errorCode>INVALID_PARAMETER_ACCOUNT_TYPE</errorCode></errorMessageList></return></ns0:withdrawMoneyInstallmentPaymentCardResponse></S:Body></S:Envelope>" }
        };

        [Theory]
        [MemberData(nameof(invalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.MediadtorEndPoints.AddRange(new[] { "/", "http://localhost:12000/" });
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidDataBankNameIsKowsar_IsSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""TransactionId"": ""C5163-Eb08b883734464d72971fec23016a3261-20210808131542427-3209"",
    ""SourceDepositNumber"": ""10.10010.1"",
    ""ContractNumber"": ""0005998115567"",
    ""Amount"": ""507860"",
    ""InstallmentCount"": ""1"",
    ""DesDepositNumber"": ""202.10.1.9"",
    ""SourceDepositType"": ""DEPOSIT"",
    ""DesDepositType"": """",
    ""BankName"": ""KOWSAR""
}");
            DispatcherMessage.MediadtorEndPoints = new List<string>();
            DispatcherMessage.MediadtorEndPoints.AddRange(new[] { "/", "http://localhost:12000/" });
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.SetExtraValue("EsbApiKey", "11111111-1111-1111-1111-111111111111");
            DispatcherMessage.EndPointModel = new EndPointModel
            {
                EndPointUri = "http://localhost:12000/facilities/kowsarinstallmentpayment"
            };
            DispatcherMessage.MediatorIndex = 1;
            await CallEsb.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.MediatorNamespaces = new List<string>
            {
                "Mediator.In.Edgham.InstallmentPaymentProxy",
                "Mediator.Proxy.CallEsb"
            };
            await CallEsb.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await KowsarInstallmentPaymentStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await IssueDocument.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>1.10.1.43</depositNumber>
    <depositIBAN>**********</depositIBAN>
    <currentAmount>24401213</currentAmount>
    <currentWithdrawableAmount>24401213</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>0.0.0.0:8080$689_1604840245871_admin_10.20.11.112_100</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>1-99-1-IRR-1901293</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>8346</responseTimeMillis>
    <requestDateTime>1399/08/18-16:27.18.788</requestDateTime>
    <responseDateTime>1399/08/18-16:27.27.134</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>1.10068.2</depositNumber>
    <depositIBAN>**********</depositIBAN>
    <currentAmount>190</currentAmount>
    <currentWithdrawableAmount>190</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>0.0.0.0:8080$689_1604840245871_admin_10.20.11.112_100</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>1-99-1-IRR-1901293</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>8346</responseTimeMillis>
    <requestDateTime>1399/08/18-16:27.18.788</requestDateTime>
    <responseDateTime>1399/08/18-16:27.27.134</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>202.10.1.9</depositNumber>
    <depositIBAN>**********</depositIBAN>
    <currentAmount>512</currentAmount>
    <currentWithdrawableAmount>512</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>0.0.0.0:8080$689_1604840245871_admin_10.20.11.112_100</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>1-99-202-IRR-6367027</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>8346</responseTimeMillis>
    <requestDateTime>1399/08/18-16:27.18.788</requestDateTime>
    <responseDateTime>1399/08/18-16:27.27.134</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
</list>";
            await IssueDocument.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await KowsarInstallmentPayment.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await KowsarInstallmentPayment.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(withdrawMoneyInstallmentPaymentCardEndPointResponses))]
        public async Task Mediator_ValidDataBankNameIsSepah_IsSuccess(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""TransactionId"": ""C5163-Eb08b883734464d72971fec23016a3261-20210808131542427-3209"",
    ""SourceDepositNumber"": ""10.10010.1"",
    ""ContractNumber"": ""0005998115567"",
    ""Amount"": ""507860"",
    ""InstallmentCount"": ""1"",
    ""DesDepositNumber"": ""202.10.1.9"",
    ""SourceDepositType"": ""DEPOSIT"",
    ""DesDepositType"": """",
    ""InstallmentNumber"": ""1"",
    ""BranchCode"": ""144"",
    ""BankName"": ""SEPAH""
}");
            DispatcherMessage.MediadtorEndPoints = new List<string>();
            DispatcherMessage.MediadtorEndPoints.AddRange(new[] { "/", "http://localhost:12000/" });
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.SetExtraValue("EsbApiKey", "11111111-1111-1111-1111-111111111111");
            DispatcherMessage.EndPointModel = new EndPointModel
            {
                EndPointUri = "http://localhost:12000/facilities/installmentpayment"
            };
            DispatcherMessage.MediatorIndex = 1;
            await CallEsb.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.MediatorNamespaces = new List<string>
            {
                "Mediator.In.Edgham.InstallmentPaymentProxy",
                "Mediator.Proxy.CallEsb"
            };
            await CallEsb.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await GetContractInfoByContractNumber.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = "<?xml version='1.0' encoding='UTF-8'?><S:Envelope xmlns:S=\"http://schemas.xmlsoap.org/soap/envelope/\"><S:Header><WorkContext xmlns=\"http://oracle.com/weblogic/soap/workarea/\">rO0ABXoAAAHZABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDIxLjYyNQAjd2VibG9naWMuYXBwLkNyZWRpdHNIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDQxOS41MTYALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA2MDQuNDA3ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5ODEwMDEuODMAJndlYmxvZ2ljLmFwcC5DcmVkaXRzTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA3MjguMjc4AAA=</WorkContext></S:Header><S:Body><ns0:getInfoContractByContractNoResponse xmlns:ns0=\"http://ws/\"><return><amountOfDeferredInstallments>9186520</amountOfDeferredInstallments><amountOfProfitDiscounts>23997600</amountOfProfitDiscounts><balanceDebtOfPenalty>60375</balanceDebtOfPenalty><balanceDebtOfPrincipal>409086145</balanceDebtOfPrincipal><balanceDebtOfProfit>39996000</balanceDebtOfProfit><branchCodeRecipientInstallment>1522</branchCodeRecipientInstallment><contractAccountNumber>201.40.10068.1</contractAccountNumber><contractNumber>179823025</contractNumber><contractType>FOROUSH_AGHSATI_MASHIN_ALAAT</contractType><customerName>امین صفارنژاد</customerName><delayPenaltyAmount>1673</delayPenaltyAmount><ducumentNumber>150150</ducumentNumber><governmentShareProfit>0</governmentShareProfit><installmentNotFullGetTo>0</installmentNotFullGetTo><installmentNumberFrom>15</installmentNumberFrom><installmentNumberTo>15</installmentNumberTo><loanAmount>0</loanAmount><loanType>0</loanType><maturityDateOfFirstUnpaidInstallment>0</maturityDateOfFirstUnpaidInstallment><minimumDelayPenaltyAmount>0</minimumDelayPenaltyAmount><numberOfDeferredInstallments>0</numberOfDeferredInstallments><numberOfPaymentInstallments>0</numberOfPaymentInstallments><numberOfPaymentInstallmentsPaid>0</numberOfPaymentInstallmentsPaid><principalAmount>0</principalAmount><profitAmount>0</profitAmount><totalAmountReceived>0</totalAmountReceived><totalPayments>200000</totalPayments></return></ns0:getInfoContractByContractNoResponse></S:Body></S:Envelope>";
            await GetContractInfoByContractNumber.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await IssueDocument.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<list>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>1.10.1.43</depositNumber>
    <depositIBAN>**********</depositIBAN>
    <currentAmount>24401213</currentAmount>
    <currentWithdrawableAmount>24401213</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>0.0.0.0:8080$689_1604840245871_admin_10.20.11.112_100</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>1-99-1-IRR-1901293</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>8346</responseTimeMillis>
    <requestDateTime>1399/08/18-16:27.18.788</requestDateTime>
    <responseDateTime>1399/08/18-16:27.27.134</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>1.10068.2</depositNumber>
    <depositIBAN>**********</depositIBAN>
    <currentAmount>190</currentAmount>
    <currentWithdrawableAmount>190</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>0.0.0.0:8080$689_1604840245871_admin_10.20.11.112_100</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>1-99-1-IRR-1901293</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>8346</responseTimeMillis>
    <requestDateTime>1399/08/18-16:27.18.788</requestDateTime>
    <responseDateTime>1399/08/18-16:27.27.134</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>202.10.1.9</depositNumber>
    <depositIBAN>**********</depositIBAN>
    <currentAmount>512</currentAmount>
    <currentWithdrawableAmount>512</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>0.0.0.0:8080$689_1604840245871_admin_10.20.11.112_100</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>1-99-202-IRR-6367027</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>8346</responseTimeMillis>
    <requestDateTime>1399/08/18-16:27.18.788</requestDateTime>
    <responseDateTime>1399/08/18-16:27.27.134</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
</list>";
            await IssueDocument.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.MediatorNamespaces = new List<string>
            {
                "Mediator.Tashilat.GetContractInfoByContractNumber",
                "Mediator.Core.IssueDocument",
                "Mediator.Tashilat.WithdrawMoneyInstallmentPaymentCard"
            };
            DispatcherMessage.MediatorIndex = 2;
            await WithdrawMoneyInstallmentPaymentCard.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = input;
            await WithdrawMoneyInstallmentPaymentCard.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
