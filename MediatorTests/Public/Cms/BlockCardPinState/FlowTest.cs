using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Cms.BlockCardPinState
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.BlockCardPinState.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""CardPAN"":"""",""PinType"":""}"},
            new object[] {@"{""CardPAN"":"""",""PinType"":1}"},
            new object[] {@"{""CardPAN"":""5022291000007193"",""PinType"":""}"},
            new object[] {@"{""CardPAN"":""50222ab000007193"",""PinType"":2}"},
        };
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""5022291000007193"",""PinType"":2}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
            <com.fanap.cms.service.valueobjects.ResponseVO>
              <rsCode>Success</rsCode>
              <message>عمليات با موفقيت انجام شد</message>
              <inputData>General</inputData>
              <coreRSCode></coreRSCode>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_CardNumberIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""1234291000007193"",""PinType"":1}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
              <rsCode>InvalidInputData</rsCode>
              <inputData>CardPAN</inputData>
              <message>اطلاعات ورودي صحيح نیست</message>
              <coreRSCode></coreRSCode>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("اطلاعات ورودي صحيح نیست", endpointResponse);
        }

        [Fact]
        public async Task Mediator_PinTypeIsInvalid_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""5022291000007193"",""PinType"":5}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
            <rsCode>InvalidInputData</rsCode>
            <message>نوع رمز نامعتبر است</message>
            <inputData>PinType</inputData>
            <coreRSCode></coreRSCode>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("نوع رمز نامعتبر است", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenPin1IsDisabled_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""5022291000007193"",""PinType"":1}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
              <rsCode>BusinessException</rsCode>
              <inputData>Pin1State</inputData>
              <message>امکان تغيير وضعيت رمز اول از وضعيت جاري وجود ندارد.وضعيت جاري:</message>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("امکان تغيير وضعيت رمز اول از وضعيت جاري وجود ندارد", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenPin2IsDisabled_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""5022291000007193"",""PinType"":2}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
            <rsCode>BusinessException</rsCode>
            <message>رمز دوم کارت جهت مسدودی سازی مناسب نیست</message>
            <inputData>General</inputData>
            <coreRSCode></coreRSCode>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("رمز دوم کارت جهت مسدودی سازی مناسب نیست", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenCardNotExist_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""5022291000007193"",""PinType"":1}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
            <rsCode>BusinessException</rsCode>
            <message>کارت فیزیکی وجود ندارد</message>
            <inputData>PhysicalCard</inputData>
            <coreRSCode></coreRSCode>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("کارت فیزیکی وجود ندارد", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenCardTypeNotValidForPin2_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""5022291000007193"",""PinType"":2}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
            <rsCode>BusinessException</rsCode>
            <message>وضعیت کارت جهت مسدودی رمز دوم مناسب نیست</message>
            <inputData>General</inputData>
            <coreRSCode></coreRSCode>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("وضعیت کارت جهت مسدودی رمز دوم مناسب نیست", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenCardExpired_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""5022291000007193"",""PinType"":2}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
            <rsCode>BusinessException</rsCode>
            <message>وضعیت کارت معتبر نمی باشد</message>
            <inputData>CardState</inputData>
            <coreRSCode></coreRSCode>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("وضعیت کارت معتبر نمی باشد", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenCardIsCopied_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""5022291000007193"",""PinType"":2}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
            <rsCode>DeprecatedCard</rsCode>
            <message>کارت المثنی برای این کارت صادر شده است</message>
            <inputData>Card</inputData>
            <coreRSCode></coreRSCode>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("کارت المثنی برای این کارت صادر شده است", endpointResponse);
        }

        [Fact]
        public async Task Mediator_WhenCardIsVirtual_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardPAN"":""5022291000007193"",""PinType"":2}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
            <rsCode>InvalidInputData</rsCode>
            <message>استفاده از سرويس برای این نوع کارت مجاز نمی باشد</message>
            <inputData>CardType</inputData>
            <coreRSCode></coreRSCode>
            </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("استفاده از سرويس برای این نوع کارت مجاز نمی باشد", endpointResponse);
        }



        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

    }
}
