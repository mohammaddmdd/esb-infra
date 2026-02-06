using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.IssueCyberCard
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.IssueCyberCard.Mediator>
    {
        [Fact]
        public async Task Mediator_WithCardGroupIdEmpty_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':'',
                                                                   'TransactionId':'C3111-Ef44fa8340c8944ee805f54282a917665-2403',
                                                                   'SrcType':2,
                                                                   'SrcIdentifier':'5022299500000014',
                                                                   'Amount':20,
                                                                   'Pin':'58503',
                                                                   'LifeTime':'50',
                                                                   'FullName':'احمدی',
                                                                   'Email':'fa.abbasi@dotin.ir'
                                                                    ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_WithSrcTypeEmpty_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':'60858446',
                                                                   'TransactionId':' C3111-E7179f6dcddb644aeb38ad9b955b4cfeb-2829',
                                                                   'SrcType':,
                                                                   'SrcIdentifier':'5022299500000014',
                                                                   'Amount':20,
                                                                   'Pin':'58503',
                                                                   'LifeTime':'50',
                                                                   'FullName':'احمدی',
                                                                   'Email':'fa.abbasi@dotin.ir'
                                                                    ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_WithSrcIdentifierEmpty_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':'60858446',
                                                                   'TransactionId':'C5163-Edd88376b02504748807bbad9906c126e-2448',
                                                                   'SrcType':2,
                                                                   'SrcIdentifier':'',
                                                                   'Amount':20,
                                                                   'Pin':'58503',
                                                                   'LifeTime':'50',
                                                                   'FullName':'احمدی',
                                                                   'Email':'fa.abbasi@dotin.ir'
                                                                    ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_WithAmountEmpty_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':'60858446',
                                                                   'TransactionId':'C5163-Edd88376b02504748807bbad9906c126e-2448',
                                                                   'SrcType':2,
                                                                   'SrcIdentifier':'5022299500000014',
                                                                   'Amount':,
                                                                   'Pin':'58503',
                                                                   'LifeTime':'50',
                                                                   'FullName':'احمدی',
                                                                   'Email':'fa.abbasi@dotin.ir'
                                                                    ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_WithPinEmpty_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':'60858446',
                                                                   'TransactionId':'C5163-Edd88376b02504748807bbad9906c126e-2448',
                                                                   'SrcType':2,
                                                                   'SrcIdentifier':'5022299500000014',
                                                                   'Amount':20,
                                                                   'Pin':'',
                                                                   'LifeTime':'50',
                                                                   'FullName':'احمدی',
                                                                   'Email':'fa.abbasi@dotin.ir'
                                                                    ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_WithLifeTimeEmpty_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':'60858446',
                                                                   'TransactionId':'C5163-Edd88376b02504748807bbad9906c126e-2448',
                                                                   'SrcType':2,
                                                                   'SrcIdentifier':'5022299500000014',
                                                                   'Amount':20,
                                                                   'Pin':'58503',
                                                                   'LifeTime':'',
                                                                   'FullName':'احمدی',
                                                                   'Email':'fa.abbasi@dotin.ir'
                                                                    ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_WithoutFullNameField_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':'60858446',
                                                                   'TransactionId':'C5163-Edd88376b02504748807bbad9906c126e-2448',
                                                                   'SrcType':2,
                                                                   'SrcIdentifier':'5022299500000014',
                                                                   'Amount':20,
                                                                   'Pin':'58503',
                                                                   'LifeTime':'',
                                                                   'Email':'fa.abbasi@dotin.ir'
                                                                    ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_WithoutEmailField_ReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':'60858446',
                                                                   'TransactionId':'C5163-Edd88376b02504748807bbad9906c126e-2448',
                                                                   'SrcType':2,
                                                                   'SrcIdentifier':'5022299500000014',
                                                                   'Amount':20,
                                                                   'Pin':'58503',
                                                                   'LifeTime':'',
                                                                   'FullName':'احمدی',
                                                                    ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_WithValidInputs_ReturnSuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':60858446,
                                                                   'TransactionId':'C5163-E19286a6f97c54d8b9838e2d76727aa87-13991125000039097-3352',
                                                                   'SrcType':2,
                                                                   'SrcIdentifier':'5022299500000014',
                                                                   'Amount':'20',
                                                                   'Pin':'58503',
                                                                   'LifeTime':50,
                                                                   'FullName':'ss',
                                                                   'Email':'ss'
                                                                    }");
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CyberCardInfoVO>
                                                  <rsCode>Success</rsCode>
                                                  <inputData>General</inputData>
                                                  <message>عملیات با موفقیت انجام شد</message>
                                                  <coreRSCode></coreRSCode>
                                                  <cardPAN>5022299500000667</cardPAN>
                                                  <cvv2>918</cvv2>
                                                  <expDate>04/01</expDate>
                                                  <pinBlock>455df092da571f43</pinBlock>
                                                </com.fanap.cms.service.valueobjects.CyberCardInfoVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithInValidInputs_ReturnUnSuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                   'CardGroupId':60858446,
                                                                   'TransactionId':'C5163-Edd88376b02504748807bbad9906c126e-2448',
                                                                   'SrcType':2,
                                                                   'SrcIdentifier':'5022299500000014',
                                                                   'Amount':'20',
                                                                   'Pin':'58503',
                                                                   'LifeTime':50,
                                                                   'FullName':'ss',
                                                                   'Email':'ss'
                                                                    }");
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CyberCardInfoVO>
                                                  <rsCode>BusinessException</rsCode>
                                                  <inputData>General</inputData>
                                                  <message>شماره پيگيري تکراري مي باشد</message>
                                                  <coreRSCode></coreRSCode>
                                                </com.fanap.cms.service.valueobjects.CyberCardInfoVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
