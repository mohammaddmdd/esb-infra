using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.Merat.CheckDocumentComplete
{
    public class FlowTest : MediatorInitializer<Mediator.Merat.CheckDocumentComplete.Mediator>
    {
        [Fact]
        public async Task Mediator_validData_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""0015222200""}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
""data"":
  {
""message"": "" سرویس مربوطه با موفقیت فراخوانی شد "",
""result"":
		 {	
			""NAME"":""ربابه"",
			""FAMILY_NAME"":""مرادی"",
			""NATIONAL_CODE"":""431534911 "",
			""DEBT_CEILING"": 100000000,
			""REPAY_MONTHLY_INSTALLMENT"": 35000000,
			""DEBT_CELING_EXPIRED"": 200000000 ,
			""REPAY_MONTHLY_INSTALLMENT_EXPIRED"": 12000000      
		 }
	},
""meta"":{
		""shamsiDate"":""13970622032129654"",
			}
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("NationalId : 431534911", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidData_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""001522220""}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_InvalidnationalCode_ProviderFailrsCode()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""0015222200""}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
    ""data"": {
        ""message"": ""سرویس با موفقیت فراخوانی شد"",
        ""result"": {
            ""en"": ""This document does not exist"",
            ""fa"": ""این پرونده یافت نشد.""
        }
    },
    ""meta"": {
        ""shamsiDate"": ""13990526102207043""
    }
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1122", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidInputData_RsCode1676()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""0015222200""}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
    ""meta"": {
        ""code"": ""validationError"",
        ""sourceType"": ""module"",
        ""sourceName"": ""partFramework"",
        ""version"": ""9.7.3"",
        ""shamsiDate"": ""13990526102207043""
    },
    ""data"": {
        ""message"": {
            ""fa"": ""دادههای ورودی نامعتبرند !"",
            ""en"": ""Invalid input data""
        },
        ""additionalInfo"": [
            {
                ""message"": {
                    ""fa"": "".کدملی معتبر نیست !"",
                    ""en"": ""Invalid nationalCode!""
                },
                ""path"": ""/nationalCode""
            }
        ]
    }
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1676", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidUsernameOrPassword_RsCode1015()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""0015222200""}");
            DispatcherMessage.EndPointModel = new EndPointModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
    ""meta"": {
        ""code"": ""generalError"",
        ""sourceType"": ""unknown"",
        ""sourceName"": ""unknown"",
        ""version"": ""unknown"",
        ""shamsiDate"": ""13991108091719023""
    },
    ""data"": {
        ""message"": {
            ""fa"": ""Wrong username or password!"",
            ""en"": ""Wrong username or password!""
        },
        ""additionalInfo"": {}
    }
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1015", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
