using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;


namespace MediatorTests.Public.Core.RequestScoreTransfer
{
    public class FlowTest : MediatorInitializer<Mediator.Core.RequestScoreTransfer.Mediator>
    {
        public static IEnumerable<object[]> InvalidData = new List<object[]>
        {
            new object[] {@"{
    ""SourceDepositNumber"": """",
    ""DestinationDepositNumber"": ""1.10.2020.1"",
    ""EqualityFactor"": 1,
    ""BonusRate"": 0,
    ""TransferAmount"": 1,
    ""LoanTypeCode"": ""2201"",
    ""SwiftCode"": ""IRR"",
    ""BranchCode"": 1,
    ""EsCode"": ""2-1"",
    ""RequesterType"": ""REAL"",
    ""Description"": ""-"",
    ""PaymentType"": ""INSTALLMENT"",
    ""TransForLoan"": false,
    ""TransferDuration"": 365
}"},
            new object[] {@"{
    ""SourceDepositNumber"": ""1.10.100.8"",
    ""DestinationDepositNumber"": """",
    ""EqualityFactor"": 1,
    ""BonusRate"": 0,
    ""TransferAmount"": 1,
    ""LoanTypeCode"": ""2201"",
    ""SwiftCode"": ""IRR"",
    ""BranchCode"": 1,
    ""EsCode"": ""2-1"",
    ""RequesterType"": ""REAL"",
    ""Description"": ""-"",
    ""PaymentType"": ""INSTALLMENT"",
    ""TransForLoan"": false,
    ""TransferDuration"": 365
}"},
            new object[] {@"{
    ""SourceDepositNumber"": ""1.10.100.8"",
    ""DestinationDepositNumber"": ""1.10.2020.1"",
    ""EqualityFactor"": 1,
    ""BonusRate"": 0,
    ""TransferAmount"": 1,
    ""LoanTypeCode"": ""2201"",
    ""SwiftCode"": ""IRR"",
    ""BranchCode"": 1,
    ""EsCode"": ""2-1"",
    ""RequesterType"": ""REAL"",
    ""Description"": """",
    ""PaymentType"": ""INSTALLMENT"",
    ""TransForLoan"": false,
    ""TransferDuration"": 365
}"},
            new object[] {@"{
    ""SourceDepositNumber"": ""1.10.100.8"",
    ""DestinationDepositNumber"": ""1.10.2020.1"",
    ""EqualityFactor"": ,
    ""BonusRate"": 0,
    ""TransferAmount"": 1,
    ""LoanTypeCode"": ""2201"",
    ""SwiftCode"": ""IRR"",
    ""BranchCode"": 1,
    ""EsCode"": ""2-1"",
    ""RequesterType"": ""REAL"",
    ""Description"": ""-"",
    ""PaymentType"": ""INSTALLMENT"",
    ""TransForLoan"": false,
    ""TransferDuration"": 365
}"},
            new object[] {@"{
    ""SourceDepositNumber"": ""1.10.100.8"",
    ""DestinationDepositNumber"": ""1.10.2020.1"",
    ""EqualityFactor"": 1,
    ""BonusRate"": ,
    ""TransferAmount"": 1,
    ""LoanTypeCode"": ""2201"",
    ""SwiftCode"": ""IRR"",
    ""BranchCode"": 1,
    ""EsCode"": ""2-1"",
    ""RequesterType"": ""REAL"",
    ""Description"": ""-"",
    ""PaymentType"": ""INSTALLMENT"",
    ""TransForLoan"": false,
    ""TransferDuration"": 365
}"},
            new object[] {@"{
    ""SourceDepositNumber"": ""1.10.100.8"",
    ""DestinationDepositNumber"": ""1.10.2020.1"",
    ""EqualityFactor"": 1,
    ""BonusRate"": 0,
    ""TransferAmount"": ,
    ""LoanTypeCode"": ""2201"",
    ""SwiftCode"": ""IRR"",
    ""BranchCode"": 1,
    ""EsCode"": ""2-1"",
    ""RequesterType"": ""REAL"",
    ""Description"": ""-"",
    ""PaymentType"": ""INSTALLMENT"",
    ""TransForLoan"": false,
    ""TransferDuration"": 365
}"}
        };

        [Fact]
        public async Task Mediator_ValidData_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""SourceDepositNumber"": ""1.10.100.8"",
    ""DestinationDepositNumber"": ""1.10.2020.1"",
    ""EqualityFactor"": 1,
    ""BonusRate"": 0,
    ""TransferAmount"": 1,
    ""LoanTypeCode"": ""2201"",
    ""SwiftCode"": ""IRR"",
    ""BranchCode"": 1,
    ""EsCode"": ""2-1"",
    ""RequesterType"": ""REAL"",
    ""Description"": ""-"",
    ""PaymentType"": ""INSTALLMENT"",
    ""TransForLoan"": false,
    ""TransferDuration"": 365
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.TransferScoreRequestVO>
  <identifier>0.0.0.0:8080$4448_1623247343713_admin_10.20.11.112_100</identifier>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>8284</responseTimeMillis>
  <requestDateTime>1400/03/19-18:32.17.192</requestDateTime>
  <responseDateTime>1400/03/19-18:32.25.476</responseDateTime>
</com.fanap.business.loan.valueobjects.TransferScoreRequestVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_RsCode0()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""SourceDepositNumber"": ""1.10.100.8"",
    ""DestinationDepositNumber"": ""1.10.2020.1"",
    ""EqualityFactor"": 1,
    ""BonusRate"": 0,
    ""TransferAmount"": 1,
    ""LoanTypeCode"": ""2201"",
    ""SwiftCode"": ""0"",
    ""BranchCode"": 1,
    ""EsCode"": ""2-1"",
    ""RequesterType"": ""REAL"",
    ""Description"": ""-"",
    ""PaymentType"": ""INSTALLMENT"",
    ""TransForLoan"": false,
    ""TransferDuration"": 365
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>LO_1353</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>مشخصه درخواست انتقال امتیاز نامعتبر است</errorMessage>
  <responseTimeMillis>63</responseTimeMillis>
  <requestDateTime>1400/03/08-14:34.54.604</requestDateTime>
  <responseDateTime>1400/03/08-14:34.54.667</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Theory]
        [MemberData(nameof(InvalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
