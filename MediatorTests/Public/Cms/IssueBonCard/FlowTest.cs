using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.IssueBonCard
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.IssueBonCard.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
        }

        [Fact]
        public async Task BonCardCharge_WhenInputIsValid_ReturnSuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
            @"{
                ""CustomerName"": ""علی"",
                ""PersonnelCode"": ""1234"",
                ""NationalId"": """",
                ""Amount"": 10,
                ""MobileNumber"": """",
                ""CustomerType"": ""R"",
                ""TextOnCard"": """",
                ""CustomerNumber"": """",
                ""BranchCode"": ""2"",
                ""FileDesc"": ""توضیحات"",
                ""OrganizationCode"": ""66"",
                ""CardGroupCode"": ""216"",
                ""FirstChargeAccount"": ""1.9898.11618.1"",
                ""payType"": 2,
                ""DepositNumber"": ""1.10.11566.16"",
                ""FeePayType"": ""2"",
                ""PayFeeAccountNumber"": ""1.9898.11618.1"",
                ""TransactionId"": ""C5163-E49c473b7fc57449b9a0957447b90fcdd-20210527121029243-3419""
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.IssueBonCardResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <PAN__PART1>5022</PAN__PART1>
  <PAN__PART2>2958</PAN__PART2>
  <PAN__PART3>0000</PAN__PART3>
  <PAN__PART4>1025</PAN__PART4>
  <CVV2>35db9f2af888144c5f831a287215475184c35d7890c2089383c7f937d5723dca89f27c85dd6ba63c49b64cc45d0b166f188493314a3853fd67d47d5c58aa90292d5a7e6d940c276d9cfdee7582920606936198ff0b8bda5ab274e13ec38a0239198410f9af3c0c01702aba7c86e0e2e2165e6122875c45b9fe</CVV2>
  <track1>17b262e959ea17a51301700a30e4304f408e04f4676b2e97f8c618ace58379cd49b6d99ef47ed1c4280ee9282f14de6b10f9676c7e3396db75d5ab8fc388719dfc17a2be7c5b82df8d3c54f527b38d6b317500842354e9408a8ae208208e6cdf20a2ba6f664ff97a30e4d3d369e0d2771adfa8b73e6d460648</track1>
  <track2>5972fa3c1f2c1581f9c4251a30a7558f05bfea94c3279bfaa3c8db315fd78a575799e5f88956bf8609570393a1bcfa74181716649b0d406318c39e45d09cb353dff4bddfc91cd1523435219884584577b66670163806bddcef69bc11b9509793bb982476877ca543b523a3b3f967b3aa9ea0c0d44599a5133a</track2>
  <track3>5069f5942b9ca388e17bc03edeb848b09c39b5df40ca659d289cbfa3b71c6f7d950f5351c204694e06e1b3bc6dd155ab29bbba39b51833fdf1ee9671a98c8245875bf59dfd005c4384b3e144842512c5be6ed13c07c716adf7a0343c8d95ed37c00fdc6378dd4101132ebe7c494b4f1a613ef24642159b4909</track3>
  <issueDate>1400/03/03</issueDate>
  <expireDate>1401/02</expireDate>
  <branchCode>1</branchCode>
  <branchName>ستاد</branchName>
  <PAN>5022295800001025</PAN>
  <CRN>1</CRN>
  <CRMNO>20003</CRMNO>
  <accountType>9898</accountType>
  <cifNO>2</cifNO>
  <englishName>654</englishName>
  <persianName>654</persianName>
  <cardGroupName>بن کارت نسيم</cardGroupName>
  <enforcingBranchCode>1</enforcingBranchCode>
  <docNumbers>
    <string>0.0.0.0:8080$6747_1621851275251_99990002_Internet Banking_995</string>
    <string>0.0.0.0:8080$6748_1621851275998_99990002_Internet Banking_995</string>
  </docNumbers>
  <organizationName>موسسه اعتباري آذين</organizationName>
  <mainAccountNumber>1.9898.11618.1</mainAccountNumber>
</com.fanap.cms.service.valueobjects.response.IssueBonCardResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:true", response);
        }

        [Fact]
        public async Task BonCardCharge_WhenPersonnelCodeIsInvalid_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
            @"{
                ""CustomerName"": ""علی"",
                ""PersonnelCode"": ""1234"",
                ""NationalId"": """",
                ""Amount"": 10,
                ""MobileNumber"": """",
                ""CustomerType"": ""R"",
                ""TextOnCard"": """",
                ""CustomerNumber"": """",
                ""BranchCode"": ""2"",
                ""FileDesc"": ""توضیحات"",
                ""OrganizationCode"": ""66"",
                ""CardGroupCode"": ""216"",
                ""FirstChargeAccount"": ""1.9898.11618.1"",
                ""payType"": 2,
                ""DepositNumber"": ""1.10.11566.16"",
                ""FeePayType"": ""2"",
                ""PayFeeAccountNumber"": ""1.9898.11618.1"",
                ""TransactionId"": ""C5163-E49c473b7fc57449b9a0957447b90fcdd-20210527121029243-3419""
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.IssueBonCardResponseVO>
  <rsCode>BusinessException</rsCode>
  <inputData>PersonnelCode</inputData>
  <message>کد پرسنلي در اين موسسه تکراري است</message>
</com.fanap.cms.service.valueobjects.response.IssueBonCardResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:false", response);

        }

        [Fact]
        public async Task BonCardCharge_IfAmountIsGreaterThanZero_PayTypeIsMandatory()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
            @"{
                ""CustomerName"": ""علی"",
                ""PersonnelCode"": ""1234"",
                ""NationalId"": """",
                ""Amount"": 10,
                ""MobileNumber"": """",
                ""CustomerType"": ""R"",
                ""TextOnCard"": """",
                ""CustomerNumber"": """",
                ""BranchCode"": ""2"",
                ""FileDesc"": ""توضیحات"",
                ""OrganizationCode"": ""66"",
                ""CardGroupCode"": ""216"",
                ""FirstChargeAccount"": ""1.9898.11618.1"",
                ""DepositNumber"": ""1.10.11566.16"",
                ""FeePayType"": ""2"",
                ""PayFeeAccountNumber"": ""1.9898.11618.1"",
                ""TransactionId"": ""C5163-E49c473b7fc57449b9a0957447b90fcdd-20210527121029243-3419""
            }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task BonCardCharge_IfpayTypeIsEqualToTwo_DepositNumberIsMandatory()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
            @"{
                ""CustomerName"": ""علی"",
                ""PersonnelCode"": ""1234"",
                ""NationalId"": """",
                ""Amount"": 10,
                ""MobileNumber"": """",
                ""CustomerType"": ""R"",
                ""TextOnCard"": """",
                ""CustomerNumber"": """",
                ""BranchCode"": ""2"",
                ""FileDesc"": ""توضیحات"",
                ""OrganizationCode"": ""66"",
                ""CardGroupCode"": ""216"",
                ""payType"": 2,
                ""FirstChargeAccount"": ""1.9898.11618.1"",
                ""DepositNumber"": """",
                ""FeePayType"": ""2"",
                ""PayFeeAccountNumber"": ""1.9898.11618.1"",
                ""TransactionId"": ""C5163-E49c473b7fc57449b9a0957447b90fcdd-20210527121029243-3419""
            }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task BonCardCharge_IfSetNewExpireDateIsTrue_NewExpireDateIsMandatory()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
            @"{
                ""CustomerName"": ""علی"",
                ""PersonnelCode"": ""1234"",
                ""NationalId"": """",
                ""Amount"": 10,
                ""MobileNumber"": """",
                ""CustomerType"": ""R"",
                ""TextOnCard"": """",
                ""CustomerNumber"": """",
                ""BranchCode"": ""2"",
                ""FileDesc"": ""توضیحات"",
                ""OrganizationCode"": ""66"",
                ""CardGroupCode"": ""216"",
                ""payType"": 2,
                ""SetNewExpireDate"": true,
                ""NewExpireDate"": """",
                ""FirstChargeAccount"": ""1.9898.11618.1"",
                ""DepositNumber"": ""1.9898.11618.1"",
                ""FeePayType"": ""2"",
                ""PayFeeAccountNumber"": ""1.9898.11618.1"",
                ""TransactionId"": ""C5163-E49c473b7fc57449b9a0957447b90fcdd-20210527121029243-3419""
            }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task BonCardCharge_FeePayTypeEqualToTwo_PayFeeAccountNumberIsMandatory()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
            @"{
                ""CustomerName"": ""علی"",
                ""PersonnelCode"": ""1234"",
                ""NationalId"": """",
                ""Amount"": 10,
                ""MobileNumber"": """",
                ""CustomerType"": ""R"",
                ""TextOnCard"": """",
                ""CustomerNumber"": """",
                ""BranchCode"": ""2"",
                ""FileDesc"": ""توضیحات"",
                ""OrganizationCode"": ""66"",
                ""CardGroupCode"": ""216"",
                ""payType"": 2,
                ""FirstChargeAccount"": ""1.9898.11618.1"",
                ""DepositNumber"": ""1.9898.11618.1"",
                ""FeePayType"": ""2"",
                ""PayFeeAccountNumber"": """",
                ""TransactionId"": ""C5163-E49c473b7fc57449b9a0957447b90fcdd-20210527121029243-3419""
            }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task BonCardCharge_TransactionIdIsIncorrect_ReturnUncusscessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
            @"{
                ""CustomerName"": ""علی"",
                ""PersonnelCode"": ""1234"",
                ""NationalId"": """",
                ""Amount"": 10,
                ""MobileNumber"": """",
                ""CustomerType"": ""R"",
                ""TextOnCard"": """",
                ""CustomerNumber"": """",
                ""BranchCode"": ""2"",
                ""FileDesc"": ""توضیحات"",
                ""OrganizationCode"": ""66"",
                ""CardGroupCode"": ""216"",
                ""payType"": 2,
                ""FirstChargeAccount"": ""1.9898.11618.1"",
                ""DepositNumber"": ""1.9898.11618.1"",
                ""FeePayType"": ""2"",
                ""PayFeeAccountNumber"": """",
                ""TransactionId"": ""C5463-E49c473b7fc57449b9a0957447b90fcdd-20210527121029243-3419""
            }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
    }
}
