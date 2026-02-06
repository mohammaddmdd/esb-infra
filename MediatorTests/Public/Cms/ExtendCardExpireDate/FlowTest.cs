using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.ExtendCardExpireDate
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.ExtendCardExpireDate.Mediator>
    {

        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CardPan': '5022291110000013',
                        'Expiredate': '',
                        'FeePayType': 2,
                        'DepositNumber': '323.20.10091.1',
                        'ApplyFeeDiscount': false,
                        'AppliedFeeAmount': 10,
                        'DiscountDesc': '',
                        'DiscountCause': 1,
                        'TransactionId': 'C5163-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3499'
                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.response.ExtendCardExpireDateResponseVO>
                  <rsCode>Success</rsCode>
                  <message>عمليات با موفقيت انجام شد</message>
                  <inputData>General</inputData>
                  <coreRSCode></coreRSCode>
                  <PAN__PART1>5022</PAN__PART1>
                  <PAN__PART2>2911</PAN__PART2>
                  <PAN__PART3>1000</PAN__PART3>
                  <PAN__PART4>0013</PAN__PART4>
                  <CVV2>36ea7e41ffec0db0d1f1676ec854afb064ba15ce6de1c99dd47d81211c133669dbc7ba17cea3bfb09edfe714a1f329ff41ff935b85682d1d7db663cfa6a28611ca6c5fcde020871604ca98f5e7b184e2ec6398adfd510245eda186eca782a03f5a7d1006d14865389403c69857a88aa149ff6f98278675713801af9cf5c6fc382e6bf68c802b640a66a97e13fa26a18e765d10ef7797e37087ab5323a67560a45b125a37d08e475a43718463a4dd17b54945df4390f369971867ed20825a3d427cce1792c06579461d5ce17d77fdca50cfa94b16a99c6066a74e17fe89e854219e5f3ca1f13f664c3860469ec52289b8e20ebc648bff525544ac221c310fdee3</CVV2>
                  <track1>56df152f4e6644439688c708b0342d3b97e39604c32799b1ad7aee2628b5973fccac54662232974e5b056ed4c2e7e6b895f5a69518e7d1f2f0c68e04d94307b0a63d003477120ddeac85fb20ee4f725eec9525f57d1113bc9a2269bd7dee55b47c1e7c8723bac621fc6dcef2bf0eaa0dfd6972f827f9aca991b0273561c71af314a41fdab824986d99cbfed2e9bbe4e551779c200e63989f82d3d42c2802c11781bfaf938a5919c0bcf2b663f3038ffa96b1ce4df75f4255cb1362ed877bbf8d96e870b825030dac4ffdd5cfdc0486a639be26032edf0e2f2b169436651ac193b5468264936c7616a4a845ba9ccedf43d23ba4bdfe83cbd5e00af8954e992398</track1>
                  <track2>000270514d49c636d109d7cee1f312282cbf3bf22bb02da909092bc8143ffa1ef721ace836359048dcd30255b96b99763614e91ff53eca82965fe78c9f5fc370c57252f3df7d809442596ffc3090254bf1c23ec6491bbbe341a5c68ff67380c11da5db1bdded61af7cffcc0772d81aa880c979828a06cc2ea27d467c0d352dc870669219fb7c276b9757b921361722d6662fefe6c5a5656ceecf59d3413566c045cb67d893bd79561ca48fb693512b4510d8f56872a1f748e8d9dc5cd8542748990fd9b7b906ec16d3dde625aaf3f8a424a686c2ce211424aa7aac32ed4bd47e08252ab1a8ace428e1a7b71ada621d5d4a081eff5be47233c18ac99333157633</track2>
                  <track3>2a32f52aa6631646072b1c3132ac841416b5573771f17cf2773f6ab6fa61392996f15960c0f16a878e0ddc85a52b7ba13c18d45686accd32569af77806ee70e7c6e4fecdce0e7dbf76db181d9c7b6bdee01a1cb99bfaa0244f4f3733c033845a3fe7469c46aed29ce57e3adeacf06f8e88bb85dafc4bf0bb5e8f066756569f61c9473fee6b5e797500c4a571d755fd459cd2d6bc448e1de2270f343b1e9d2e9e566aaaf570f97a0489fda066a476a3a1bc330f7a563cb04ad610000eec614199ee30cecd0d28e18bdf6706f16d4874032e915bf7ab3740a1e2ee05a1659c58bcd442dcc3deaed4e45e7d2bfe6052b8c6fe861ecacc6a9a10d09a5fe4b7650b31</track3>
                  <issueDate>1397/11/13</issueDate>
                  <expireDate>00/09</expireDate>
                  <branchCode>1</branchCode>
                  <branchName>ستاد</branchName>
                  <track1AdditionalField></track1AdditionalField>
                  <track3AdditionalField></track3AdditionalField>
                  <PAN>5022291110000013</PAN>
                  <CRN>1</CRN>
                  <cifNO>10091</cifNO>
                  <englishName> </englishName>
                  <persianName>مواد غذايي پفك نمكي 524 خاش null</persianName>
                  <nationalId></nationalId>
                  <address>محل کارخانه - تهران - تهران - f -   پلاک 7</address>
                  <cardGroupName>گروه کارت نقدي شيرين</cardGroupName>
                  <enforcingBranchCode>995</enforcingBranchCode>
                  <docNumbers class=""singleton - list"">
                      <string></string>
                    </docNumbers >
                    <cardState>1</cardState >
                    <extensionType>2</extensionType>
                    <pinBlockChanged>false </pinBlockChanged >
                    <pinBlock2Changed>false </pinBlock2Changed >
                  </com.fanap.cms.service.valueobjects.response.ExtendCardExpireDateResponseVO > ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_CardPanEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CardPan': '',
                        'Expiredate': '',
                        'FeePayType': 2,
                        'DepositNumber': '323.20.10091.1',
                        'ApplyFeeDiscount': false,
                        'AppliedFeeAmount': 10,
                        'DiscountDesc': '',
                        'DiscountCause': 1,
                        'TransactionId': 'C3109-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3497'
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_TransactionEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CardPan': '5022291110000013',
                        'Expiredate': '',
                        'FeePayType': 2,
                        'DepositNumber': '323.20.10091.1',
                        'ApplyFeeDiscount': false,
                        'AppliedFeeAmount': 10,
                        'DiscountDesc': '',
                        'DiscountCause': 1,
                        'TransactionId': ''
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_DiscountCauseIsInvalid_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CardPan': '5022291110000013',
                        'Expiredate': '',
                        'FeePayType': 2,
                        'DepositNumber': '323.20.10091.1',
                        'ApplyFeeDiscount': true,
                        'AppliedFeeAmount': 10,
                        'DiscountDesc': '',
                        'DiscountCause': -1,
                        'TransactionId': 'C3109-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3497'
                    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }

        [Fact]
        public async Task Mediator_FeePayTypeIsInvalid_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CardPan': '5022291110000013',
                        'Expiredate': '',
                        'FeePayType': -1,
                        'DepositNumber': '323.20.10091.1',
                        'ApplyFeeDiscount': false,
                        'AppliedFeeAmount': 10,
                        'DiscountDesc': '',
                        'DiscountCause': 1,
                        'TransactionId': 'C3109-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3497'
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

    }
}
