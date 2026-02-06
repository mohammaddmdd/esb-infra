using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetReverseChargeBonCardsInfo
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.GetReverseChargeBonCardsInfo.Mediator>
    {
        [Fact]
        public async Task Mediator_validTransactionId_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'TransactionId':'C5163-Ef1124dfae0a64118a0ae42dc43fb852d-2656'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>
                                                    <rsCode>Success</rsCode>
                                                    <inputData>General</inputData>
                                                    <message>عمليات با موفقيت انجام شد</message>
                                                    <coreRSCode></coreRSCode>
                                                    <organizationName>تست موسسه حسين</organizationName>
                                                    <organizationCode>55</organizationCode>
                                                    <resultVO>
                                                    <com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                    <cardPAN>5022299000000019</cardPAN>
                                                    <reverseChargeState>1</reverseChargeState>
                                                    <trxNumber>0.0.0.0:8080$212203_1608617334545_99990002_Internet Banking_995</trxNumber>
                                                    <cardState>1</cardState>
                                                    <errorMessage></errorMessage>
                                                    </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                    <com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                    <cardPAN>5022299000000035</cardPAN>
                                                    <reverseChargeState>1</reverseChargeState>
                                                    <trxNumber>0.0.0.0:8080$212203_1608617334545_99990002_Internet Banking_995</trxNumber>
                                                    <cardState>1</cardState>
                                                    <errorMessage></errorMessage>
                                                    </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                    <com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                    <cardPAN>5022299000000027</cardPAN>
                                                    <reverseChargeState>1</reverseChargeState>
                                                    <trxNumber>0.0.0.0:8080$212204_1608617335808_99990002_Internet Banking_995</trxNumber>
                                                    <cardState>1</cardState>
                                                    <errorMessage></errorMessage>
                                                    </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo>
                                                    </resultVO>
                                                  </com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyTransactionId_UnSuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'TransactionId':''}");

            await Assert.ThrowsAnyAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidTransactionId_UnSuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'TransactionId': 'C3100-d3b92290a18fb0d8927212945073-3310'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1418", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
