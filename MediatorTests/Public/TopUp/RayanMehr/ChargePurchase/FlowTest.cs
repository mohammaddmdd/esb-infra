using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.TopUp.RayanMehr.ChargePurchase
{
    public class FlowTest : MediatorInitializer<Mediator.FanapPayment.ChargePurchase.Start.Mediator>
    {
        public Mediator.FanapPayment.ChargePurchase.End.Mediator MediatorEnd =>
(Mediator.FanapPayment.ChargePurchase.End.Mediator)Activator.CreateInstance(typeof(Mediator.FanapPayment.ChargePurchase.End.Mediator));


        [Fact]
        public async Task Mediator_validData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{	
	""invoiceId"":""1"",
	""referenceNumber"":""1255893"",
	""destMobileNumber"":""09391111110"",
	""otherParams"":{""NationalCode"":""0015111100""},
	""amount"":""20000"",
	""productCode"":""3"",
	""sourceMobileNumber"":""019204422335"",
	""username"":""test"",
	""cardNumber"":""6104335525659865"",
	""traceNumber"":""123456"",
	""transactionDate"":""1399/09/09"",
	""sign"":""rt"",
	""merchant"":{""merchantCode"":""211052"", ""categoryCode"":null, ""terminalType"":""2"", ""terminalTypeName"":""ﺱﺎﻠﻧی"",""terminalCode"":""386390"", ""ip"":""109.162.138.74""}
}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var extra = DispatcherMessage.GetExtraValue<string>("RegisterTopUp");

            Assert.Contains("ReferenceId :1255893", extra.Replace('"', ' '));

        }

        [Fact]
        public async Task MediatorEnd_validData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{	
	""invoiceId"":""1"",
	""referenceNumber"":""1255893"",
	""destMobileNumber"":""09391111110"",
	""otherParams"":{""NationalCode"":""0015111100""},
	""amount"":""20000"",
	""productCode"":""3"",
	""sourceMobileNumber"":""019204422335"",
	""username"":""test"",
	""cardNumber"":""6104335525659865"",
	""traceNumber"":""123456"",
	""transactionDate"":""1399/09/09"",
	""sign"":""rt"",
	""merchant"":{""merchantCode"":""211052"", ""categoryCode"":null, ""terminalType"":""2"", ""terminalTypeName"":""ﺱﺎﻠﻧی"",""terminalCode"":""386390"", ""ip"":""109.162.138.74""}
}");
            DispatcherMessage.SetExtraValue("RayanMehrRegisterResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""EChargeId"":""25"",""OperatorTId"":""2550317826508233""}}");
            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("responseMessage : Success", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task MediatorEnd_validData_Failed()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{	
	""invoiceId"":""1"",
	""referenceNumber"":""1255893"",
	""destMobileNumber"":""09391111110"",
	""otherParams"":{""NationalCode"":""0015111100""},
	""amount"":""20000"",
	""productCode"":""3"",
	""sourceMobileNumber"":""019204422335"",
	""username"":""test"",
	""cardNumber"":""6104335525659865"",
	""traceNumber"":""123456"",
	""transactionDate"":""1399/09/09"",
	""sign"":""rt"",
	""merchant"":{""merchantCode"":""211052"", ""categoryCode"":null, ""terminalType"":""2"", ""terminalTypeName"":""ﺱﺎﻠﻧی"",""terminalCode"":""386390"", ""ip"":""109.162.138.74""}
}");
            DispatcherMessage.SetExtraValue("RayanMehrRegisterResponse", @"{""IsSuccess"":false,""RsCode"":5080,""Message"":""محصول صحیح نمی باشد.""}");
            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("responseCode : -2", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task MediatorEnd_InvalidData_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{	
	""invoiceId"":""1"",
	""referenceNumber"":""1255893"",
	""destMobileNumber"":""09391111110"",
	""otherParams"":{""NationalCode"":""0015111100""},
	""amount"":""20000"",
	""productCode"":""3"",
	""sourceMobileNumber"":""019204422335"",
	""username"":""test"",
	""cardNumber"":""6104335525659865"",
	""traceNumber"":""123456"",
	""transactionDate"":""1399/09/09"",
	""sign"":""rt"",
	""merchant"":{""merchantCode"":""211052"", ""categoryCode"":null, ""terminalType"":""2"", ""terminalTypeName"":""ﺱﺎﻠﻧی"",""terminalCode"":""386390"", ""ip"":""109.162.138.74""}
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }
    }
}
