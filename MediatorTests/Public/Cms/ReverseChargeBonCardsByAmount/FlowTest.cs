using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.ReverseChargeBonCardsByAmount
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.ReverseChargeBonCardsByAmount.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        [Fact]
        public async Task Mediator_SuccessFul()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.7',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': 'C5163-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3499'
                            }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>
                                                        <rsCode>Success</rsCode>
                                                        <inputData>General</inputData>
                                                        <message>عمليات با موفقيت انجام شد</message>
                                                        <coreRSCode></coreRSCode>
                                                        <totalDischargeAmount>3.0</totalDischargeAmount>
                                                        <batchId>61379229</batchId>
                                                        <organizationName>تست موسسه حسين</organizationName>
                                                        <organizationCode>55</organizationCode>
                                                        <resultVO>
                                                          <com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                            <cardPAN>5022299000000019</cardPAN>
                                                            <amount>1.0</amount>
                                                            <reverseChargeState>1</reverseChargeState>
                                                            <trxNumber>0.0.0.0:8080$2774_1607584056655_99990002_Internet Banking_995</trxNumber>
                                                            <cardState>1</cardState>
                                                            <errorMessage></errorMessage>
                                                          </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                          <com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                            <cardPAN>5022299000000035</cardPAN>
                                                            <amount>1.0</amount>
                                                            <reverseChargeState>1</reverseChargeState>
                                                            <trxNumber>0.0.0.0:8080$2774_1607584056655_99990002_Internet Banking_995</trxNumber>
                                                            <cardState>1</cardState>
                                                            <errorMessage></errorMessage>
                                                          </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                          <com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                            <cardPAN>5022299000000027</cardPAN>
                                                            <amount>1.0</amount>
                                                            <reverseChargeState>1</reverseChargeState>
                                                            <trxNumber>0.0.0.0:8080$2775_1607584057608_99990002_Internet Banking_995</trxNumber>
                                                            <cardState>1</cardState>
                                                            <errorMessage></errorMessage>
                                                          </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                        </resultVO>
                                                </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task IfTransactionIdIsNotInESBFormat_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.7',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1418", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_OrganizationCodeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.7',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': 'C5163-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3499'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_CardPANsEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.7',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_AmountsEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'RoutingAccountNumber': '1.10.10006.7',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_RoutingAccountNumberEmpty_1187()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1187", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ReverseChargeTypeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.7',
                                'ReverseChargeType':,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_TransactionIdEmpty_1644()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.7',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': ''
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1644", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task CardPANsAndAmountsAreNotEqual_2130()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :2130", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task DuplicateCardPAN_2137()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000035'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :2137", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task AmountListEmpty_1685()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1685", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task CardPANListEmpty_1675()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': [],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");


            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1675", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task NegativeAmount_2138()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,-2,2.8],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :2138", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task InvalidReverseChargeType_2131()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,2,2],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':10,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :2131", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task ReverseChargeType2WithoutDestinationNumber_1079()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,2,2.5],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':2,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>
                                      <rsCode>InvalidInputData</rsCode>
                                      <inputData>DepositNumber</inputData>
                                      <message>شماره سپرده مقصد مقداری ندارد</message>
                                      <coreRSCode></coreRSCode>
                                      <resultVO/>
                                    </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1079", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
      
        [Fact]
        public async Task InvalidOrganizationCode_1211()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '550',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.7',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>
                          <rsCode>BusinessException</rsCode>
                          <inputData>OrganizationCode</inputData>
                          <message>کد موسسه نامعتبر است</message>
                          <resultVO/>
                        </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1211", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task InvalidRoutingAccountNumber_2128()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                     'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>
                                  <rsCode>BusinessException</rsCode>
                                  <inputData>RoutingAccountType</inputData>
                                  <message>حساب متعلق به این موسسه نمی باشد</message>
                                  <resultVO/>
                                </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2128", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task InvalidCardPANs_2129()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['50222990000000190', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>
                                  <rsCode>BusinessException</rsCode>
                                  <inputData>OrganizationId</inputData>
                                  <message>کارتي متعلق به اين موسسه با اين شماره کارت يافت نشد : 50222990000000190</message>
                                  <resultVO/>
                                </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2129", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task DuplicateTransactionId_1056()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            'OrganizationCode': '55',
                                'CardPANs': ['5022299000000019', '5022299000000035', '5022299000000027'],
                                'Amounts': [1,1,1],
                                'RoutingAccountNumber': '1.10.10006.70',
                                'ReverseChargeType':1,
                                'DestDepositNumber': '',
                                'HotCard': false,
                                'TransactionId': '9195611266526'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>
                                  <rsCode>BusinessException</rsCode>
                                  <inputData>TransactionId</inputData>
                                  <message>شناسه تراکنش تکراری است</message>
                                  <resultVO/>
                                </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1056", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
